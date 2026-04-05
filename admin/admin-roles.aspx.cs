using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next.admin
{
    public partial class admin_roles : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_roles.view");

            if (Session["UserRole"] == null || Session["UserRole"].ToString().Trim().ToLowerInvariant() != "superuser")
            {
                Response.Redirect("~/dashboard/dashboard.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                ClearForm();
                LoadRoles();
            }
        }

        private void LoadRoles()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT RoleId, RoleName, IsActive
FROM Roles
WHERE (@Search = '' OR RoleName LIKE '%' + @Search + '%')
ORDER BY RoleId DESC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            gvRoles.DataSource = dt;
            gvRoles.DataBind();

            pnlEmpty.Visible = dt.Rows.Count == 0;
            gvRoles.Visible = dt.Rows.Count > 0;
        }

        private void FillRole(int roleId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT RoleId, RoleName, IsActive FROM Roles WHERE RoleId = @RoleId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string roleName = dr["RoleName"] != DBNull.Value ? dr["RoleName"].ToString().Trim() : "";

                            if (roleName.Equals("superuser", StringComparison.OrdinalIgnoreCase))
                            {
                                ShowPopup("İşlem Engellendi", "superuser rolü düzenlenemez.", "warning");
                                ClearForm();
                                return;
                            }

                            hfRoleId.Value = dr["RoleId"].ToString();
                            txtRoleName.Text = roleName;
                            chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]);
                            btnSave.Text = "Rolü Güncelle";
                        }
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string roleName = txtRoleName.Text.Trim();
            int roleId = 0;
            int.TryParse(hfRoleId.Value, out roleId);

            if (string.IsNullOrWhiteSpace(roleName))
            {
                ShowPopup("Hata", "Rol adı boş bırakılamaz.", "error");
                return;
            }

            if (roleName.Equals("superuser", StringComparison.OrdinalIgnoreCase))
            {
                ShowPopup("İşlem Engellendi", "superuser rolü panelden oluşturulamaz veya güncellenemez.", "warning");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string oldRoleName = "";
                bool oldIsActive = false;

                if (roleId > 0)
                {
                    string currentRoleSql = "SELECT RoleName, IsActive FROM Roles WHERE RoleId = @RoleId";

                    using (SqlCommand currentCmd = new SqlCommand(currentRoleSql, conn))
                    {
                        currentCmd.Parameters.AddWithValue("@RoleId", roleId);

                        using (SqlDataReader dr = currentCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                oldRoleName = dr["RoleName"] != DBNull.Value ? dr["RoleName"].ToString().Trim() : "";
                                oldIsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);
                            }
                        }

                        if (oldRoleName.Equals("superuser", StringComparison.OrdinalIgnoreCase))
                        {
                            ShowPopup("İşlem Engellendi", "superuser rolü güncellenemez.", "warning");
                            return;
                        }
                    }
                }

                string checkSql = @"
