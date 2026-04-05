using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;

namespace primeonx_next
{
    public partial class member_add : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private const string DefaultRole = "Student";

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_add.view");

            if (!IsPostBack)
            {
                hdnCreatedBy.Value = Session["UserId"] != null ? Session["UserId"].ToString() : "System";
                hdnCreatedDate.Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                hdnStatus.Value = "Active";

                ddlRoles.Items.Clear();
                ddlRoles.Items.Add(new System.Web.UI.WebControls.ListItem("Müşteri", DefaultRole));
                ddlRoles.SelectedValue = DefaultRole;

                ApplyCreatePermissions();
            }
        }

        private void ApplyCreatePermissions()
        {
            bool canCreate = PermissionHelper.Has("action.user.create");

            btnSubmit.Visible = canCreate;
            pnlReadOnlyInfo.Visible = !canCreate;
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.user.create"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Üye ekleme yetkisiz denemesi",
                    description: "Kullanıcı member-add sayfasında üye ekleme işlemini yetkisiz olarak denedi.",
                    entityType: "Member",
                    entityId: null,
                    isSuccess: false
                );

                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtDocNum.Text) ||
                string.IsNullOrWhiteSpace(txtBirthdate.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPass.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowErrorPopup("Lütfen tüm zorunlu alanları doldurun!");
                return;
            }

            if (txtDocNum.Text.Length != 11 || !long.TryParse(txtDocNum.Text, out _))
            {
                ShowErrorPopup("TC Kimlik Numarası 11 haneli olmalıdır!");
                return;
            }

            if (System.Text.RegularExpressions.Regex.IsMatch(txtUsername.Text, "[^a-zA-Z0-9_]"))
            {
                ShowErrorPopup("Kullanıcı adı Türkçe karakter veya boşluk içeremez!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && (txtPhone.Text.Length != 10 || !long.TryParse(txtPhone.Text, out _)))
            {
                ShowErrorPopup("Telefon numarası 10 haneli olmalıdır!");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                ShowErrorPopup("Geçerli bir e-posta giriniz!");
                return;
            }

            if (!IsStrongPassword(txtNewPass.Text))
            {
                ShowErrorPopup("Şifre yeterince güçlü değil!");
                return;
            }

            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                ShowErrorPopup("Şifreler uyuşmuyor!");
                return;
            }

            if (!DateTime.TryParse(txtBirthdate.Text, out DateTime birthdate))
            {
                ShowErrorPopup("Geçersiz doğum tarihi!");
                return;
            }

            string picPath = string.Empty;

            if (fuAvatar.HasFile)
            {
                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer Gm6C-zYmTqGrg3qDeocJmvnQRzstYFQ9N-aC1wV3");

                        using (MultipartFormDataContent content = new MultipartFormDataContent())
                        {
                            StreamContent streamContent = new StreamContent(fuAvatar.PostedFile.InputStream);
                            streamContent.Headers.ContentType = new MediaTypeHeaderValue(fuAvatar.PostedFile.ContentType);
                            content.Add(streamContent, "file", Path.GetFileName(fuAvatar.FileName));

                            string url = "https://api.cloudflare.com/client/v4/accounts/9ed42d82f7664bef5d47fe1f3058d98b/images/v1";
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            string jsonString = await response.Content.ReadAsStringAsync();
                            JObject json = JObject.Parse(jsonString);

                            if ((bool)json["success"])
                            {
                                if (json["result"]?["variants"] != null && json["result"]["variants"].HasValues)
                                    picPath = json["result"]["variants"][0].ToString();
                                else if (json["result"]?["id"] != null)
                                    picPath = $"https://imagedelivery.net/JkYbR4Ytx76V72J4adx4DA/{json["result"]["id"]}/public";
                            }
                            else
                            {
                                ShowErrorPopup("Resim yükleme başarısız!");
                                return;
                            }
                        }
                    }
                }
                catch
                {
                    ShowErrorPopup("Fotoğraf yükleme sırasında bir hata oluştu!");
                    return;
                }
            }

            string passwordHash = HashPassword(txtNewPass.Text);
            int newUserId = 0;

            string firstName = txtFirstName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? "" : "+90" + txtPhone.Text.Trim();
            string status = string.IsNullOrWhiteSpace(hdnStatus.Value) ? "Active" : hdnStatus.Value;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmdCheck = new SqlCommand(@"
SELECT COUNT(1)
FROM Users
WHERE Username = @Username
   OR Email = @Email
   OR DocNumber = @DocNumber;", conn))
                    {
                        cmdCheck.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        cmdCheck.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                        cmdCheck.Parameters.Add("@DocNumber", SqlDbType.NVarChar, 11).Value = txtDocNum.Text.Trim();

                        int exists = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (exists > 0)
                        {
                            ShowErrorPopup("Bu kullanıcı adı, e-posta veya TC Kimlik zaten kayıtlı olabilir!");
                            return;
                        }
                    }

                    string query = @"
INSERT INTO Users
(
    ProfilePic,
    Roles,
    FirstName,
    Surname,
    Birthdate,
    Gender,
    DocNumber,
    Username,
    PasswordHash,
    Email,
    Phone,
    Address,
    CityCountry,
    SocialFacebook,
    SocialInstagram,
    SocialLinkedIn,
    SocialWeb,
    CreatedBy,
    CreatedDate,
    Status
)
VALUES
(
    @ProfilePic,
    @Roles,
    @FirstName,
    @Surname,
    @Birthdate,
    @Gender,
    @DocNumber,
    @Username,
    @PasswordHash,
    @Email,
    @Phone,
    @Address,
    @CityCountry,
    @SocialFacebook,
    @SocialInstagram,
    @SocialLinkedIn,
    @SocialWeb,
    @CreatedBy,
    @CreatedDate,
    @Status
);

SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@ProfilePic", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(picPath) ? (object)DBNull.Value : picPath;
                        cmd.Parameters.Add("@Roles", SqlDbType.NVarChar, 50).Value = DefaultRole;
                        cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = firstName;
                        cmd.Parameters.Add("@Surname", SqlDbType.NVarChar, 100).Value = surname;
                        cmd.Parameters.Add("@Birthdate", SqlDbType.Date).Value = birthdate;
                        cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(ddlGender.SelectedValue) ? (object)DBNull.Value : ddlGender.SelectedValue;
                        cmd.Parameters.Add("@DocNumber", SqlDbType.NVarChar, 11).Value = txtDocNum.Text.Trim();
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = passwordHash;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : phone;
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim();
                        cmd.Parameters.Add("@CityCountry", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(txtCityCountry.Text) ? (object)DBNull.Value : txtCityCountry.Text.Trim();
                        cmd.Parameters.Add("@SocialFacebook", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(txtFacebook.Text) ? (object)DBNull.Value : txtFacebook.Text.Trim();
                        cmd.Parameters.Add("@SocialInstagram", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(txtInstagram.Text) ? (object)DBNull.Value : txtInstagram.Text.Trim();
                        cmd.Parameters.Add("@SocialLinkedIn", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(txtLinkedIn.Text) ? (object)DBNull.Value : txtLinkedIn.Text.Trim();
                        cmd.Parameters.Add("@SocialWeb", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(txtWeb.Text) ? (object)DBNull.Value : txtWeb.Text.Trim();
                        cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(hdnCreatedBy.Value) ? "System" : hdnCreatedBy.Value;
                        cmd.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = DateTime.Parse(hdnCreatedDate.Value);
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status;

                        object insertedId = cmd.ExecuteScalar();
                        newUserId = insertedId == null || insertedId == DBNull.Value ? 0 : Convert.ToInt32(insertedId);
                    }
                }

                LogHelper.Log(
                    actionType: "Create",
                    title: "Yeni üye oluşturuldu",
                    description: $"Üye oluşturuldu. Ad Soyad: {firstName} {surname}, Username: {username}, Email: {email}, Telefon: {(string.IsNullOrWhiteSpace(phone) ? "-" : phone)}, Rol: {DefaultRole}, Durum: {status}",
                    entityType: "Member",
                    entityId: newUserId > 0 ? (int?)newUserId : null,
                    isSuccess: true
                );

                ResetForm();
                ApplyCreatePermissions();
                ShowSuccessPopup("Yeni üye başarıyla eklendi.");
            }
            catch (SqlException ex)
            {
                LogHelper.Log(
                    actionType: "Create",
                    title: "Yeni üye oluşturma başarısız",
                    description: $"Üye oluşturma sırasında SQL hatası oluştu. Ad Soyad: {firstName} {surname}, Username: {username}, Email: {email}, HataNo: {ex.Number}, Mesaj: {ex.Message}",
                    entityType: "Member",
                    entityId: null,
                    isSuccess: false
                );

                if (ex.Number == 2627 || ex.Number == 2601)
                    ShowErrorPopup("Bu kullanıcı adı, e-posta veya TC Kimlik zaten kayıtlı olabilir!");
                else
                    ShowErrorPopup("Kayıt sırasında bir veritabanı hatası oluştu!");
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Create",
                    title: "Yeni üye oluşturma başarısız",
                    description: $"Üye oluşturma sırasında beklenmeyen hata oluştu. Ad Soyad: {firstName} {surname}, Username: {username}, Email: {email}, Mesaj: {ex.Message}",
                    entityType: "Member",
                    entityId: null,
                    isSuccess: false
                );

                ShowErrorPopup("Kayıt sırasında beklenmeyen bir hata oluştu!");
            }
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
            string safeMessage = HttpUtility.JavaScriptStringEncode(message);
            string redirectUrl = ResolveUrl("~/member-course-manage.aspx");

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "memberAddSuccess",
                $@"
executeExample('customPosition', '{safeMessage}');
setTimeout(function () {{
    window.location.href = '{redirectUrl}';
}}, 2200);",
                true
            );
        }

        private void ShowErrorPopup(string message)
        {
            string safeMessage = HttpUtility.JavaScriptStringEncode(message);
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "memberAddError",
                $@"Swal.fire({{
    icon: 'error',
    title: 'Hata',
    text: '{safeMessage}',
    confirmButtonText: 'Tamam'
}});",
                true
            );
        }

        private void ResetForm()
        {
            txtFirstName.Text = "";
            txtSurname.Text = "";
            txtBirthdate.Text = "";
            ddlGender.ClearSelection();
            if (ddlGender.Items.Count > 0)
                ddlGender.SelectedIndex = 0;

            txtDocNum.Text = "";
            txtUsername.Text = "";
            txtNewPass.Text = "";
            txtConfirmPass.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtCityCountry.Text = "";
            txtFacebook.Text = "";
            txtInstagram.Text = "";
            txtLinkedIn.Text = "";
            txtWeb.Text = "";

            ddlRoles.Items.Clear();
            ddlRoles.Items.Add(new System.Web.UI.WebControls.ListItem("Müşteri", DefaultRole));
            ddlRoles.SelectedValue = DefaultRole;

            hdnCreatedBy.Value = Session["UserId"] != null ? Session["UserId"].ToString() : "System";
            hdnCreatedDate.Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            hdnStatus.Value = "Active";
        }
    }
}