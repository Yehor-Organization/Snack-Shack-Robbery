using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using SnackShack.Api.Data;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace SnackShack.Api.Mail;

/// <summary>Something the mail server or the request got wrong; <see cref="Exception.Message"/> is safe to show.</summary>
public class MailException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

/// <summary>
/// The web admin's Mail tab, against the mailboxes' own mail server: IMAP to read (folders, messages, flags, moving
/// and deleting), SMTP to send. Nothing of the mail is kept here: each call signs in, does its work and signs out, so
/// what's read or deleted in another mail app shows here at once and the other way round.
/// </summary>
public partial class MailboxService(IDataProtectionProvider protection, ILogger<MailboxService> log)
{
    public const int PageSize = 50;
    /// <summary>Attachments on a message sent from here, all together.</summary>
    public const int MaxAttachmentBytes = 20 * 1024 * 1024;
    static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    // ---- The password, encrypted with ASP.NET's data protection (keys kept in the data volume) and bound to the account ----

    IDataProtector Protector(Guid account) => protection.CreateProtector("mail-account", account.ToString());

    public byte[] EncryptPassword(Guid account, string password) => Protector(account).Protect(Encoding.UTF8.GetBytes(password));

    public string PasswordOf(MailAccount account) => Encoding.UTF8.GetString(Protector(account.Id).Unprotect(account.EncryptedPassword));

    // ---- Connecting ----

    /// <summary>993 and 465 are TLS from the start; any other port has to switch to TLS (STARTTLS), never plain text.</summary>
    static SecureSocketOptions Security(int port) => port is 993 or 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;

    async Task<ImapClient> ImapAsync(MailAccount account, CancellationToken ct) =>
        await ImapAsync(account.ImapHost, account.ImapPort, account.Username, PasswordOf(account), ct);

    async Task<ImapClient> ImapAsync(string host, int port, string username, string password, CancellationToken ct)
    {
        var client = new ImapClient { Timeout = (int)Timeout.TotalMilliseconds };
        try
        {
            await client.ConnectAsync(host, port, Security(port), ct);
            await client.AuthenticateAsync(username, password, ct);
            return client;
        }
        catch (Exception e)
        {
            client.Dispose();
            throw Explain(e, "IMAP", host, port);
        }
    }

    async Task<SmtpClient> SmtpAsync(string host, int port, string username, string password, CancellationToken ct)
    {
        var client = new SmtpClient { Timeout = (int)Timeout.TotalMilliseconds };
        try
        {
            await client.ConnectAsync(host, port, Security(port), ct);
            await client.AuthenticateAsync(username, password, ct);
            return client;
        }
        catch (Exception e)
        {
            client.Dispose();
            throw Explain(e, "SMTP", host, port);
        }
    }

    Exception Explain(Exception e, string protocol, string host, int port)
    {
        switch (e)
        {
            case OperationCanceledException:
                return e;
            case AuthenticationException:
                return new MailException(400, $"The mail server ({protocol}) refused the sign-in. Check the username and password.");
            case SocketException or TimeoutException or IOException:
                log.LogWarning(e, "Mail: couldn't reach {Protocol} {Host}:{Port}", protocol, host, port);
                return new MailException(502, $"Couldn't reach {host}:{port} ({protocol}). Check the server and port.");
            case SslHandshakeException:
                return new MailException(502, $"Couldn't set up a secure connection to {host}:{port} ({protocol}). Check the port: 993 for IMAP, 587 or 465 for SMTP.");
            default:
                log.LogWarning(e, "Mail: {Protocol} {Host}:{Port} failed", protocol, host, port);
                return new MailException(502, $"The mail server ({protocol}) said: {e.Message}");
        }
    }

    /// <summary>Signs in over IMAP and SMTP with these settings: before an account is saved, so a typo shows at once.</summary>
    public async Task TestAsync(string imapHost, int imapPort, string smtpHost, int smtpPort, string username, string password, CancellationToken ct)
    {
        using (var imap = await ImapAsync(imapHost, imapPort, username, password, ct))
            await imap.DisconnectAsync(true, ct);
        using var smtp = await SmtpAsync(smtpHost, smtpPort, username, password, ct);
        await smtp.DisconnectAsync(true, ct);
    }

