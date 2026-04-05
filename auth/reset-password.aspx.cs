using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace primeonx_next
{
    public partial class reset_password : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string token = (Request.QueryString["token"] ?? "").Trim();

                if (!string.IsNullOrWhiteSpace(token))
                {
                    LoadResetMode(token);
                }
                else
                {
                    ShowRequestMode();
                }
            }
        }

        protected void btnSendResetLink_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowMessage("E-posta adresi boş bırakılamaz.", true);
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowMessage("Geçerli bir e-posta adresi girin.", true);
                return;
            }

            try
            {
                DataRow user = GetUserByEmail(email);

                // Güvenlik için mail var/yok farkını dışarı belli etmiyoruz
                if (user != null)
                {
                    int userId = Convert.ToInt32(user["UserID"]);
                    string fullName = BuildFullName(user["FirstName"], user["Surname"]);
                    string userEmail = Convert.ToString(user["Email"]) ?? "";

                    InvalidateOldTokens(userId);

                    string token = GenerateSecureToken();
                    DateTime expireDate = DateTime.Now.AddMinutes(45);

                    SaveResetToken(userId, token, expireDate);

                    string resetUrl = BuildResetUrl(token);
                    string mailBody = BuildResetMailTemplate(fullName, resetUrl, expireDate);

                    SendHtmlMail(userEmail, "Şifre Yenileme Talebi", mailBody);
                }

                ShowRequestMode();
                txtEmail.Text = "";
                ShowMessage("E-posta adresi sistemde kayıtlıysa şifre yenileme bağlantısı gönderildi.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("İşlem sırasında hata oluştu: " + ex.Message, true);
            }
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string token = (hfToken.Value ?? "").Trim();
            string newPassword = (txtNewPassword.Text ?? "").Trim();
            string confirmPassword = (txtConfirmPassword.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(token))
            {
                ShowRequestMode();
                ShowMessage("Şifre yenileme bağlantısı geçersiz veya eksik.", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ShowMessage("Yeni şifre alanları boş bırakılamaz.", true);
                pnlResetPassword.Visible = true;
                pnlRequestReset.Visible = false;
                pnlSuccess.Visible = false;
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowMessage("Yeni şifre ve tekrar şifresi aynı olmalıdır.", true);
                pnlResetPassword.Visible = true;
                pnlRequestReset.Visible = false;
                pnlSuccess.Visible = false;
                return;
            }

            string passwordRuleError = ValidatePassword(newPassword);
            if (!string.IsNullOrWhiteSpace(passwordRuleError))
            {
                ShowMessage(passwordRuleError, true);
                pnlResetPassword.Visible = true;
                pnlRequestReset.Visible = false;
                pnlSuccess.Visible = false;
                return;
            }

            try
            {
                DataRow tokenRow = GetValidTokenRow(token);
                if (tokenRow == null)
                {
                    ShowRequestMode();
                    ShowMessage("Bağlantı geçersiz, kullanılmış veya süresi dolmuş.", true);
                    return;
                }

                int resetId = Convert.ToInt32(tokenRow["ResetID"]);
                int userId = Convert.ToInt32(tokenRow["UserID"]);
                string email = Convert.ToString(tokenRow["Email"]) ?? "";
                string fullName = BuildFullName(tokenRow["FirstName"], tokenRow["Surname"]);

                string passwordHash = HashPassword(newPassword);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlTransaction tr = conn.BeginTransaction();

                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE Users
SET PasswordHash = @PasswordHash,
    ModifiedBy = @ModifiedBy,
    ModifiedDate = GETDATE()
WHERE UserID = @UserID;", conn, tr))
                        {
                            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 100).Value = passwordHash;
                            cmd.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar, 50).Value = "Sistem";
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE PasswordResetTokens
SET Used = 1,
    UsedDate = GETDATE()
WHERE ResetID = @ResetID;", conn, tr))
                        {
                            cmd.Parameters.Add("@ResetID", SqlDbType.Int).Value = resetId;
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE PasswordResetTokens
SET Used = 1,
    UsedDate = GETDATE()
WHERE UserID = @UserID
  AND Used = 0
  AND ResetID <> @ResetID;", conn, tr))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmd.Parameters.Add("@ResetID", SqlDbType.Int).Value = resetId;
                            cmd.ExecuteNonQuery();
                        }

                        InsertSystemNotification(conn, tr, userId,
                            "Şifre Değiştirildi",
                            "Şifreniz başarıyla değiştirilmiştir.",
                            "ChangePassword");

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }

                try
                {
                    string infoMail = BuildPasswordChangedMailTemplate(fullName, email);
                    SendHtmlMail(email, "Şifreniz Değiştirildi", infoMail);
                }
                catch
                {
                    // Mail gitmese bile şifre değişikliği başarılı kaldırılsın
                }

                pnlAlert.Visible = false;
                pnlRequestReset.Visible = false;
                pnlResetPassword.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (Exception ex)
            {
                ShowMessage("Şifre güncellenirken hata oluştu: " + ex.Message, true);
                pnlResetPassword.Visible = true;
                pnlRequestReset.Visible = false;
                pnlSuccess.Visible = false;
            }
        }

        private void ShowRequestMode()
        {
            pnlRequestReset.Visible = true;
            pnlResetPassword.Visible = false;
            pnlSuccess.Visible = false;
            hfToken.Value = "";
            hfUserId.Value = "";
            litUserEmail.Text = "";
        }

        private void LoadResetMode(string token)
        {
            try
            {
                DataRow tokenRow = GetValidTokenRow(token);

                if (tokenRow == null)
                {
                    ShowRequestMode();
                    ShowMessage("Bağlantı geçersiz, kullanılmış veya süresi dolmuş.", true);
                    return;
                }

                hfToken.Value = token;
                hfUserId.Value = Convert.ToString(tokenRow["UserID"]) ?? "0";
                litUserEmail.Text = Server.HtmlEncode(Convert.ToString(tokenRow["Email"]) ?? "-");

                pnlRequestReset.Visible = false;
                pnlResetPassword.Visible = true;
                pnlSuccess.Visible = false;
                pnlAlert.Visible = false;
            }
            catch (Exception ex)
            {
                ShowRequestMode();
                ShowMessage("Bağlantı kontrol edilirken hata oluştu: " + ex.Message, true);
            }
        }

        private DataRow GetUserByEmail(string email)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 UserID, FirstName, Surname, Email, Status
