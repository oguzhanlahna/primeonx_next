using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace primeonx_next
{
    public partial class admin_new_user : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_user_add.view");

            if (!IsPostBack)
            {
                hdnCreatedBy.Value = "System Admin";
                hdnCreatedDate.Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                hdnStatus.Value = "Active";
            }
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtDocNum.Text) ||
                string.IsNullOrWhiteSpace(txtBirthdate.Text) ||
                string.IsNullOrWhiteSpace(ddlRoles.SelectedValue) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPass.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                Alert("Lütfen tüm zorunlu alanları doldurun!");
                return;
            }

            if (txtDocNum.Text.Length != 11 || !long.TryParse(txtDocNum.Text, out _))
            {
                Alert("TC Kimlik Numarası 11 haneli olmalıdır!");
                return;
            }

            if (System.Text.RegularExpressions.Regex.IsMatch(txtUsername.Text, "[^a-zA-Z0-9_]"))
            {
                Alert("Kullanıcı adı Türkçe karakter veya boşluk içeremez!");
                return;
            }

            if (txtPhone.Text.Length != 10 || !long.TryParse(txtPhone.Text, out _))
            {
                Alert("Telefon numarası 10 haneli olmalıdır!");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                Alert("Geçerli bir e-posta giriniz!");
                return;
            }

            if (!IsStrongPassword(txtNewPass.Text))
            {
                Alert("Şifre yeterince güçlü değil!");
                return;
            }

            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                Alert("Şifreler uyuşmuyor!");
                return;
            }

            string picPath = "";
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
                                if (json["result"]["variants"] != null && json["result"]["variants"].HasValues)
                                    picPath = json["result"]["variants"][0].ToString();
                                else if (json["result"]["id"] != null)
                                    picPath = $"https://imagedelivery.net/JkYbR4Ytx76V72J4adx4DA/{json["result"]["id"]}/public";
                            }
                            else
                            {
                                Alert("Resim yükleme başarısız!");
                                return;
                            }
                        }
                    }
                }
                catch
                {
                    Alert("Fotoğraf yükleme sırasında bir hata oluştu!");
                    return;
                }
            }

            string passwordHash = HashPassword(txtNewPass.Text);

            if (!DateTime.TryParse(txtBirthdate.Text, out DateTime birthdate))
            {
                Alert("Geçersiz doğum tarihi!");
                return;
            }

            int newUserId = 0;
            string firstName = txtFirstName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string role = ddlRoles.SelectedValue.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string status = hdnStatus.Value.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
INSERT INTO users
(
    ProfilePic,
    roles,
    firstname,
    surname,
    birthdate,
    gender,
    DocNumber,
    username,
    passwordhash,
    email,
    phone,
    address,
    CityCountry,
    SocialFacebook,
    SocialInstagram,
    SocialLinkedIn,
    SocialWeb,
    CreatedBy,
    CreatedDate,
    status
)
VALUES
(
    @ProfilePic,
    @roles,
    @firstname,
    @surname,
    @birthdate,
    @gender,
    @DocNumber,
    @username,
    @passwordhash,
    @email,
    @phone,
    @address,
    @CityCountry,
    @SocialFacebook,
    @SocialInstagram,
    @SocialLinkedIn,
    @SocialWeb,
    @CreatedBy,
    @CreatedDate,
    @status
);

SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@ProfilePic", SqlDbType.NVarChar, 500).Value = (object)picPath ?? DBNull.Value;
                    cmd.Parameters.Add("@roles", SqlDbType.NVarChar, 50).Value = ddlRoles.SelectedValue;
                    cmd.Parameters.Add("@firstname", SqlDbType.NVarChar, 100).Value = txtFirstName.Text.Trim();
                    cmd.Parameters.Add("@surname", SqlDbType.NVarChar, 100).Value = txtSurname.Text.Trim();
                    cmd.Parameters.Add("@birthdate", SqlDbType.Date).Value = birthdate;
                    cmd.Parameters.Add("@gender", SqlDbType.NVarChar, 20).Value = ddlGender.SelectedValue;
                    cmd.Parameters.Add("@DocNumber", SqlDbType.NVarChar, 11).Value = txtDocNum.Text.Trim();
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("@passwordhash", SqlDbType.NVarChar, 200).Value = passwordHash;
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 15).Value = "+90" + txtPhone.Text.Trim();
                    cmd.Parameters.Add("@address", SqlDbType.NVarChar, 300).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("@CityCountry", SqlDbType.NVarChar, 150).Value = txtCityCountry.Text.Trim();
                    cmd.Parameters.Add("@SocialFacebook", SqlDbType.NVarChar, 150).Value = txtFacebook.Text.Trim();
                    cmd.Parameters.Add("@SocialInstagram", SqlDbType.NVarChar, 150).Value = txtInstagram.Text.Trim();
                    cmd.Parameters.Add("@SocialLinkedIn", SqlDbType.NVarChar, 150).Value = txtLinkedIn.Text.Trim();
                    cmd.Parameters.Add("@SocialWeb", SqlDbType.NVarChar, 150).Value = txtWeb.Text.Trim();
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = hdnCreatedBy.Value;
                    cmd.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = DateTime.Parse(hdnCreatedDate.Value);
                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = hdnStatus.Value;

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        newUserId = Convert.ToInt32(result);
                    conn.Close();
                }
            }

            try
            {
                string fullName = (firstName + " " + surname).Trim();
                string description =
                    "Kullanıcı: " + fullName +
                    " | Username: " + username +
                    " | Email: " + email +
                    " | Rol: " + role +
                    " | Durum: " + status;

                LogHelper.Log(
                    actionType: "Create",
                    title: "Yeni kullanıcı oluşturuldu",
                    description: description,
                    entityType: "User",
                    entityId: newUserId > 0 ? (int?)newUserId : null,
                    isSuccess: true
                );
            }
            catch
            {
            }

            Alert("Kullanıcı başarıyla eklendi!");
            ResetForm();
        }

        private bool IsStrongPassword(string password)
        {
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

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('{message}');", true);
        }

        private void ResetForm()
        {
            txtFirstName.Text = "";
            txtSurname.Text = "";
            txtBirthdate.Text = "";
            ddlGender.ClearSelection();
            txtDocNum.Text = "";
            ddlRoles.ClearSelection();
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

            hdnCreatedBy.Value = "System Admin";
            hdnCreatedDate.Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            hdnStatus.Value = "Active";
        }
    }
}