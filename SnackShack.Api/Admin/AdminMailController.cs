using SnackShack.Api.Auth;
using SnackShack.Api.Data;
using SnackShack.Api.Mail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SnackShack.Api.Admin;

/// <summary>A company mailbox as the Mail tab lists it; the password never leaves the server.</summary>
/// <param name="Unread">Unread in the inbox (with ?counts=true); null when not asked or the server couldn't be reached.</param>
/// <param name="Error">Why the mail server couldn't be reached, with ?counts=true.</param>
public record MailAccountDto(Guid Id, string Address, string DisplayName, string Username, string ImapHost, int ImapPort, string SmtpHost,
    int SmtpPort, bool SaveSentCopy, string Signature, int? Unread, string? Error);

/// <param name="Password">Required when adding; empty when editing keeps the one saved.</param>
public record MailAccountRequest(string Address, string DisplayName, string? Username, string? Password, string ImapHost, int ImapPort,
    string SmtpHost, int SmtpPort, bool SaveSentCopy, string? Signature);

public record MailUidsRequest(string Folder, List<uint> Uids);
public record MailFlagsRequest(string Folder, List<uint> Uids, bool? Seen, bool? Flagged);
public record MailMoveRequest(string Folder, List<uint> Uids, string To);

/// <summary>
/// The Mail tab: the company's shared mailboxes (support@snackshackrobbery.example.com and the like), read and sent from by every admin.
/// Adding, changing and removing a mailbox is a SuperAdmin's. The mail stays on the mail server (see
/// <see cref="MailboxService"/>).
/// </summary>
[ApiController]
[Route("api/admin/mail")]
[Authorize(Policy = AuthPolicies.AdminAccess)]
[Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.Mail)]
public class AdminMailController(ApiDbContext db, MailboxService mail, TimeProvider time) : ControllerBase
{
    // ---- Mailboxes ----

    [HttpGet("accounts")]
    public async Task<List<MailAccountDto>> Accounts([FromQuery] bool counts = false, CancellationToken ct = default)
    {
        var accounts = await db.MailAccounts.AsNoTracking().OrderBy(a => a.Address).ToListAsync(ct);
        if (!counts)
            return [.. accounts.Select(a => Dto(a, null, null))];
        var unread = await Task.WhenAll(accounts.Select(a => mail.UnreadAsync(a, ct)));
        return [.. accounts.Select((a, i) => Dto(a, unread[i].Unread, unread[i].Error))];
    }

