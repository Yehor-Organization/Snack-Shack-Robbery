namespace SnackShack.Api.Data;

/// <summary>
/// A company mailbox the web admin's Mail tab reads and sends from (mail_accounts), such as support@snackshackrobbery.example.com: shared by
/// every admin, added by a SuperAdmin. Mail itself stays on the mail server (IMAP to read, SMTP to send); only how to
/// reach it is kept here. The password is encrypted (<see cref="Mail.MailboxService"/>, with ASP.NET's data protection).
/// </summary>
public class MailAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>The address mail is sent from and to, e.g. support@snackshackrobbery.example.com.</summary>
    public string Address { get; set; } = "";
    /// <summary>The name recipients see, e.g. "Snack Shack Robbery".</summary>
    public string DisplayName { get; set; } = "";
    /// <summary>The mail server's sign-in name; usually the address itself.</summary>
    public string Username { get; set; } = "";
    public byte[] EncryptedPassword { get; set; } = [];
    public string ImapHost { get; set; } = "";
    public int ImapPort { get; set; } = 993;
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; } = 587;
    /// <summary>
    /// After sending, a copy goes into the mailbox's Sent folder over IMAP. Off for servers that file it themselves
    /// (Gmail), where it would show twice.
    /// </summary>
    public bool SaveSentCopy { get; set; } = true;
    /// <summary>Put under new messages and replies (plain text); empty for none.</summary>
    public string Signature { get; set; } = "";
    public string CreatedBy { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
