using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;

namespace primeonx_next
{
    public partial class admin_user_edit : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_user_edit.view");

            if (!IsPostBack)
            {
                string userId = Request.QueryString["id"];
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    hdnUserID.Value = userId;
                    LoadUser(userId);
                }
            }
        }

        private void LoadUser(string userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM users WHERE UserID=@UserID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowErrorPopup("Kullanıcı bulunamadı.");
                            return;
                        }

                        txtFirstName.Text = Convert.ToString(reader["FirstName"]);
                        txtSurname.Text = Convert.ToString(reader["Surname"]);

                        if (reader["BirthDate"] != DBNull.Value &&
                            DateTime.TryParse(Convert.ToString(reader["BirthDate"]), out DateTime dt))
                        {
                            txtBirthdate.Text = dt.ToString("yyyy-MM-dd");
                        }

                        string gender = Convert.ToString(reader["Gender"]);
                        if (ddlGender.Items.FindByValue(gender) != null)
                            ddlGender.SelectedValue = gender;

                        txtDocNum.Text = Convert.ToString(reader["DocNumber"]);

                        string role = Convert.ToString(reader["Roles"]).Trim().ToLowerInvariant();
                        switch (role)
                        {
                            case "superuser":
                                ddlRoles.SelectedValue = "superuser";
                                break;
                            case "employee":
                                ddlRoles.SelectedValue = "employee";
                                break;
                            case "instructor":
                                ddlRoles.SelectedValue = "instructor";
                                break;
                            case "student":
                                ddlRoles.SelectedValue = "student";
                                break;
                            case "marketing":
                                ddlRoles.SelectedValue = "marketing";
                                break;
                            case "user":
                                ddlRoles.SelectedValue = "user";
                                break;
                            default:
                                ddlRoles.SelectedValue = "";
                                break;
                        }

                        txtUsername.Text = Convert.ToString(reader["Username"]);
                        txtEmail.Text = Convert.ToString(reader["Email"]);
                        txtPhone.Text = NormalizePhoneForInput(Convert.ToString(reader["Phone"]));
                        txtAddress.Text = Convert.ToString(reader["Address"]);
                        txtCityCountry.Text = Convert.ToString(reader["CityCountry"]);
                        txtFacebook.Text = Convert.ToString(reader["SocialFacebook"]);
                        txtInstagram.Text = Convert.ToString(reader["SocialInstagram"]);
                        txtLinkedIn.Text = Convert.ToString(reader["SocialLinkedIn"]);
                        txtWeb.Text = Convert.ToString(reader["SocialWeb"]);
                        hdnStatus.Value = Convert.ToString(reader["Status"]);

                        string profilePic = Convert.ToString(reader["ProfilePic"]);
                        imgAvatar.ImageUrl = string.IsNullOrWhiteSpace(profilePic)
                            ? ResolveUrl("~/assets/images/users/user-vector.png")
                            : profilePic;
                    }
                }
            }
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.user.edit"))
            {
                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            string userId = hdnUserID.Value.Trim();
            if (string.IsNullOrWhiteSpace(userId))
            {
                ShowErrorPopup("Geçersiz kullanıcı bilgisi.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(ddlRoles.SelectedValue))
            {
                ShowErrorPopup("Lütfen zorunlu alanları doldurun.");
                return;
            }

            if (txtDocNum.Text.Trim().Length != 11)
            {
                ShowErrorPopup("TC Kimlik numarası 11 hane olmalıdır.");
                return;
            }

            if (!long.TryParse(txtDocNum.Text.Trim(), out _))
            {
                ShowErrorPopup("TC Kimlik numarası yalnızca rakamlardan oluşmalıdır.");
                return;
            }

            string phoneDigits = NormalizePhoneForInput(txtPhone.Text);
            if (!string.IsNullOrWhiteSpace(phoneDigits) && phoneDigits.Length != 11)
            {
                ShowErrorPopup("Telefon numarası 11 hane olmalıdır.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtUsername.Text) &&
                System.Text.RegularExpressions.Regex.IsMatch(txtUsername.Text, @"[^a-zA-Z0-9_]"))
            {
                ShowErrorPopup("Kullanıcı adı yalnızca İngilizce harf, rakam ve alt çizgi içerebilir.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                ShowErrorPopup("Geçerli bir e-posta giriniz.");
                return;
            }

            string passwordHash = null;
            bool passwordChanged = false;

            if (!string.IsNullOrWhiteSpace(txtNewPass.Text))
            {
                if (!IsStrongPassword(txtNewPass.Text))
                {
                    ShowErrorPopup("Şifre yeterince güçlü değil.");
                    return;
                }

                if (txtNewPass.Text != txtConfirmPass.Text)
                {
                    ShowErrorPopup("Şifreler uyuşmuyor.");
                    return;
                }

                passwordHash = HashPassword(txtNewPass.Text);
                passwordChanged = true;
            }

            if (!DateTime.TryParse(txtBirthdate.Text, out DateTime birthDate))
            {
                ShowErrorPopup("Geçerli bir doğum tarihi giriniz.");
                return;
            }

            string picPath = imgAvatar.ImageUrl;

            if (fuAvatar.HasFile)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer Gm6C-zYmTqGrg3qDeocJmvnQRzstYFQ9N-aC1wV3");

                        using (var content = new MultipartFormDataContent())
                        {
                            var streamContent = new StreamContent(fuAvatar.PostedFile.InputStream);
                            streamContent.Headers.ContentType = new MediaTypeHeaderValue(fuAvatar.PostedFile.ContentType);
                            content.Add(streamContent, "file", fuAvatar.FileName);

                            string url = "https://api.cloudflare.com/client/v4/accounts/9ed42d82f7664bef5d47fe1f3058d98b/images/v1";
                            var response = await client.PostAsync(url, content);
                            var jsonString = await response.Content.ReadAsStringAsync();
                            var json = JObject.Parse(jsonString);

                            if ((bool)json["success"])
                            {
                                if (json["result"]?["variants"] != null && json["result"]["variants"].HasValues)
                                    picPath = json["result"]["variants"][0].ToString();
                                else if (json["result"]?["id"] != null)
                                    picPath = $"https://imagedelivery.net/JkYbR4Ytx76V72J4adx4DA/{json["result"]["id"]}/public";
                            }
                            else
                            {
                                ShowErrorPopup("Resim yükleme başarısız.");
                                return;
                            }
                        }
                    }
                }
                catch
                {
                    ShowErrorPopup("Fotoğraf yükleme sırasında bir hata oluştu.");
                    return;
                }
            }

            string oldFirstName = "";
            string oldSurname = "";
            string oldRole = "";
            string oldEmail = "";
            string oldPhone = "";
            string oldStatus = "";
            string oldUsername = "";
            string oldDocNumber = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        using (SqlCommand oldCmd = new SqlCommand(@"
SELECT FirstName, Surname, Roles, Email, Phone, Status, Username, DocNumber
FROM users
WHERE UserID=@UserID", conn, tran))
                        {
                            oldCmd.Parameters.AddWithValue("@UserID", userId);

                            using (SqlDataReader rd = oldCmd.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    oldFirstName = rd["FirstName"] != DBNull.Value ? rd["FirstName"].ToString() : "";
                                    oldSurname = rd["Surname"] != DBNull.Value ? rd["Surname"].ToString() : "";
                                    oldRole = rd["Roles"] != DBNull.Value ? rd["Roles"].ToString() : "";
                                    oldEmail = rd["Email"] != DBNull.Value ? rd["Email"].ToString() : "";
                                    oldPhone = rd["Phone"] != DBNull.Value ? rd["Phone"].ToString() : "";
                                    oldStatus = rd["Status"] != DBNull.Value ? rd["Status"].ToString() : "";
                                    oldUsername = rd["Username"] != DBNull.Value ? rd["Username"].ToString() : "";
                                    oldDocNumber = rd["DocNumber"] != DBNull.Value ? rd["DocNumber"].ToString() : "";
                                }
                            }
                        }

                        StringBuilder query = new StringBuilder(@"
UPDATE users SET
    ProfilePic=@ProfilePic,
    Roles=@Roles,
    FirstName=@FirstName,
    Surname=@Surname,
    BirthDate=@BirthDate,
    Gender=@Gender,
    DocNumber=@DocNumber,
    Email=@Email,
    Phone=@Phone,
    Address=@Address,
    CityCountry=@CityCountry,
    SocialFacebook=@SocialFacebook,
    SocialInstagram=@SocialInstagram,
    SocialLinkedIn=@SocialLinkedIn,
    SocialWeb=@SocialWeb,
    Status=@Status");

                        if (passwordHash != null)
                            query.Append(", PasswordHash=@PasswordHash");

                        query.Append(" WHERE UserID=@UserID");

                        string newRole = ddlRoles.SelectedValue.Trim().ToLowerInvariant();

                        using (SqlCommand cmd = new SqlCommand(query.ToString(), conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ProfilePic", string.IsNullOrWhiteSpace(picPath) ? (object)DBNull.Value : picPath);
                            cmd.Parameters.AddWithValue("@Roles", newRole);
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@Surname", txtSurname.Text.Trim());
                            cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                            cmd.Parameters.AddWithValue("@Gender", string.IsNullOrWhiteSpace(ddlGender.SelectedValue) ? (object)DBNull.Value : ddlGender.SelectedValue);
                            cmd.Parameters.AddWithValue("@DocNumber", txtDocNum.Text.Trim());
                            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(phoneDigits) ? (object)DBNull.Value : phoneDigits);
                            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                            cmd.Parameters.AddWithValue("@CityCountry", string.IsNullOrWhiteSpace(txtCityCountry.Text) ? (object)DBNull.Value : txtCityCountry.Text.Trim());
                            cmd.Parameters.AddWithValue("@SocialFacebook", string.IsNullOrWhiteSpace(txtFacebook.Text) ? (object)DBNull.Value : txtFacebook.Text.Trim());
                            cmd.Parameters.AddWithValue("@SocialInstagram", string.IsNullOrWhiteSpace(txtInstagram.Text) ? (object)DBNull.Value : txtInstagram.Text.Trim());
                            cmd.Parameters.AddWithValue("@SocialLinkedIn", string.IsNullOrWhiteSpace(txtLinkedIn.Text) ? (object)DBNull.Value : txtLinkedIn.Text.Trim());
                            cmd.Parameters.AddWithValue("@SocialWeb", string.IsNullOrWhiteSpace(txtWeb.Text) ? (object)DBNull.Value : txtWeb.Text.Trim());
                            cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(hdnStatus.Value) ? "Active" : hdnStatus.Value);
                            cmd.Parameters.AddWithValue("@UserID", userId);

                            if (passwordHash != null)
                                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                            cmd.ExecuteNonQuery();
                        }

                        if (string.Equals(newRole, "instructor", StringComparison.OrdinalIgnoreCase))
                        {
                            ClearInstructorUserOverrides(userId, conn, tran);
                        }

                        tran.Commit();
                    }
                    catch (SqlException ex)
                    {
                        try { tran.Rollback(); } catch { }

                        if (ex.Number == 2627 || ex.Number == 2601)
                            ShowErrorPopup("Bu kullanıcı adı, e-posta veya TC Kimlik zaten kayıtlı.");
                        else
                            ShowErrorPopup("Güncelleme sırasında veritabanı hatası oluştu.");

                        return;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        ShowErrorPopup("Güncelleme sırasında beklenmeyen bir hata oluştu.");
                        return;
                    }
                }

                try
                {
                    PermissionHelper.ClearCache();
                }
                catch
                {
                }

                try
                {
                    string newFirstName = txtFirstName.Text.Trim();
                    string newSurname = txtSurname.Text.Trim();
                    string newRole = ddlRoles.SelectedValue.Trim().ToLowerInvariant();
                    string newEmail = txtEmail.Text.Trim();
                    string newPhone = phoneDigits;
                    string newStatus = string.IsNullOrWhiteSpace(hdnStatus.Value) ? "Active" : hdnStatus.Value;
                    string newUsername = txtUsername.Text.Trim();
                    string newDocNumber = txtDocNum.Text.Trim();

                    string description =
                        "Ad Soyad: " + (oldFirstName + " " + oldSurname).Trim() + " -> " + (newFirstName + " " + newSurname).Trim() +
                        " | Username: " + (string.IsNullOrWhiteSpace(oldUsername) ? "-" : oldUsername) + " -> " + (string.IsNullOrWhiteSpace(newUsername) ? "-" : newUsername) +
                        " | Email: " + (string.IsNullOrWhiteSpace(oldEmail) ? "-" : oldEmail) + " -> " + (string.IsNullOrWhiteSpace(newEmail) ? "-" : newEmail) +
                        " | Telefon: " + (string.IsNullOrWhiteSpace(oldPhone) ? "-" : oldPhone) + " -> " + (string.IsNullOrWhiteSpace(newPhone) ? "-" : newPhone) +
                        " | Rol: " + (string.IsNullOrWhiteSpace(oldRole) ? "-" : oldRole) + " -> " + (string.IsNullOrWhiteSpace(newRole) ? "-" : newRole) +
                        " | Durum: " + (string.IsNullOrWhiteSpace(oldStatus) ? "-" : oldStatus) + " -> " + (string.IsNullOrWhiteSpace(newStatus) ? "-" : newStatus) +
                        " | TC: " + (string.IsNullOrWhiteSpace(oldDocNumber) ? "-" : oldDocNumber) + " -> " + (string.IsNullOrWhiteSpace(newDocNumber) ? "-" : newDocNumber);

                    if (passwordChanged)
                        description += " | Şifre: Değiştirildi";

                    int parsedUserId;
                    int? entityUserId = int.TryParse(userId, out parsedUserId) ? parsedUserId : (int?)null;

                    LogHelper.Log(
                        actionType: "Update",
                        title: "Kullanıcı bilgileri güncellendi",
                        description: description,
                        entityType: "User",
                        entityId: entityUserId,
                        isSuccess: true
                    );
                }
                catch
                {
                }

                ShowSuccessPopup("Kullanıcı başarıyla güncellendi.");
            }
            catch
            {
                ShowErrorPopup("Güncelleme sırasında beklenmeyen bir hata oluştu.");
            }
        }

        private void ClearInstructorUserOverrides(string userId, SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
DELETE up
FROM UserPermissions up
INNER JOIN Permissions p ON p.PermissionID = up.PermissionID
WHERE up.UserID = @UserID
  AND LOWER(p.PermissionKey) NOT IN
(
    'page.course_list.view',
    'page.course_add.view',
    'page.course_edit.view',
    'page.course_schedule.view',
    'page.client_course_list.view',
    'action.course.add',
    'action.course.edit',
    'action.course.delete',
    'action.course.schedule_edit'
);";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.ExecuteNonQuery();
            }
        }

        private string NormalizePhoneForInput(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return "";

            string digits = System.Text.RegularExpressions.Regex.Replace(phone, @"\D", "");

            if (digits.StartsWith("90") && digits.Length == 12)
                digits = "0" + digits.Substring(2);

            return digits;
        }

        private bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;
            if (password.Length < 8) return false;
            if (!System.Text.RegularExpressions.Regex.IsMatch(password, "[A-Z]")) return false;
            if (!System.Text.RegularExpressions.Regex.IsMatch(password, "[a-z]")) return false;
            if (!System.Text.RegularExpressions.Regex.IsMatch(password, "[0-9]")) return false;
            if (!System.Text.RegularExpressions.Regex.IsMatch(password, "[^A-Za-z0-9]")) return false;
            return true;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private void ShowSuccessPopup(string message)
        {
            string safe = HttpUtility.JavaScriptStringEncode(message);
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "adminUserEditSuccess",
                $@"Swal.fire({{
                        icon: 'success',
                        title: 'Başarılı',
                        text: '{safe}',
                        confirmButtonText: 'Tamam'
                    }});",
                true
            );
        }

        private void ShowErrorPopup(string message)
        {
            string safe = HttpUtility.JavaScriptStringEncode(message);
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "adminUserEditError",
                $@"Swal.fire({{
                        icon: 'error',
                        title: 'Hata',
                        text: '{safe}',
                        confirmButtonText: 'Tamam'
                    }});",
                true
            );
        }
    }
}