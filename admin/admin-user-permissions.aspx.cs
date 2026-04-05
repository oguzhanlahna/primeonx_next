using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class admin_user_permissions : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private class PermissionCategoryModel
        {
            public string CategoryName { get; set; }
            public DataTable Items { get; set; }
        }

        private class UserPermissionOverrideItem
        {
            public int PermissionId { get; set; }
            public bool? IsAllowed { get; set; }
        }

        private class UserPermissionLogInfo
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string RoleName { get; set; }
            public Dictionary<int, bool?> ExistingOverrides { get; set; }
            public Dictionary<int, string> PermissionKeyMap { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_user_permissions.view");

            if (!IsPostBack)
            {
                int userId;
                if (!int.TryParse(Request.QueryString["id"], out userId) || userId <= 0)
                {
                    Response.Redirect("~/admin/admin-users.aspx", true);
                    return;
                }

                hfUserId.Value = userId.ToString();

                LoadUser(userId);
                LoadPermissions(userId);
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
                        litRole.Text = string.IsNullOrWhiteSpace(role) ? "-" : Server.HtmlEncode(role);
                        litInitials.Text = GetInitials(firstName, surname);
                    }
                }
            }
        }

        private void LoadPermissions(int userId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT
    p.PermissionId,
    p.PermissionKey,
    p.PermissionName,
    p.Category,
    CAST(CASE WHEN rp.RolePermissionId IS NULL THEN 0 ELSE 1 END AS BIT) AS RoleHasPermission,
    up.IsAllowed AS UserOverride
FROM Permissions p
LEFT JOIN Users u
    ON u.UserID = @UserId
LEFT JOIN Roles r
    ON LOWER(r.RoleName) = LOWER(u.Roles)
   AND r.IsActive = 1
LEFT JOIN RolePermissions rp
    ON rp.RoleId = r.RoleId
   AND rp.PermissionId = p.PermissionId
LEFT JOIN UserPermissions up
    ON up.UserId = @UserId
   AND up.PermissionId = p.PermissionId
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
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                pnlPermissions.Visible = false;
                pnlEmpty.Visible = true;
                rptCategories.DataSource = null;
                rptCategories.DataBind();
                return;
            }

            List<PermissionCategoryModel> categories = new List<PermissionCategoryModel>();

            var grouped = dt.AsEnumerable().GroupBy(x => x["Category"].ToString());

            foreach (var group in grouped)
            {
                DataTable dtGroup = dt.Clone();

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
                RadioButton rbAllow = item.FindControl("rbAllow") as RadioButton;
                RadioButton rbDeny = item.FindControl("rbDeny") as RadioButton;
                RadioButton rbInherit = item.FindControl("rbInherit") as RadioButton;

                if (hfPermissionId == null || rbAllow == null || rbDeny == null || rbInherit == null)
                    continue;

                DataRow[] rows = model.Items.Select("PermissionId = " + hfPermissionId.Value);
                if (rows.Length == 0)
                    continue;

                object overrideValue = rows[0]["UserOverride"];

                if (overrideValue == DBNull.Value)
                {
                    rbInherit.Checked = true;
                }
                else
                {
                    bool isAllowed = Convert.ToBoolean(overrideValue);
                    rbAllow.Checked = isAllowed;
                    rbDeny.Checked = !isAllowed;
                    rbInherit.Checked = false;
                }
            }
        }

        protected void btnReload_Click(object sender, EventArgs e)
        {
            int userId;
            if (int.TryParse(hfUserId.Value, out userId) && userId > 0)
            {
                LoadPermissions(userId);
                ShowPopup("Yenilendi", "Permission listesi tekrar yüklendi.", "success");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("page.admin_user_permissions.view"))
            {
                Response.Redirect("~/dashboard/dashboard.aspx", true);
                return;
            }

            int userId;
            if (!int.TryParse(hfUserId.Value, out userId) || userId <= 0)
            {
                ShowPopup("Hata", "Geçersiz kullanıcı bilgisi.", "error");
                return;
            }

            UserPermissionLogInfo logInfo = GetUserPermissionLogInfo(userId);
            if (logInfo == null)
            {
                ShowPopup("Hata", "Kullanıcı bilgisi bulunamadı.", "error");
                return;
            }

            if (string.Equals(logInfo.RoleName, "superuser", StringComparison.OrdinalIgnoreCase))
            {
                ShowPopup("İşlem Engellendi", "superuser kullanıcısı için özel permission override yapılamaz.", "warning");
                return;
            }

            List<UserPermissionOverrideItem> overrideItems = new List<UserPermissionOverrideItem>();

            foreach (RepeaterItem categoryItem in rptCategories.Items)
            {
                Repeater rptPermissionItems = categoryItem.FindControl("rptPermissionItems") as Repeater;
                if (rptPermissionItems == null)
                    continue;

                foreach (RepeaterItem permItem in rptPermissionItems.Items)
                {
                    HiddenField hfPermissionId = permItem.FindControl("hfPermissionId") as HiddenField;
                    RadioButton rbAllow = permItem.FindControl("rbAllow") as RadioButton;
                    RadioButton rbDeny = permItem.FindControl("rbDeny") as RadioButton;
                    RadioButton rbInherit = permItem.FindControl("rbInherit") as RadioButton;

                    if (hfPermissionId == null || rbAllow == null || rbDeny == null || rbInherit == null)
                        continue;

                    int permissionId;
                    if (!int.TryParse(hfPermissionId.Value, out permissionId))
                        continue;

                    bool? value = null;

                    if (rbAllow.Checked)
                        value = true;
                    else if (rbDeny.Checked)
                        value = false;
                    else if (rbInherit.Checked)
                        value = null;

                    overrideItems.Add(new UserPermissionOverrideItem
                    {
                        PermissionId = permissionId,
                        IsAllowed = value
                    });
                }
            }

            Dictionary<int, bool?> newOverrides = overrideItems
                .ToDictionary(x => x.PermissionId, x => x.IsAllowed);

            string changeSummary = BuildOverrideChangeSummary(
                logInfo.ExistingOverrides,
                newOverrides,
                logInfo.PermissionKeyMap);

            int allowCount = newOverrides.Count(x => x.Value.HasValue && x.Value.Value);
            int denyCount = newOverrides.Count(x => x.Value.HasValue && x.Value.Value == false);
            int inheritCount = newOverrides.Count(x => !x.Value.HasValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        string deleteAllSql = @"DELETE FROM UserPermissions WHERE UserId = @UserId";

                        using (SqlCommand deleteCmd = new SqlCommand(deleteAllSql, conn, tran))
                        {
                            deleteCmd.Parameters.AddWithValue("@UserId", userId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        string insertSql = @"
INSERT INTO UserPermissions (UserId, PermissionId, IsAllowed)
VALUES (@UserId, @PermissionId, @IsAllowed);";

                        foreach (var item in overrideItems.Where(x => x.IsAllowed.HasValue))
                        {
                            using (SqlCommand insertCmd = new SqlCommand(insertSql, conn, tran))
                            {
                                insertCmd.Parameters.AddWithValue("@UserId", userId);
                                insertCmd.Parameters.AddWithValue("@PermissionId", item.PermissionId);
                                insertCmd.Parameters.AddWithValue("@IsAllowed", item.IsAllowed.Value);
                                insertCmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Kullanıcı özel yetkileri güncellendi",
                    description:
                        "Kullanıcı: " + SafeText(logInfo.FullName) +
                        " | Email: " + SafeText(logInfo.Email) +
                        " | Rol: " + SafeText(logInfo.RoleName) +
                        " | Allow: " + allowCount +
                        " | Deny: " + denyCount +
                        " | Inherit: " + inheritCount +
                        " | Değişiklikler: " + changeSummary,
                    entityType: "UserPermission",
                    entityId: userId,
                    isSuccess: true
                );

                LoadPermissions(userId);
                ShowPopup("Başarılı", "Kullanıcı özel yetkileri başarıyla güncellendi.", "success");
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Kullanıcı özel yetkileri güncellenemedi",
                    description:
                        "UserId: " + userId +
                        " | Hata: " + ex.Message,
                    entityType: "UserPermission",
                    entityId: userId,
                    isSuccess: false
                );

                ShowPopup("Hata", "Kayıt sırasında hata oluştu: " + ex.Message, "error");
            }
        }

        protected void btnGoRoles_Click(object sender, EventArgs e)
        {
            int userId;
            if (int.TryParse(hfUserId.Value, out userId) && userId > 0)
            {
                Response.Redirect("~/admin/admin-user-roles.aspx?id=" + userId, true);
            }
        }

        private UserPermissionLogInfo GetUserPermissionLogInfo(int userId)
        {
            UserPermissionLogInfo result = new UserPermissionLogInfo
            {
                FullName = "",
                Email = "",
                RoleName = "",
                ExistingOverrides = new Dictionary<int, bool?>(),
                PermissionKeyMap = new Dictionary<int, string>()
            };

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string userSql = @"
SELECT TOP 1
    ISNULL(FirstName, '') AS FirstName,
    ISNULL(Surname, '') AS Surname,
    ISNULL(Email, '') AS Email,
    ISNULL(Roles, '') AS Roles
FROM Users
WHERE UserID = @UserID;";

                using (SqlCommand cmd = new SqlCommand(userSql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return null;

                        string firstName = dr["FirstName"].ToString().Trim();
                        string surname = dr["Surname"].ToString().Trim();

                        result.FullName = (firstName + " " + surname).Trim();
                        result.Email = dr["Email"].ToString().Trim();
                        result.RoleName = dr["Roles"].ToString().Trim();
                    }
                }

                string permissionSql = @"
SELECT
    p.PermissionId,
    p.PermissionKey,
    up.IsAllowed
FROM Permissions p
LEFT JOIN UserPermissions up
    ON up.PermissionId = p.PermissionId
   AND up.UserId = @UserId
WHERE p.IsActive = 1;";

                using (SqlCommand cmd = new SqlCommand(permissionSql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int permissionId = Convert.ToInt32(dr["PermissionId"]);
                            string permissionKey = dr["PermissionKey"] != DBNull.Value ? dr["PermissionKey"].ToString().Trim() : "";

                            bool? isAllowed = null;
                            if (dr["IsAllowed"] != DBNull.Value)
                                isAllowed = Convert.ToBoolean(dr["IsAllowed"]);

                            result.PermissionKeyMap[permissionId] = permissionKey;
                            result.ExistingOverrides[permissionId] = isAllowed;
                        }
                    }
                }
            }

            return result;
        }

        private string BuildOverrideChangeSummary(
            Dictionary<int, bool?> oldOverrides,
            Dictionary<int, bool?> newOverrides,
            Dictionary<int, string> permissionKeyMap)
        {
            List<string> changes = new List<string>();

            IEnumerable<int> allPermissionIds = oldOverrides.Keys
                .Union(newOverrides.Keys)
                .Distinct()
                .OrderBy(x => x);

            foreach (int permissionId in allPermissionIds)
            {
                bool? oldValue = oldOverrides.ContainsKey(permissionId) ? oldOverrides[permissionId] : null;
                bool? newValue = newOverrides.ContainsKey(permissionId) ? newOverrides[permissionId] : null;

                bool isSame =
                    (oldValue.HasValue == newValue.HasValue) &&
                    (!oldValue.HasValue || oldValue.Value == newValue.Value);

                if (isSame)
                    continue;

                string permissionKey = permissionKeyMap.ContainsKey(permissionId)
                    ? permissionKeyMap[permissionId]
                    : ("PermissionId:" + permissionId);

                changes.Add(permissionKey + " [" + PermissionStateText(oldValue) + " -> " + PermissionStateText(newValue) + "]");
            }

            if (changes.Count == 0)
                return "Değişiklik yok";

            return string.Join(" | ", changes.Take(50));
        }

        private string PermissionStateText(bool? value)
        {
            if (!value.HasValue)
                return "inherit";

            return value.Value ? "allow" : "deny";
        }

        private string SafeText(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "-" : text.Trim();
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