FROM Users
WHERE Email = @Email
ORDER BY UserID DESC;", conn))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        private DataRow GetValidTokenRow(string token)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    prt.ResetID,
    prt.UserID,
    prt.ResetToken,
    prt.ExpireDate,
    prt.Used,
    u.Email,
    u.FirstName,
    u.Surname
FROM PasswordResetTokens prt
INNER JOIN Users u ON u.UserID = prt.UserID
WHERE prt.ResetToken = @ResetToken
  AND ISNULL(prt.Used, 0) = 0
  AND prt.ExpireDate >= GETDATE()
ORDER BY prt.ResetID DESC;", conn))
            {
                cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 200).Value = token;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        private void SaveResetToken(int userId, string token, DateTime expireDate)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO PasswordResetTokens
(
    UserID,
    ResetToken,
    ExpireDate,
    Used,
    CreatedDate,
    RequestIP
)
VALUES
(
    @UserID,
    @ResetToken,
    @ExpireDate,
    0,
    GETDATE(),
    @RequestIP
);", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 200).Value = token;
                cmd.Parameters.Add("@ExpireDate", SqlDbType.DateTime).Value = expireDate;
                cmd.Parameters.Add("@RequestIP", SqlDbType.NVarChar, 100).Value = GetClientIp();

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void InvalidateOldTokens(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE PasswordResetTokens
SET Used = 1,
    UsedDate = GETDATE()
WHERE UserID = @UserID
  AND ISNULL(Used, 0) = 0;", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertSystemNotification(SqlConnection conn, SqlTransaction tr, int userId, string title, string message, string type)
        {
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
            bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasAudience = HasColumnSafe("Notifications", "Audience");
            bool hasPriority = HasColumnSafe("Notifications", "Priority");
            bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
            bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
            bool hasType = HasColumnSafe("Notifications", "NotificationType");

            string cols = "UserID, Title, Message";
            string vals = "@UserID, @Title, @Message";

            if (hasType) { cols += ", NotificationType"; vals += ", @NotificationType"; }
            if (hasIsRead) { cols += ", IsRead"; vals += ", 0"; }
            if (hasIsSent) { cols += ", IsSent"; vals += ", 1"; }
            if (hasChannel) { cols += ", Channel"; vals += ", @Channel"; }
            if (hasAudience) { cols += ", Audience"; vals += ", @Audience"; }
            if (hasPriority) { cols += ", Priority"; vals += ", 0"; }
            if (hasSendCount) { cols += ", SendCount"; vals += ", 1"; }
            if (hasLastSentAt) { cols += ", LastSentAt"; vals += ", GETDATE()"; }
            if (hasCreatedAt) { cols += ", CreatedAt"; vals += ", GETDATE()"; }
            else if (hasCreatedDate) { cols += ", CreatedDate"; vals += ", GETDATE()"; }

            using (SqlCommand cmd = new SqlCommand("INSERT INTO Notifications (" + cols + ") VALUES (" + vals + ");", conn, tr))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;

                if (hasType) cmd.Parameters.Add("@NotificationType", SqlDbType.NVarChar, 100).Value = type;
                if (hasChannel) cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = "InApp";
                if (hasAudience) cmd.Parameters.Add("@Audience", SqlDbType.NVarChar, 50).Value = "system";

                cmd.ExecuteNonQuery();
            }
        }

        private bool HasColumnSafe(string tableName, string columnName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @TableName
  AND COLUMN_NAME = @ColumnName;", conn))
                {
                    cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
                    cmd.Parameters.Add("@ColumnName", SqlDbType.NVarChar, 128).Value = columnName;
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void SendHtmlMail(string toEmail, string subject, string htmlBody)
        {
            string host = ConfigurationManager.AppSettings["CONTACT_SMTP_HOST"] ?? "";
            string smtpUser = ConfigurationManager.AppSettings["CONTACT_SMTP_USER"] ?? "";
            string smtpPass = ConfigurationManager.AppSettings["CONTACT_SMTP_PASSWORD"] ?? "";
            string fromMail = ConfigurationManager.AppSettings["CONTACT_MAIL_FROM"] ?? smtpUser;
            string bcc = ConfigurationManager.AppSettings["CONTACT_MAIL_BCC"] ?? "";

            int port = 587;
            int.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_PORT"], out port);

            bool enableSsl = false;
            bool.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_ENABLESSL"], out enableSsl);

            if (string.IsNullOrWhiteSpace(host))
                throw new Exception("SMTP ayarları eksik. CONTACT_SMTP_HOST boş.");

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromMail, "primeonX");
                mail.To.Add(new MailAddress(toEmail));

                if (!string.IsNullOrWhiteSpace(bcc))
                    mail.Bcc.Add(new MailAddress(bcc));

                mail.Subject = subject;
                mail.Body = htmlBody;
                mail.IsBodyHtml = true;
                mail.SubjectEncoding = Encoding.UTF8;
                mail.BodyEncoding = Encoding.UTF8;

                using (SmtpClient client = new SmtpClient(host, port))
                {
                    client.EnableSsl = enableSsl;
                    client.Timeout = 30000;
                    client.UseDefaultCredentials = false;

                    if (!string.IsNullOrWhiteSpace(smtpUser))
                        client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                    client.Send(mail);
                }
            }
        }

        private string BuildResetMailTemplate(string fullName, string resetUrl, DateTime expireDate)
        {
            string safeName = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "Değerli Kullanıcımız" : fullName);
            string safeUrl = HttpUtility.HtmlEncode(resetUrl);
            string expireText = expireDate.ToString("dd.MM.yyyy HH:mm");

            return @"
