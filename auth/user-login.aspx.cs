using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace primeonx_next
{
    public partial class user_login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                RedirectByRole();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Username and password are required!";
                lblError.Visible = true;
                return;
            }

            if (ValidateUser(username, password, out string role, out string userId))
            {
                FormsAuthentication.SetAuthCookie(username, chkRemember.Checked);

                Session["UserRole"] = role;
                Session["UserId"] = userId;

                try
                {
                    int parsedUserId;
                    int? entityUserId = int.TryParse(userId, out parsedUserId) ? parsedUserId : (int?)null;

                    LogHelper.Log(
                        actionType: "Login",
                        title: "Kullanıcı giriş yaptı",
                        description: "Başarılı giriş yapıldı. Username: " + username,
                        entityType: "User",
                        entityId: entityUserId,
                        isSuccess: true
                    );
                }
                catch
                {
                }

                RedirectByRole(role);
            }
            else
            {
                try
                {
                    LogHelper.Log(
                        actionType: "Login",
                        title: "Başarısız giriş denemesi",
                        description: "Geçersiz kullanıcı adı, şifre veya pasif hesap. Username: " + username,
                        entityType: "Security",
                        entityId: null,
                        isSuccess: false
                    );
                }
                catch
                {
                }

                lblError.Text = "Invalid username, password, or account inactive!";
                lblError.Visible = true;
            }
        }

        private bool ValidateUser(string username, string password, out string role, out string userId)
        {
            role = string.Empty;
            userId = string.Empty;
            string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT UserID, PasswordHash, Roles, Status FROM Users WHERE Username=@Username";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string passwordHash = reader["PasswordHash"].ToString();
                            string status = reader["Status"].ToString().Trim();
                            string roleFromDb = reader["Roles"].ToString().Trim();

                            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                                return false;

                            if (ComputeSha256Hash(password) == passwordHash)
                            {
                                userId = reader["UserID"].ToString();
                                role = roleFromDb;

                                Session["UserName"] = username;

                                if (reader["UserID"] != DBNull.Value)
                                    Session["UserId"] = reader["UserID"].ToString();

                                if (!string.IsNullOrWhiteSpace(roleFromDb))
                                    Session["UserRole"] = roleFromDb;

                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return Convert.ToBase64String(bytes);
            }
        }

        private void RedirectByRole(string role)
        {
            if (string.IsNullOrEmpty(role))
            {
                lblError.Text = "Role information missing!";
                lblError.Visible = true;
                return;
            }

            role = role.Trim();

            if (role.Equals("superuser", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("~/dashboard/dashboard.aspx");

            else if (role.Equals("employee", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("~/dashboard/dashboard.aspx");

            else if (role.Equals("instructor", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("~/dashboard/dashboard.aspx");

            else if (role.Equals("student", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("~/client/client-profile.aspx");

            else if (role.Equals("marketing", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("~/marketing/dashboard.aspx");

            else
            {
                try
                {
                    LogHelper.Log(
                        actionType: "Unauthorized",
                        title: "Tanımsız rol ile giriş yönlendirmesi engellendi",
                        description: "Role: " + role,
                        entityType: "Security",
                        entityId: null,
                        isSuccess: false
                    );
                }
                catch
                {
                }

                lblError.Text = "Unauthorized role!";
                lblError.Visible = true;
            }
        }

        private void RedirectByRole()
        {
            string username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                lblError.Text = "User not logged in!";
                lblError.Visible = true;
                return;
            }

            string role = string.Empty;
            string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT UserID, Roles FROM Users WHERE Username=@Username";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            role = dr["Roles"] != DBNull.Value ? dr["Roles"].ToString().Trim() : "";

                            if (dr["UserID"] != DBNull.Value)
                                Session["UserId"] = dr["UserID"].ToString();

                            Session["UserRole"] = role;
                            Session["UserName"] = username;
                        }
                    }
                }
            }

            RedirectByRole(role);
        }
    }
}