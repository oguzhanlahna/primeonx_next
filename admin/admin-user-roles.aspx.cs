using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;

namespace primeonx_next
{
    public partial class admin_user_roles : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_user_roles.view");

            if (!IsPostBack)
            {
                int userId;
                if (!int.TryParse(Request.QueryString["id"], out userId) || userId <= 0)
                {
                    Response.Redirect("~/admin/admin-users.aspx", true);
                    return;
                }

                hfUserId.Value = userId.ToString();

                LoadRoles();
                LoadUser(userId);
            }
        }

        private void LoadRoles()
        {
            ddlRoles.Items.Clear();
            ddlRoles.Items.Add(new System.Web.UI.WebControls.ListItem("Rol Seçiniz", ""));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT RoleId, RoleName
FROM Roles
WHERE IsActive = 1
ORDER BY RoleName;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string roleName = dr["RoleName"] == DBNull.Value ? "" : dr["RoleName"].ToString().Trim();

                        if (!string.IsNullOrWhiteSpace(roleName))
                        {
                            ddlRoles.Items.Add(new System.Web.UI.WebControls.ListItem(roleName, roleName));
                        }
                    }
                }
            }
        }

        private void LoadUser(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT UserID, FirstName, Surname, Email, Phone, Roles
FROM Users
WHERE UserID = @UserID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            Response.Redirect("~/admin/admin-users.aspx", true);
                            return;
                        }

                        string firstName = dr["FirstName"] != DBNull.Value ? dr["FirstName"].ToString().Trim() : "";
                        string surname = dr["Surname"] != DBNull.Value ? dr["Surname"].ToString().Trim() : "";
                        string fullName = (firstName + " " + surname).Trim();
                        string email = dr["Email"] != DBNull.Value ? dr["Email"].ToString().Trim() : "";
                        string phone = dr["Phone"] != DBNull.Value ? dr["Phone"].ToString().Trim() : "";
                        string role = dr["Roles"] != DBNull.Value ? dr["Roles"].ToString().Trim() : "";

                        litFullName.Text = string.IsNullOrWhiteSpace(fullName) ? "-" : Server.HtmlEncode(fullName);
                        litEmail.Text = string.IsNullOrWhiteSpace(email) ? "-" : Server.HtmlEncode(email);
                        litPhone.Text = string.IsNullOrWhiteSpace(phone) ? "-" : Server.HtmlEncode(phone);
                        litCurrentRole.Text = string.IsNullOrWhiteSpace(role) ? "-" : Server.HtmlEncode(role);

                        litInitials.Text = GetInitials(firstName, surname);

                        if (!string.IsNullOrWhiteSpace(role) && ddlRoles.Items.FindByValue(role) != null)
                        {
                            ddlRoles.SelectedValue = role;
                        }
                    }
                }
            }
        }

        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.user.role_change"))
            {
                ShowPopup("Yetkisiz İşlem", "Bu işlem için yetkiniz yok.", "error");
                return;
            }

            int userId;
            if (!int.TryParse(hfUserId.Value, out userId) || userId <= 0)
            {
                ShowPopup("Hata", "Geçersiz kullanıcı bilgisi.", "error");
                return;
            }

            string selectedRole = ddlRoles.SelectedValue.Trim();

            if (string.IsNullOrWhiteSpace(selectedRole))
            {
                ShowPopup("Uyarı", "Lütfen bir rol seçin.", "warning");
                return;
            }

            string currentRole = "";
            string fullName = "";
            string email = "";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCurrent = new SqlCommand(@"
SELECT Roles, FirstName, Surname, Email
FROM Users
WHERE UserID = @UserID", conn))
                {
                    cmdCurrent.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader dr = cmdCurrent.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            currentRole = dr["Roles"] == DBNull.Value ? "" : dr["Roles"].ToString().Trim();

                            string firstName = dr["FirstName"] != DBNull.Value ? dr["FirstName"].ToString().Trim() : "";
                            string surname = dr["Surname"] != DBNull.Value ? dr["Surname"].ToString().Trim() : "";
                            fullName = (firstName + " " + surname).Trim();
                            email = dr["Email"] != DBNull.Value ? dr["Email"].ToString().Trim() : "";
                        }
                    }
                }

                if (string.Equals(currentRole, "superuser", StringComparison.OrdinalIgnoreCase))
                {
                    ShowPopup("İşlem Engellendi", "superuser rolü bu ekrandan değiştirilemez.", "warning");
                    return;
                }

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string sql = @"UPDATE Users SET Roles = @Roles WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Roles", selectedRole);
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }

                    if (string.Equals(selectedRole, "instructor", StringComparison.OrdinalIgnoreCase))
                    {
                        ClearInstructorUserOverrides(userId, conn, tran);
                    }

                    tran.Commit();
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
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
                string description =
                    "Kullanıcı: " + (string.IsNullOrWhiteSpace(fullName) ? ("UserID: " + userId) : fullName) +
                    (!string.IsNullOrWhiteSpace(email) ? " | Email: " + email : "") +
                    " | Eski Rol: " + (string.IsNullOrWhiteSpace(currentRole) ? "-" : currentRole) +
                    " | Yeni Rol: " + selectedRole;

                LogHelper.Log(
                    actionType: "Update",
                    title: "Kullanıcı rolü güncellendi",
                    description: description,
                    entityType: "UserRole",
                    entityId: userId,
                    isSuccess: true
                );
            }
            catch
            {
            }

            LoadUser(userId);
            ShowPopup("Başarılı", "Kullanıcı rolü başarıyla güncellendi.", "success");
        }

        private void ClearInstructorUserOverrides(int userId, SqlConnection conn, SqlTransaction tran)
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

        protected void btnGoPermissions_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("page.admin_role_permissions.view"))
            {
                ShowPopup("Yetkisiz İşlem", "Bu sayfayı açmak için yetkiniz yok.", "error");
                return;
            }

            string selectedRole = ddlRoles.SelectedValue.Trim();

            if (string.IsNullOrWhiteSpace(selectedRole))
            {
                ShowPopup("Uyarı", "Önce bir rol seçin.", "warning");
                return;
            }

            int roleId = GetRoleIdByRoleName(selectedRole);
            if (roleId <= 0)
            {
                ShowPopup("Hata", "Seçilen rol için RoleId bulunamadı.", "error");
                return;
            }

            Response.Redirect("~/admin/admin-role-permissions.aspx?roleId=" + roleId, true);
        }

        private int GetRoleIdByRoleName(string roleName)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT TOP 1 RoleId FROM Roles WHERE RoleName = @RoleName";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleName", roleName);
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                }
            }

            return 0;
        }

        private string GetInitials(string firstName, string surname)
        {
            string result = "";

            if (!string.IsNullOrWhiteSpace(firstName))
                result += firstName.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));

            if (!string.IsNullOrWhiteSpace(surname))
                result += surname.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));

            return string.IsNullOrWhiteSpace(result) ? "U" : result;
        }

        private void ShowPopup(string title, string message, string icon)
        {
            string safeTitle = HttpUtility.JavaScriptStringEncode(title ?? "");
            string safeMessage = HttpUtility.JavaScriptStringEncode(message ?? "");
            string safeIcon = HttpUtility.JavaScriptStringEncode(icon ?? "info");

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                Guid.NewGuid().ToString("N"),
                $@"Swal.fire({{
                        title: '{safeTitle}',
                        text: '{safeMessage}',
                        icon: '{safeIcon}',
                        confirmButtonText: 'Tamam'
                    }});",
                true
            );
        }
    }
}