    [HttpPost("accounts")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailMailboxes)]
    public Task<ActionResult<MailAccountDto>> Add(MailAccountRequest request, CancellationToken ct) => Save(null, request, ct);

    [HttpPut("accounts/{id:guid}")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailMailboxes)]
    public Task<ActionResult<MailAccountDto>> Update(Guid id, MailAccountRequest request, CancellationToken ct) => Save(id, request, ct);

    /// <summary>Takes the mailbox off the Mail tab. Its mail stays on the mail server.</summary>
    [HttpDelete("accounts/{id:guid}")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailMailboxes)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken ct)
    {
        var deleted = await db.MailAccounts.Where(a => a.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }

    /// <summary>Checked by signing in over IMAP and SMTP before it's saved, so a wrong password or server shows at once.</summary>
    async Task<ActionResult<MailAccountDto>> Save(Guid? id, MailAccountRequest r, CancellationToken ct)
    {
        var address = r.Address.Trim().ToLowerInvariant();
        if (!MimeKit.MailboxAddress.TryParse(address, out var parsed) || !parsed.Address.Contains('@') || address.Length > 256)
            return Problem(400, "That isn't an email address.");
        if (string.IsNullOrWhiteSpace(r.ImapHost) || string.IsNullOrWhiteSpace(r.SmtpHost))
            return Problem(400, "Give the IMAP and SMTP servers.");
        if (r.ImapPort is < 1 or > 65535 || r.SmtpPort is < 1 or > 65535)
            return Problem(400, "Ports go from 1 to 65535.");
        if (await db.MailAccounts.AnyAsync(a => a.Address == address && a.Id != id, ct))
            return Problem(409, $"{address} is already on the Mail tab.");

        var account = id is { } existing ? await db.MailAccounts.FirstOrDefaultAsync(a => a.Id == existing, ct) : null;
        if (id != null && account == null)
            return NotFound();
        if (account == null && string.IsNullOrEmpty(r.Password))
            return Problem(400, "Give the mailbox's password.");

        var username = string.IsNullOrWhiteSpace(r.Username) ? address : r.Username.Trim();
        var imapHost = r.ImapHost.Trim();
        var smtpHost = r.SmtpHost.Trim();
        var newAccount = account == null;
        account ??= new MailAccount
        {
            CreatedBy = await db.Users.Where(u => u.Id == CallerId).Select(u => u.Email).FirstOrDefaultAsync(ct) ?? "",
            CreatedAt = time.GetUtcNow(),
        };
        // An unchanged password is the one saved, which the test needs too.
        var password = string.IsNullOrEmpty(r.Password) ? null : r.Password;
        try
        {
            await mail.TestAsync(imapHost, r.ImapPort, smtpHost, r.SmtpPort, username,
                password ?? mail.PasswordOf(account), ct);
        }
        catch (MailException e)
        {
            return Problem(e.Status, e.Message);
        }

        account.Address = address;
        account.DisplayName = r.DisplayName.Trim();
        account.Username = username;
        account.ImapHost = imapHost;
        account.ImapPort = r.ImapPort;
        account.SmtpHost = smtpHost;
        account.SmtpPort = r.SmtpPort;
        account.SaveSentCopy = r.SaveSentCopy;
        account.Signature = (r.Signature ?? "").Trim();
        if (account.Signature.Length > 2000)
            account.Signature = account.Signature[..2000];
        if (password != null)
            account.EncryptedPassword = mail.EncryptPassword(account.Id, password);
        account.UpdatedAt = time.GetUtcNow();
        if (newAccount)
            db.MailAccounts.Add(account);
        await db.SaveChangesAsync(ct);
        return Dto(account, null, null);
    }

    // ---- Mail ----

    [HttpGet("accounts/{id:guid}/folders")]
    public Task<IActionResult> Folders(Guid id, CancellationToken ct) => With(id, async a => Ok(await mail.FoldersAsync(a, ct)), ct);

    [HttpGet("accounts/{id:guid}/messages")]
    public Task<IActionResult> Messages(Guid id, [FromQuery] string folder = "INBOX", [FromQuery] int page = 0, [FromQuery] string? q = null,
        CancellationToken ct = default) =>
        With(id, async a => Ok(await mail.MessagesAsync(a, folder, page, q, ct)), ct);

    [HttpGet("accounts/{id:guid}/message")]
    public Task<IActionResult> Message(Guid id, [FromQuery] string folder, [FromQuery] uint uid, CancellationToken ct) =>
        With(id, async a => Ok(await mail.MessageAsync(a, folder, uid, ct)), ct);

    [HttpGet("accounts/{id:guid}/attachment")]
    public Task<IActionResult> Attachment(Guid id, [FromQuery] string folder, [FromQuery] uint uid, [FromQuery] int index, CancellationToken ct) =>
        With(id, async a =>
        {
            var (bytes, name, type) = await mail.AttachmentAsync(a, folder, uid, index, ct);
            return File(bytes, type, name);
        }, ct);

    [HttpPost("accounts/{id:guid}/flags")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailSend)]
    public Task<IActionResult> Flags(Guid id, MailFlagsRequest r, CancellationToken ct) =>
        With(id, async a =>
        {
            await mail.SetFlagsAsync(a, r.Folder, r.Uids, r.Seen, r.Flagged, ct);
            return NoContent();
        }, ct);

    [HttpPost("accounts/{id:guid}/move")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailSend)]
    public Task<IActionResult> Move(Guid id, MailMoveRequest r, CancellationToken ct) =>
        With(id, async a =>
        {
            await mail.MoveAsync(a, r.Folder, r.Uids, r.To, ct);
            return NoContent();
        }, ct);

    /// <summary>Into the trash; from the trash, gone for good.</summary>
    [HttpPost("accounts/{id:guid}/delete")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailSend)]
    public Task<IActionResult> Delete(Guid id, MailUidsRequest r, CancellationToken ct) =>
        With(id, async a =>
        {
            await mail.DeleteAsync(a, r.Folder, r.Uids, ct);
            return NoContent();
        }, ct);

    // Attachments come base64 in the JSON: a third bigger than the files.
    [HttpPost("accounts/{id:guid}/send")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.MailSend)]
    [RequestSizeLimit(MailboxService.MaxAttachmentBytes / 3 * 4 + 1024 * 1024)]
    public Task<IActionResult> Send(Guid id, MailSendRequest r, CancellationToken ct) =>
        With(id, async a =>
        {
            var by = await db.Users.Where(u => u.Id == CallerId).Select(u => u.Email).FirstOrDefaultAsync(ct) ?? CallerId;
            await mail.SendAsync(a, r, by, ct);
            return NoContent();
        }, ct);

    async Task<IActionResult> With(Guid id, Func<MailAccount, Task<IActionResult>> work, CancellationToken ct)
    {
        if (await db.MailAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct) is not { } account)
            return NotFound();
        try
        {
            return await work(account);
        }
        catch (MailException e)
        {
            return Problem(e.Status, e.Message);
        }
    }

    ObjectResult Problem(int status, string message) => Problem(title: message, statusCode: status);

    static MailAccountDto Dto(MailAccount a, int? unread, string? error) =>
        new(a.Id, a.Address, a.DisplayName, a.Username, a.ImapHost, a.ImapPort, a.SmtpHost, a.SmtpPort, a.SaveSentCopy, a.Signature, unread, error);

    string CallerId => User.FindFirst("sub")?.Value ?? "";
}