<!DOCTYPE html>
<html lang='tr'>
<head>
    <meta charset='utf-8' />
    <title>Şifre Yenileme</title>
</head>
<body style='margin:0;padding:0;background:#f1f5f9;font-family:Arial,Helvetica,sans-serif;color:#0f172a;'>
    <table width='100%' cellpadding='0' cellspacing='0' border='0' style='background:#f1f5f9;padding:28px 12px;'>
        <tr>
            <td align='center'>
                <table width='100%' cellpadding='0' cellspacing='0' border='0' style='max-width:680px;background:#ffffff;border-radius:24px;overflow:hidden;box-shadow:0 18px 50px rgba(15,23,42,.12);'>
                    <tr>
                        <td style='padding:0;background:linear-gradient(135deg,#2563eb 0%,#0ea5e9 55%,#22c55e 100%);'>
                            <div style='padding:34px 34px 28px 34px;text-align:center;'>
                                <div style='width:72px;height:72px;border-radius:20px;background:rgba(255,255,255,.15);display:inline-flex;align-items:center;justify-content:center;margin-bottom:16px;'>
                                    <img src='https://dummyimage.com/42x42/ffffff/2563eb.png&text=P' alt='primeonX' style='display:block;border:0;max-width:42px;' />
                                </div>
                                <div style='font-size:12px;letter-spacing:.6px;font-weight:700;color:#dbeafe;text-transform:uppercase;margin-bottom:8px;'>primeonX Güvenlik Merkezi</div>
                                <div style='font-size:28px;line-height:1.25;font-weight:700;color:#ffffff;'>Şifre Yenileme Talebi</div>
                                <div style='font-size:15px;line-height:1.7;color:rgba(255,255,255,.88);margin-top:10px;'>
                                    Hesabınız için yeni şifre oluşturma bağlantınız hazır.
                                </div>
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:34px;'>
                            <div style='font-size:16px;line-height:1.8;color:#334155;'>
                                Merhaba <strong>" + safeName + @"</strong>,
                                <br /><br />
                                Şifre yenileme talebiniz alınmıştır. Aşağıdaki butona tıklayarak yeni şifrenizi güvenli şekilde belirleyebilirsiniz.
                            </div>

                            <div style='margin:26px 0 22px 0;text-align:center;'>
                                <a href='" + safeUrl + @"'
                                   style='display:inline-block;background:linear-gradient(135deg,#2563eb 0%,#0ea5e9 100%);color:#ffffff;text-decoration:none;font-weight:700;font-size:15px;padding:16px 28px;border-radius:14px;box-shadow:0 14px 30px rgba(37,99,235,.22);'>
                                    Şifremi Yenile
                                </a>
                            </div>

                            <div style='background:#f8fafc;border:1px solid #e2e8f0;border-radius:16px;padding:16px 18px;margin-bottom:18px;'>
                                <div style='font-size:14px;font-weight:700;color:#0f172a;margin-bottom:8px;'>Bağlantı Bilgisi</div>
                                <div style='font-size:14px;line-height:1.8;color:#475569;'>
                                    Bu bağlantı <strong>" + expireText + @"</strong> tarihine kadar geçerlidir ve tek kullanımlıktır.
                                </div>
                            </div>

                            <div style='font-size:14px;line-height:1.8;color:#64748b;'>
                                Bu işlemi siz yapmadıysanız bu e-postayı dikkate almayabilirsiniz. Şifreniz mevcut haliyle kalır.
                            </div>

                            <div style='margin-top:26px;padding-top:18px;border-top:1px solid #e2e8f0;font-size:12px;line-height:1.8;color:#94a3b8;word-break:break-all;'>
                                Buton çalışmazsa bağlantıyı tarayıcınıza yapıştırın:<br />
                                " + safeUrl + @"
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:18px 24px;background:#f8fafc;border-top:1px solid #e2e8f0;text-align:center;font-size:12px;color:#64748b;'>
                            © " + DateTime.Now.Year + @" primeonX • Sistem mesajıdır
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
        }

        private string BuildPasswordChangedMailTemplate(string fullName, string email)
        {
            string safeName = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "Değerli Kullanıcımız" : fullName);
            string safeEmail = HttpUtility.HtmlEncode(email ?? "");

            return @"
