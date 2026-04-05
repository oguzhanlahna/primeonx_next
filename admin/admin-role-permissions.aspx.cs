using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next.admin
{
    public partial class admin_role_permissions : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private class PermissionCategoryModel
        {
            public string CategoryName { get; set; }
            public DataTable Items { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_role_permissions.view");

            if (Session["UserRole"] == null || Session["UserRole"].ToString().Trim().ToLowerInvariant() != "superuser")
            {
                Response.Redirect("~/dashboard/dashboard.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                int roleIdCheck;
                if (int.TryParse(Request.QueryString["roleId"], out roleIdCheck))
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        string sql = "SELECT RoleName FROM Roles WHERE RoleId=@RoleId";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@RoleId", roleIdCheck);
                            object result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value &&
                                result.ToString().Trim().ToLowerInvariant() == "superuser")
                            {
                                Response.Redirect("~/admin/admin-roles.aspx", true);
                                return;
                            }
                        }
                    }
                }

                LoadRoles();

                string qsRoleId = Request.QueryString["roleId"];
                int roleId;
                if (!string.IsNullOrWhiteSpace(qsRoleId) && int.TryParse(qsRoleId, out roleId))
                {
                    ListItem item = ddlRoles.Items.FindByValue(roleId.ToString());
                    if (item != null)
                    {
                        ddlRoles.SelectedValue = roleId.ToString();
                    }
                }

                LoadPermissionsByRole();
            }
        }

        private void LoadRoles()
        {
            ddlRoles.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT RoleId, RoleName
FROM Roles
WHERE LOWER(RoleName) <> 'superuser'
ORDER BY RoleName;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    ddlRoles.Items.Add(new ListItem("Rol Seçiniz", "0"));

                    while (dr.Read())
                    {
                        ddlRoles.Items.Add(new ListItem(
                            dr["RoleName"].ToString(),
                            dr["RoleId"].ToString()
                        ));
                    }
                }
            }
        }

        private void LoadPermissionsByRole()
        {
            int roleId = GetSelectedRoleId();
            litSelectedRole.Text = GetSelectedRoleName();

            if (roleId <= 0)
            {
                pnlPermissions.Visible = false;
                pnlEmpty.Visible = true;
                rptCategories.DataSource = null;
                rptCategories.DataBind();
                return;
            }

            if (IsSuperuserRole(roleId))
            {
                pnlPermissions.Visible = false;
                pnlEmpty.Visible = true;
                rptCategories.DataSource = null;
                rptCategories.DataBind();
                litSelectedRole.Text = "-";
                ShowPopup("İşlem Engellendi", "superuser rolü permission ekranından yönetilemez.", "warning");
                return;
            }

            DataTable dtPermissions = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT
    p.PermissionId,
    p.PermissionKey,
    p.PermissionName,
    p.Category,
    CAST(CASE WHEN rp.RolePermissionId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsAssigned
FROM Permissions p
LEFT JOIN RolePermissions rp
    ON rp.PermissionId = p.PermissionId
   AND rp.RoleId = @RoleId
WHERE p.IsActive = 1
ORDER BY
    CASE
        WHEN p.Category = 'page' THEN 1
        WHEN p.Category = 'action' THEN 2
        WHEN p.Category = 'widget' THEN 3
        ELSE 4
    END,
    p.PermissionKey;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dtPermissions);
                    }
                }
            }

            if (dtPermissions.Rows.Count == 0)
            {
                pnlPermissions.Visible = false;
                pnlEmpty.Visible = true;
                rptCategories.DataSource = null;
                rptCategories.DataBind();
                return;
            }

            List<PermissionCategoryModel> categories = new List<PermissionCategoryModel>();

            var grouped = dtPermissions.AsEnumerable().GroupBy(x => x["Category"].ToString());

            foreach (var group in grouped)
            {
                DataTable dtGroup = dtPermissions.Clone();

                foreach (DataRow row in group)
                {
                    dtGroup.ImportRow(row);
                }

                categories.Add(new PermissionCategoryModel
                {
                    CategoryName = string.IsNullOrWhiteSpace(group.Key) ? "other" : group.Key,
                    Items = dtGroup
                });
            }

            rptCategories.DataSource = categories;
            rptCategories.DataBind();

            pnlPermissions.Visible = true;
            pnlEmpty.Visible = false;
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            PermissionCategoryModel model = e.Item.DataItem as PermissionCategoryModel;
            if (model == null)
                return;

            Repeater rptPermissionItems = e.Item.FindControl("rptPermissionItems") as Repeater;
            if (rptPermissionItems == null)
                return;

            rptPermissionItems.DataSource = model.Items;
            rptPermissionItems.DataBind();

            foreach (RepeaterItem item in rptPermissionItems.Items)
            {
                HiddenField hfPermissionId = item.FindControl("hfPermissionId") as HiddenField;
                CheckBox chkPermission = item.FindControl("chkPermission") as CheckBox;

                if (hfPermissionId == null || chkPermission == null)
                    continue;

                DataRow[] rows = model.Items.Select("PermissionId = " + hfPermissionId.Value);
                if (rows.Length > 0)
                {
                    chkPermission.Checked = Convert.ToBoolean(rows[0]["IsAssigned"]);
                }
            }
        }

        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPermissionsByRole();
        }

        protected void btnLoadPermissions_Click(object sender, EventArgs e)
        {
            LoadPermissionsByRole();
        }

        protected void btnReload_Click(object sender, EventArgs e)
        {
            LoadPermissionsByRole();
            ShowPopup("Yenilendi", "Permission listesi tekrar yüklendi.", "success");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int roleId = GetSelectedRoleId();
            if (roleId <= 0)
            {
                ShowPopup("Hata", "Lütfen bir rol seçin.", "error");
                return;
            }

            if (IsSuperuserRole(roleId))
            {
                ShowPopup("İşlem Engellendi", "superuser rolü panelden yönetilemez.", "warning");
                return;
            }

            List<int> selectedPermissionIds = new List<int>();

            foreach (RepeaterItem categoryItem in rptCategories.Items)
            {
                Repeater rptPermissionItems = categoryItem.FindControl("rptPermissionItems") as Repeater;
                if (rptPermissionItems == null)
                    continue;

                foreach (RepeaterItem permItem in rptPermissionItems.Items)
                {
                    HiddenField hfPermissionId = permItem.FindControl("hfPermissionId") as HiddenField;
                    CheckBox chkPermission = permItem.FindControl("chkPermission") as CheckBox;

                    if (hfPermissionId == null || chkPermission == null)
                        continue;

                    int permissionId;
                    if (chkPermission.Checked && int.TryParse(hfPermissionId.Value, out permissionId))
                    {
                        selectedPermissionIds.Add(permissionId);
                    }
                }
            }

            string roleName = "";
            List<string> selectedPermissionKeys = new List<string>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand roleCmd = new SqlCommand("SELECT RoleName FROM Roles WHERE RoleId = @RoleId", conn))
                {
                    roleCmd.Parameters.AddWithValue("@RoleId", roleId);
                    object roleObj = roleCmd.ExecuteScalar();
                    roleName = roleObj != null && roleObj != DBNull.Value ? roleObj.ToString().Trim() : "";
                }

                if (selectedPermissionIds.Count > 0)
                {
                    string permissionSql = @"
SELECT PermissionKey
FROM Permissions
WHERE PermissionId IN (" + string.Join(",", selectedPermissionIds.Distinct()) + @")
ORDER BY PermissionKey;";

                    using (SqlCommand permissionCmd = new SqlCommand(permissionSql, conn))
                    using (SqlDataReader dr = permissionCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string key = dr["PermissionKey"] != DBNull.Value ? dr["PermissionKey"].ToString().Trim() : "";
                            if (!string.IsNullOrWhiteSpace(key))
                                selectedPermissionKeys.Add(key);
                        }
                    }
                }

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string deleteSql = @"DELETE FROM RolePermissions WHERE RoleId = @RoleId";

                    using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn, tran))
                    {
                        deleteCmd.Parameters.AddWithValue("@RoleId", roleId);
                        deleteCmd.ExecuteNonQuery();
                    }

                    if (selectedPermissionIds.Count > 0)
                    {
                        string insertSql = @"
INSERT INTO RolePermissions (RoleId, PermissionId)
VALUES (@RoleId, @PermissionId);";

                        foreach (int permissionId in selectedPermissionIds.Distinct())
                        {
                            using (SqlCommand insertCmd = new SqlCommand(insertSql, conn, tran))
                            {
                                insertCmd.Parameters.AddWithValue("@RoleId", roleId);
                                insertCmd.Parameters.AddWithValue("@PermissionId", permissionId);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ShowPopup("Hata", "Kayıt sırasında hata oluştu: " + ex.Message, "error");
                    return;
                }
            }

            try
            {
                string permissionSummary = selectedPermissionKeys.Count > 0
                    ? string.Join(", ", selectedPermissionKeys)
                    : "Seçili permission yok";

                if (permissionSummary.Length > 900)
                    permissionSummary = permissionSummary.Substring(0, 900) + "...";

                string description =
                    "Rol: " + (string.IsNullOrWhiteSpace(roleName) ? "-" : roleName) +
                    " | Toplam Permission: " + selectedPermissionIds.Distinct().Count() +
                    " | Seçilenler: " + permissionSummary;

                LogHelper.Log(
                    actionType: "Update",
                    title: "Rol permission kayıtları güncellendi",
                    description: description,
                    entityType: "RolePermission",
                    entityId: roleId,
                    isSuccess: true
                );
            }
            catch
            {
            }

            LoadPermissionsByRole();
            ShowPopup("Başarılı", "Role permission kayıtları başarıyla güncellendi.", "success");
        }

        private int GetSelectedRoleId()
        {
            int roleId;
            if (int.TryParse(ddlRoles.SelectedValue, out roleId))
                return roleId;

            return 0;
        }

        private string GetSelectedRoleName()
        {
            if (ddlRoles.SelectedItem != null && ddlRoles.SelectedValue != "0")
                return ddlRoles.SelectedItem.Text;

            return "-";
        }

        private bool IsSuperuserRole(int roleId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT TOP 1 RoleName FROM Roles WHERE RoleId = @RoleId";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return false;

                    return result.ToString().Trim().Equals("superuser", StringComparison.OrdinalIgnoreCase);
                }
            }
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