    /// <summary>Unread messages in the inbox; null (and the reason) when the server couldn't be asked.</summary>
    public async Task<(int? Unread, string? Error)> UnreadAsync(MailAccount account, CancellationToken ct)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(15));
            using var client = await ImapAsync(account, timeout.Token);
            await client.Inbox.StatusAsync(StatusItems.Unread, timeout.Token);
            var unread = client.Inbox.Unread;
            await client.DisconnectAsync(true, timeout.Token);
            return (unread, null);
        }
        catch (MailException e)
        {
            return (null, e.Message);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return (null, "The mail server took too long to answer.");
        }
    }

    // ---- Folders ----

    public async Task<List<MailFolderDto>> FoldersAsync(MailAccount account, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var all = await AllFoldersAsync(client, ct);
        var result = new List<MailFolderDto>();
        foreach (var folder in all.Where(f => !f.Attributes.HasFlag(FolderAttributes.NonExistent) && !f.Attributes.HasFlag(FolderAttributes.NoSelect)))
        {
            var role = RoleOf(folder, client);
            result.Add(new MailFolderDto(folder.FullName, role == "inbox" ? "Inbox" : folder.Name, role, folder.Unread, folder.Count));
        }
        await client.DisconnectAsync(true, ct);
        // The usual order of a mail app: Inbox, Drafts, Sent, Archive, Junk, Trash, then the rest by name.
        string[] order = ["inbox", "drafts", "sent", "archive", "junk", "trash"];
        return [.. result.OrderBy(f => f.Role is { } r ? Array.IndexOf(order, r) : order.Length).ThenBy(f => f.Path, StringComparer.OrdinalIgnoreCase)];
    }

    static async Task<List<IMailFolder>> AllFoldersAsync(ImapClient client, CancellationToken ct)
    {
        var folders = new List<IMailFolder>();
        foreach (var ns in client.PersonalNamespaces)
            folders.AddRange(await client.GetFoldersAsync(ns, StatusItems.Count | StatusItems.Unread, false, ct));
        if (!folders.Any(f => f.FullName.Equals("INBOX", StringComparison.OrdinalIgnoreCase)))
        {
            await client.Inbox.StatusAsync(StatusItems.Count | StatusItems.Unread, ct);
            folders.Insert(0, client.Inbox);
        }
        return folders;
    }

    // Servers without SPECIAL-USE: the names they usually give these folders (IONOS in English and German, Outlook, Gmail).
    static readonly Dictionary<string, string[]> RoleNames = new()
    {
        ["sent"] = ["Sent", "Sent Items", "Sent Messages", "Sent Mail", "Gesendet", "Gesendete Objekte", "Gesendete Elemente"],
        ["drafts"] = ["Drafts", "Draft", "Entwürfe"],
        ["trash"] = ["Trash", "Deleted", "Deleted Items", "Deleted Messages", "Bin", "Papierkorb", "Gelöschte Objekte", "Gelöschte Elemente"],
        ["junk"] = ["Spam", "Junk", "Junk E-mail", "Junk Email", "Bulk Mail"],
        ["archive"] = ["Archive", "Archives", "Archiv", "All Mail"],
    };

    static string? RoleOf(IMailFolder folder, ImapClient client)
    {
        if (folder.FullName.Equals("INBOX", StringComparison.OrdinalIgnoreCase) || folder == client.Inbox)
            return "inbox";
        var a = folder.Attributes;
        if (a.HasFlag(FolderAttributes.Sent)) return "sent";
        if (a.HasFlag(FolderAttributes.Drafts)) return "drafts";
        if (a.HasFlag(FolderAttributes.Trash)) return "trash";
        if (a.HasFlag(FolderAttributes.Junk)) return "junk";
        if (a.HasFlag(FolderAttributes.Archive) || a.HasFlag(FolderAttributes.All)) return "archive";
        // Only a top-level folder (or one under INBOX) counts by its name.
        if (folder.ParentFolder is { } parent && !string.IsNullOrEmpty(parent.FullName) && parent.FullName != "INBOX")
            return null;
        return RoleNames.FirstOrDefault(r => r.Value.Contains(folder.Name, StringComparer.OrdinalIgnoreCase)).Key;
    }

    static async Task<IMailFolder?> FolderWithRoleAsync(ImapClient client, string role, CancellationToken ct) =>
        (await AllFoldersAsync(client, ct)).Where(f => !f.Attributes.HasFlag(FolderAttributes.NoSelect)).FirstOrDefault(f => RoleOf(f, client) == role);

    static async Task<IMailFolder> OpenAsync(ImapClient client, string path, FolderAccess access, CancellationToken ct)
    {
        IMailFolder folder;
        try
        {
            folder = string.IsNullOrEmpty(path) || path.Equals("INBOX", StringComparison.OrdinalIgnoreCase)
                ? client.Inbox
                : await client.GetFolderAsync(path, ct);
        }
        catch (FolderNotFoundException)
        {
            throw new MailException(404, "That folder doesn't exist any more.");
        }
        await folder.OpenAsync(access, ct);
        return folder;
    }

    // ---- Messages ----

    const MessageSummaryItems ListItems = MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope | MessageSummaryItems.Flags
        | MessageSummaryItems.InternalDate | MessageSummaryItems.BodyStructure | MessageSummaryItems.Size | MessageSummaryItems.PreviewText;

    /// <summary>A page of the folder, newest first; with <paramref name="search"/>, only what matches it (from, to, subject or text).</summary>
    public async Task<MailPageDto> MessagesAsync(MailAccount account, string path, int page, string? search, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var folder = await OpenAsync(client, path, FolderAccess.ReadOnly, ct);
        page = Math.Max(0, page);
        IList<IMessageSummary> summaries;
        int total;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            var query = SearchQuery.FromContains(q).Or(SearchQuery.ToContains(q)).Or(SearchQuery.SubjectContains(q)).Or(SearchQuery.BodyContains(q));
            var uids = (await folder.SearchAsync(query, ct)).OrderByDescending(u => u.Id).ToList();
            total = uids.Count;
            var wanted = uids.Skip(page * PageSize).Take(PageSize).ToList();
            summaries = wanted.Count == 0 ? [] : await folder.FetchAsync(wanted, ListItems, ct);
        }
        else
        {
            total = folder.Count;
            var end = total - 1 - page * PageSize;
            var start = Math.Max(0, end - PageSize + 1);
            summaries = end < 0 ? [] : await folder.FetchAsync(start, end, ListItems, ct);
        }
        await client.DisconnectAsync(true, ct);
        return new MailPageDto(total, page, PageSize, [.. summaries.OrderByDescending(m => m.UniqueId.Id).Select(Summary)]);
    }

    static MailSummaryDto Summary(IMessageSummary m)
    {
        var from = m.Envelope?.From.Mailboxes.FirstOrDefault();
        var flags = m.Flags ?? MessageFlags.None;
        return new MailSummaryDto(
            m.UniqueId.Id,
            from is null ? "" : string.IsNullOrWhiteSpace(from.Name) ? from.Address : from.Name,
            from?.Address ?? "",
            string.Join(", ", m.Envelope?.To.Mailboxes.Select(a => string.IsNullOrWhiteSpace(a.Name) ? a.Address : a.Name) ?? []),
            m.Envelope?.Subject ?? "",
            m.Envelope?.Date ?? m.InternalDate ?? DateTimeOffset.MinValue,
            flags.HasFlag(MessageFlags.Seen),
            flags.HasFlag(MessageFlags.Flagged),
            flags.HasFlag(MessageFlags.Answered),
            m.Attachments?.Any() == true,
            (m.PreviewText ?? "").Trim(),
            m.Size ?? 0);
    }

    /// <summary>One message, whole, marked read (it's been opened).</summary>
    public async Task<MailMessageDto> MessageAsync(MailAccount account, string path, uint uid, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var folder = await OpenAsync(client, path, FolderAccess.ReadWrite, ct);
        var id = new UniqueId(uid);
        var message = await GetAsync(folder, id, ct);
        var flags = (await folder.FetchAsync([id], MessageSummaryItems.Flags, ct)).FirstOrDefault()?.Flags ?? MessageFlags.None;
        if (!flags.HasFlag(MessageFlags.Seen))
            await folder.AddFlagsAsync(id, MessageFlags.Seen, true, ct);
        await client.DisconnectAsync(true, ct);

        static List<MailAddressDto> Addresses(InternetAddressList list) =>
            [.. list.Mailboxes.Select(a => new MailAddressDto(a.Name ?? "", a.Address))];

        return new MailMessageDto(
            uid,
            folder.FullName,
            message.Subject ?? "",
            Addresses(message.From),
            Addresses(message.To),
            Addresses(message.Cc),
            Addresses(message.ReplyTo),
            message.Date,
            message.HtmlBody is { } html ? PrepareHtml(html, message) : null,
            message.TextBody ?? (message.HtmlBody is { } h ? HtmlToText(h) : ""),
            [.. Attachments(message).Select((a, i) => new MailAttachmentDto(i, a.Name, a.ContentType, a.Size))],
            flags.HasFlag(MessageFlags.Flagged));
    }

    static async Task<MimeMessage> GetAsync(IMailFolder folder, UniqueId uid, CancellationToken ct)
    {
        try
        {
            return await folder.GetMessageAsync(uid, ct);
        }
        catch (MessageNotFoundException)
        {
            throw new MailException(404, "That message isn't there any more: it may have been moved or deleted in another mail app.");
        }
    }

    sealed record Attachment(string Name, string ContentType, long Size, MimeEntity Entity);

    /// <summary>What a mail app shows as attachments (not the pictures inside the message's text).</summary>
    static List<Attachment> Attachments(MimeMessage message) =>
        [.. message.Attachments.Select(e => e switch
        {
            MessagePart part => new Attachment((part.Message?.Subject is { Length: > 0 } s ? s : "message") + ".eml", "message/rfc822", 0, e),
            MimePart part => new Attachment(part.FileName ?? "attachment", part.ContentType.MimeType, part.Content?.Stream is { CanSeek: true } st ? st.Length : 0, e),
            _ => new Attachment("attachment", e.ContentType.MimeType, 0, e),
        })];

    public async Task<(byte[] Bytes, string Name, string ContentType)> AttachmentAsync(MailAccount account, string path, uint uid, int index, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var folder = await OpenAsync(client, path, FolderAccess.ReadOnly, ct);
        var message = await GetAsync(folder, new UniqueId(uid), ct);
        await client.DisconnectAsync(true, ct);
        var all = Attachments(message);
        if (index < 0 || index >= all.Count)
            throw new MailException(404, "That attachment isn't there.");
        var a = all[index];
        using var stream = new MemoryStream();
        if (a.Entity is MessagePart { Message: { } attached })
            await attached.WriteToAsync(stream, ct);
        else if (a.Entity is MimePart { Content: { } content })
            await content.DecodeToAsync(stream, ct);
        return (stream.ToArray(), a.Name, a.ContentType);
    }

    /// <summary>
    /// The message's HTML as the admin page shows it, in a sandboxed frame with no scripts: pictures inside the message
    /// (cid:) put in, links opening in a new tab, and no scripts even if the frame's sandbox were taken off.
    /// </summary>
    static string PrepareHtml(string html, MimeMessage message)
    {
        foreach (var part in message.BodyParts.OfType<MimePart>().Where(p => !string.IsNullOrEmpty(p.ContentId) && p.ContentType.MediaType == "image"))
        {
            if (part.Content?.Stream is { CanSeek: true, Length: > 3 * 1024 * 1024 })
                continue;
            using var data = new MemoryStream();
            part.Content!.DecodeTo(data);
            var uri = $"data:{part.ContentType.MimeType};base64,{Convert.ToBase64String(data.ToArray())}";
            html = html.Replace($"cid:{part.ContentId}", uri, StringComparison.OrdinalIgnoreCase);
        }
        const string head = "<meta http-equiv=\"Content-Security-Policy\" content=\"script-src 'none'; object-src 'none'; frame-src 'none'\">"
            + "<base target=\"_blank\">";
        return HeadTag().IsMatch(html) ? HeadTag().Replace(html, m => m.Value + head, 1) : head + html;
    }

    static string HtmlToText(string html) =>
        WebUtility.HtmlDecode(Spaces().Replace(Tags().Replace(LineTags().Replace(html, "\n"), ""), " ")).Trim();

    [GeneratedRegex("<head[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex HeadTag();
    [GeneratedRegex(@"<(br|/p|/div|/tr|/h\d|/li)[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex LineTags();
    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tags();
    [GeneratedRegex(@"[ \t]+")]
    private static partial Regex Spaces();

    // ---- Changing messages ----

    public async Task SetFlagsAsync(MailAccount account, string path, IList<uint> uids, bool? seen, bool? flagged, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var folder = await OpenAsync(client, path, FolderAccess.ReadWrite, ct);
        var ids = uids.Select(u => new UniqueId(u)).ToList();
        if (seen is { } s)
            await (s ? folder.AddFlagsAsync(ids, MessageFlags.Seen, true, ct) : folder.RemoveFlagsAsync(ids, MessageFlags.Seen, true, ct));
        if (flagged is { } f)
            await (f ? folder.AddFlagsAsync(ids, MessageFlags.Flagged, true, ct) : folder.RemoveFlagsAsync(ids, MessageFlags.Flagged, true, ct));
        await client.DisconnectAsync(true, ct);
    }

    public async Task MoveAsync(MailAccount account, string path, IList<uint> uids, string to, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        IMailFolder target;
        try
        {
            target = await client.GetFolderAsync(to, ct);
        }
        catch (FolderNotFoundException)
        {
            throw new MailException(404, "The folder to move to doesn't exist.");
        }
        var folder = await OpenAsync(client, path, FolderAccess.ReadWrite, ct);
        await folder.MoveToAsync(uids.Select(u => new UniqueId(u)).ToList(), target, ct);
        await client.DisconnectAsync(true, ct);
    }

    /// <summary>Into the trash; from the trash itself (or a server without one), deleted for good.</summary>
    public async Task DeleteAsync(MailAccount account, string path, IList<uint> uids, CancellationToken ct)
    {
        using var client = await ImapAsync(account, ct);
        var trash = await FolderWithRoleAsync(client, "trash", ct);
        var folder = await OpenAsync(client, path, FolderAccess.ReadWrite, ct);
        var ids = uids.Select(u => new UniqueId(u)).ToList();
        if (trash != null && !string.Equals(trash.FullName, folder.FullName, StringComparison.Ordinal))
        {
            await folder.MoveToAsync(ids, trash, ct);
        }
        else
        {
            await folder.AddFlagsAsync(ids, MessageFlags.Deleted, true, ct);
            if (client.Capabilities.Contains(ImapCapability.UidPlus))
                await folder.ExpungeAsync(ids, ct);
            else
                await folder.ExpungeAsync(ct);
        }
        await client.DisconnectAsync(true, ct);
    }

    // ---- Sending ----

    /// <summary>
    /// Sends from the mailbox over SMTP, then (unless the server files it itself) puts a copy in its Sent folder. A
    /// reply carries the thread's headers and marks the original answered; a forward carries the original's attachments.
    /// </summary>
    public async Task SendAsync(MailAccount account, MailSendRequest request, string sentBy, CancellationToken ct)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(account.DisplayName.Length > 0 ? account.DisplayName : null, account.Address));
        message.To.AddRange(Recipients(request.To, "To"));
        message.Cc.AddRange(Recipients(request.Cc, "Cc"));
        message.Bcc.AddRange(Recipients(request.Bcc, "Bcc"));
        if (message.To.Count + message.Cc.Count + message.Bcc.Count == 0)
            throw new MailException(400, "Add someone to send it to.");
        if (message.To.Count + message.Cc.Count + message.Bcc.Count > 50)
            throw new MailException(400, "That's too many recipients for one message (50 at most).");
        message.Subject = request.Subject?.Trim() ?? "";

        var body = new BodyBuilder
        {
            TextBody = request.Body ?? "",
            HtmlBody = TextToHtml(request.Body ?? ""),
        };
        long size = 0;
        foreach (var a in request.Attachments ?? [])
        {
            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(a.Base64);
            }
            catch (FormatException)
            {
                throw new MailException(400, $"{a.Name} didn't upload properly. Try attaching it again.");
            }
            size += bytes.Length;
            body.Attachments.Add(FileName(a.Name), bytes, ContentType.TryParse(a.ContentType, out var type) ? type : new ContentType("application", "octet-stream"));
        }

        using var imap = await ImapAsync(account, ct);
        if (request.Original is { } original)
        {
            var folder = await OpenAsync(imap, original.Folder, FolderAccess.ReadWrite, ct);
            var id = new UniqueId(original.Uid);
            var source = await GetAsync(folder, id, ct);
            if (original.Forward)
            {
                foreach (var a in Attachments(source))
                {
                    using var copy = new MemoryStream();
                    if (a.Entity is MessagePart { Message: { } attached })
                        await attached.WriteToAsync(copy, ct);
                    else if (a.Entity is MimePart { Content: { } content })
                        await content.DecodeToAsync(copy, ct);
                    size += copy.Length;
                    body.Attachments.Add(FileName(a.Name), copy.ToArray(), ContentType.TryParse(a.ContentType, out var type) ? type : new ContentType("application", "octet-stream"));
                }
            }
            else if (!string.IsNullOrEmpty(source.MessageId))
            {
                message.InReplyTo = source.MessageId;
                foreach (var r in source.References)
                    message.References.Add(r);
                message.References.Add(source.MessageId);
            }
            if (!original.Forward)
                await folder.AddFlagsAsync(id, MessageFlags.Answered, true, ct);
        }
        if (size > MaxAttachmentBytes)
            throw new MailException(400, $"Attachments come to {size / 1024 / 1024} MB; mail servers take {MaxAttachmentBytes / 1024 / 1024} MB at most.");
        message.Body = body.ToMessageBody();

        using (var smtp = await SmtpAsync(account.SmtpHost, account.SmtpPort, account.Username, PasswordOf(account), ct))
        {
            try
            {
                await smtp.SendAsync(new SendRequest(message), ct);
            }
            catch (SmtpCommandException e)
            {
                throw new MailException(400, $"The mail server didn't send it: {e.Message}");
            }
            await smtp.DisconnectAsync(true, ct);
        }
        log.LogInformation("Mail: {By} sent \"{Subject}\" from {Account} to {Count} recipient(s)", sentBy, message.Subject, account.Address,
            message.To.Count + message.Cc.Count + message.Bcc.Count);

        // Sent already: a copy that can't be filed only means it's missing from Sent.
        if (account.SaveSentCopy)
        {
            try
            {
                if (await FolderWithRoleAsync(imap, "sent", ct) is { } sent)
                    await sent.AppendAsync(new AppendRequest(message, MessageFlags.Seen), ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogWarning(e, "Mail: sent from {Account}, but couldn't file a copy in Sent", account.Address);
            }
        }
        await imap.DisconnectAsync(true, ct);
    }

    static IEnumerable<InternetAddress> Recipients(string? list, string field)
    {
        if (string.IsNullOrWhiteSpace(list))
            return [];
        if (!InternetAddressList.TryParse(list.Replace(';', ','), out var parsed) || parsed.Mailboxes.Any(m => !m.Address.Contains('@')))
            throw new MailException(400, $"{field}: \"{list.Trim()}\" isn't a list of email addresses (separate them with commas).");
        return parsed.Mailboxes;
    }

    static string FileName(string name) =>
        Path.GetFileName(name.Trim()) is { Length: > 0 } n ? n[..Math.Min(n.Length, 150)] : "attachment";

    /// <summary>The plain text as simple HTML: escaped, its lines kept, its links clickable.</summary>
    static string TextToHtml(string text)
    {
        var escaped = WebUtility.HtmlEncode(text);
        escaped = Links().Replace(escaped, m => $"<a href=\"{m.Value}\">{m.Value}</a>");
        return "<div style=\"font-family:-apple-system,Segoe UI,Roboto,Helvetica,Arial,sans-serif;font-size:14px;line-height:1.5\">"
            + escaped.Replace("\r\n", "\n").Replace("\n", "<br>\n") + "</div>";
    }

    [GeneratedRegex(@"https?://[^\s<>&""]+")]
    private static partial Regex Links();
}

// ---- What the web admin sends and gets ----

/// <param name="Role">inbox, drafts, sent, archive, junk or trash; null for one of the user's own.</param>
public record MailFolderDto(string Path, string Name, string? Role, int Unread, int Total);

public record MailPageDto(int Total, int Page, int PageSize, List<MailSummaryDto> Messages);

/// <param name="From">The sender's name, or their address when there's no name.</param>
public record MailSummaryDto(uint Uid, string From, string FromAddress, string To, string Subject, DateTimeOffset Date, bool Seen, bool Flagged,
    bool Answered, bool HasAttachments, string Preview, long Size);

public record MailAddressDto(string Name, string Address);

public record MailAttachmentDto(int Index, string Name, string ContentType, long Size);

/// <param name="Html">The HTML to show in a sandboxed frame; null for a plain-text message.</param>
/// <param name="Text">The plain text (from the HTML when there's none): to quote in a reply.</param>
public record MailMessageDto(uint Uid, string Folder, string Subject, List<MailAddressDto> From, List<MailAddressDto> To, List<MailAddressDto> Cc,
    List<MailAddressDto> ReplyTo, DateTimeOffset Date, string? Html, string Text, List<MailAttachmentDto> Attachments, bool Flagged);

public record MailUpload(string Name, string ContentType, string Base64);

/// <summary>The message a reply answers or a forward passes on.</summary>
public record MailOriginal(string Folder, uint Uid, bool Forward);

/// <param name="To">Addresses separated by commas (or semicolons); Cc and Bcc the same.</param>
/// <param name="Body">Plain text; sent as text and as simple HTML.</param>
public record MailSendRequest(string To, string? Cc, string? Bcc, string? Subject, string? Body, List<MailUpload>? Attachments, MailOriginal? Original);