SELECT COUNT(1)
FROM Roles
WHERE LOWER(RoleName) = LOWER(@RoleName)
  AND RoleId <> @RoleId;";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@RoleName", roleName);
                    checkCmd.Parameters.AddWithValue("@RoleId", roleId);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0)
                    {
                        ShowPopup("Hata", "Aynı isimde başka bir rol zaten var.", "error");
                        return;
                    }
                }

                if (roleId == 0)
                {
                    string insertSql = @"
INSERT INTO Roles (RoleName, IsActive)
VALUES (@RoleName, @IsActive);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int newRoleId = 0;

                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoleName", roleName);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);

                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            newRoleId = Convert.ToInt32(result);
                    }

                    try
                    {
                        LogHelper.Log(
                            actionType: "Create",
                            title: "Yeni rol oluşturuldu",
                            description: "Rol: " + roleName + " | Durum: " + (chkIsActive.Checked ? "Aktif" : "Pasif"),
                            entityType: "Role",
                            entityId: newRoleId > 0 ? (int?)newRoleId : null,
                            isSuccess: true
                        );
                    }
                    catch
                    {
                    }

                    ShowPopup("Başarılı", "Rol başarıyla eklendi.", "success");
                }
                else
                {
                    string updateSql = @"
UPDATE Roles
SET RoleName = @RoleName,
    IsActive = @IsActive
WHERE RoleId = @RoleId;";

                    using (SqlCommand cmd = new SqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoleName", roleName);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);
                        cmd.Parameters.AddWithValue("@RoleId", roleId);
                        cmd.ExecuteNonQuery();
                    }

                    try
                    {
                        string description =
                            "Rol Adı: " + (string.IsNullOrWhiteSpace(oldRoleName) ? "-" : oldRoleName) + " -> " + roleName +
                            " | Durum: " + (oldIsActive ? "Aktif" : "Pasif") + " -> " + (chkIsActive.Checked ? "Aktif" : "Pasif");

                        LogHelper.Log(
                            actionType: "Update",
                            title: "Rol güncellendi",
                            description: description,
                            entityType: "Role",
                            entityId: roleId,
                            isSuccess: true
                        );
                    }
                    catch
                    {
                    }

                    ShowPopup("Başarılı", "Rol başarıyla güncellendi.", "success");
                }
            }

            ClearForm();
            LoadRoles();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRoles();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadRoles();
        }

        protected void gvRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null)
                return;

            int roleId;
            if (!int.TryParse(e.CommandArgument.ToString(), out roleId))
                return;

            if (IsProtectedRole(roleId))
            {
                ShowPopup("İşlem Engellendi", "superuser rolü üzerinde işlem yapılamaz.", "warning");
                return;
            }

            if (e.CommandName == "EditRole")
            {
                FillRole(roleId);
            }
            else if (e.CommandName == "ToggleStatus")
            {
                ToggleRoleStatus(roleId);
                LoadRoles();
            }
        }

        protected void gvRoles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            bool isActive = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsActive"));
            string roleName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RoleName") ?? "").Trim();

            Literal litStatus = e.Row.FindControl("litStatus") as Literal;
            LinkButton btnEdit = e.Row.FindControl("btnEdit") as LinkButton;
            LinkButton btnToggle = e.Row.FindControl("btnToggle") as LinkButton;
            PlaceHolder phPermissionLink = e.Row.FindControl("phPermissionLink") as PlaceHolder;

            if (litStatus != null)
            {
                litStatus.Text = isActive
                    ? "<span class='ar-status status-active'>Aktif</span>"
                    : "<span class='ar-status status-passive'>Pasif</span>";
            }

            if (roleName.Equals("superuser", StringComparison.OrdinalIgnoreCase))
            {
                if (btnEdit != null) btnEdit.Visible = false;
                if (btnToggle != null) btnToggle.Visible = false;
                if (phPermissionLink != null) phPermissionLink.Visible = false;

                e.Row.BackColor = System.Drawing.Color.LightYellow;
            }
        }

        private void ToggleRoleStatus(int roleId)
        {
            if (IsProtectedRole(roleId))
            {
                ShowPopup("İşlem Engellendi", "superuser rolü pasif yapılamaz.", "warning");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string roleName = "";
                bool oldIsActive = false;

                using (SqlCommand getCmd = new SqlCommand("SELECT RoleName, IsActive FROM Roles WHERE RoleId = @RoleId", conn))
                {
                    getCmd.Parameters.AddWithValue("@RoleId", roleId);

                    using (SqlDataReader dr = getCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            roleName = dr["RoleName"] != DBNull.Value ? dr["RoleName"].ToString().Trim() : "";
                            oldIsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);
                        }
                    }
                }

                string sql = @"
UPDATE Roles
SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
WHERE RoleId = @RoleId;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    cmd.ExecuteNonQuery();
                }

                try
                {
                    bool newIsActive = !oldIsActive;

                    LogHelper.Log(
                        actionType: "Update",
                        title: "Rol durumu güncellendi",
                        description:
                            "Rol: " + (string.IsNullOrWhiteSpace(roleName) ? "-" : roleName) +
                            " | Durum: " + (oldIsActive ? "Aktif" : "Pasif") +
                            " -> " + (newIsActive ? "Aktif" : "Pasif"),
                        entityType: "Role",
                        entityId: roleId,
                        isSuccess: true
                    );
                }
                catch
                {
                }
            }

            ShowPopup("Başarılı", "Rol durumu güncellendi.", "success");
        }

        private bool IsProtectedRole(int roleId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT RoleName FROM Roles WHERE RoleId = @RoleId";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return false;

                    string roleName = result.ToString().Trim();
                    return roleName.Equals("superuser", StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private void ClearForm()
        {
            hfRoleId.Value = "0";
            txtRoleName.Text = "";
            chkIsActive.Checked = true;
            btnSave.Text = "Rolü Kaydet";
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