<!DOCTYPE html>
<html lang='tr'>
<head>
    <meta charset='utf-8' />
    <title>Şifre Değiştirildi</title>
</head>
<body style='margin:0;padding:0;background:#f1f5f9;font-family:Arial,Helvetica,sans-serif;color:#0f172a;'>
    <table width='100%' cellpadding='0' cellspacing='0' border='0' style='background:#f1f5f9;padding:28px 12px;'>
        <tr>
            <td align='center'>
                <table width='100%' cellpadding='0' cellspacing='0' border='0' style='max-width:680px;background:#ffffff;border-radius:24px;overflow:hidden;box-shadow:0 18px 50px rgba(15,23,42,.12);'>
                    <tr>
                        <td style='padding:0;background:linear-gradient(135deg,#16a34a 0%,#22c55e 100%);'>
                            <div style='padding:34px 34px 28px 34px;text-align:center;'>
                                <div style='font-size:28px;line-height:1.25;font-weight:700;color:#ffffff;'>Şifreniz Değiştirildi</div>
                                <div style='font-size:15px;line-height:1.7;color:rgba(255,255,255,.88);margin-top:10px;'>
                                    Hesap güvenliği işlemi başarıyla tamamlandı.
                                </div>
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:34px;'>
                            <div style='font-size:16px;line-height:1.8;color:#334155;'>
                                Merhaba <strong>" + safeName + @"</strong>,
                                <br /><br />
                                <strong>" + safeEmail + @"</strong> hesabına ait şifre başarıyla değiştirilmiştir.
                            </div>

                            <div style='background:#f8fafc;border:1px solid #e2e8f0;border-radius:16px;padding:16px 18px;margin:22px 0;'>
                                <div style='font-size:14px;line-height:1.8;color:#475569;'>
                                    Eğer bu işlemi siz yapmadıysanız, lütfen en kısa sürede sistem yöneticiniz ile iletişime geçin.
                                </div>
                            </div>

                            <div style='font-size:14px;line-height:1.8;color:#64748b;'>
                                Bu e-posta bilgilendirme amaçlıdır. Sistem tarafından otomatik gönderilmiştir.
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:18px 24px;background:#f8fafc;border-top:1px solid #e2e8f0;text-align:center;font-size:12px;color:#64748b;'>
                            © " + DateTime.Now.Year + @" primeonX • Sistem mesajıdır
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
        }

        private string BuildResetUrl(string token)
        {
            string absoluteRoot = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/");
            return absoluteRoot.TrimEnd('/') + "/reset-password.aspx?token=" + HttpUtility.UrlEncode(token);
        }

        private string GenerateSecureToken()
        {
            byte[] data = new byte[32];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }

            string token = Convert.ToBase64String(data)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");

            return token;
        }

        private string HashPassword(string password)
        {
            // Login tarafında da aynı hash mantığı kullanılmalı.
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                    sb.Append(hash[i].ToString("x2"));

                return sb.ToString(); // 64 karakter
            }
        }

        private string ValidatePassword(string password)
        {
            if (password.Length < 8)
                return "Şifre en az 8 karakter olmalıdır.";

            if (!Regex.IsMatch(password, "[A-Z]"))
                return "Şifre en az 1 büyük harf içermelidir.";

            if (!Regex.IsMatch(password, "[a-z]"))
                return "Şifre en az 1 küçük harf içermelidir.";

            if (!Regex.IsMatch(password, "[0-9]"))
                return "Şifre en az 1 rakam içermelidir.";

            return "";
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private string BuildFullName(object firstName, object surname)
        {
            string fn = firstName == null || firstName == DBNull.Value ? "" : firstName.ToString().Trim();
            string sn = surname == null || surname == DBNull.Value ? "" : surname.ToString().Trim();
            string name = (fn + " " + sn).Trim();
            return string.IsNullOrWhiteSpace(name) ? "Kullanıcı" : name;
        }

        private string GetClientIp()
        {
            try
            {
                string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (!string.IsNullOrWhiteSpace(ip))
                    return ip.Split(',')[0].Trim();

                return Request.ServerVariables["REMOTE_ADDR"] ?? "";
            }
            catch
            {
                return "";
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            pnlAlert.Visible = true;
            divAlert.Attributes["class"] = isError
                ? "alert alert-danger border-0 rounded-3 mb-0"
                : "alert alert-success border-0 rounded-3 mb-0";

            divAlert.InnerText = message;
        }
    }
}