using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next.admin
{
    public partial class admin_notification_broadcast : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private int CurrentUserId
        {
            get
            {
                object o = Session["UserId"];
                if (o == null) return 0;

                int id;
                return int.TryParse(o.ToString(), out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_notification_broadcast.view");

            if (!IsPostBack)
            {
                LoadRoles();
                ResetForm();
                LoadStats();
                LoadNotifications();
            }

            RegisterAudienceToggleScript();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int notificationId;
            int.TryParse(hfEditNotificationId.Value, out notificationId);

            bool isEdit = notificationId > 0;

            if (isEdit)
            {
                if (!PermissionHelper.Has("action.admin_notification_broadcast.edit"))
                {
                    ShowMessage("Bildirim düzenleme yetkiniz yok.", false);
                    return;
                }
            }
            else
            {
                if (!PermissionHelper.Has("action.admin_notification_broadcast.send"))
                {
                    ShowMessage("Bildirim gönderme yetkiniz yok.", false);
                    return;
                }
            }

            string title = (txtTitle.Text ?? "").Trim();
            string message = (txtMessage.Text ?? "").Trim();
            string notificationType = (txtNotificationType.Text ?? "").Trim();
            string severity = (ddlSeverity.SelectedValue ?? "info").Trim().ToLowerInvariant();
            string audienceType = (ddlAudienceType.SelectedValue ?? "all").Trim().ToLowerInvariant();
            string audienceValue = "";
            string linkUrl = (txtLinkUrl.Text ?? "").Trim();
            bool isActive = chkIsActive.Checked;

            if (string.IsNullOrWhiteSpace(title))
            {
                ShowMessage("Başlık zorunludur.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                ShowMessage("Mesaj zorunludur.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(notificationType))
                notificationType = "manual_announcement";

            if (audienceType == "all")
            {
                audienceValue = "";
            }
            else if (audienceType == "roles")
            {
                var selectedRoles = lstAudienceRoles.Items.Cast<ListItem>()
                    .Where(x => x.Selected)
                    .Select(x => (x.Value ?? "").Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (selectedRoles.Count == 0)
                {
                    ShowMessage("Belirli Roller seçildiğinde en az bir rol seçmelisiniz.", false);
                    return;
                }

                audienceValue = string.Join(",", selectedRoles);
            }
            else if (audienceType == "user")
            {
                audienceValue = (txtAudienceUserId.Text ?? "").Trim();

                int userId;
                if (!int.TryParse(audienceValue, out userId) || userId <= 0)
                {
                    ShowMessage("Tek kullanıcı için geçerli bir UserID girin.", false);
                    return;
                }
            }
            else
            {
                ShowMessage("Geçersiz hedef tipi.", false);
                return;
            }

            DateTime? expireAt = null;
            if (!string.IsNullOrWhiteSpace(txtExpireAt.Text))
            {
                DateTime parsed;
                if (!DateTime.TryParse(txtExpireAt.Text, out parsed))
                {
                    ShowMessage("Bitiş tarihi geçersiz.", false);
                    return;
                }
                expireAt = parsed;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    if (isEdit)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.AdminNotifications
SET
    Title = @Title,
    Message = @Message,
    NotificationType = @NotificationType,
    Severity = @Severity,
    AudienceType = @AudienceType,
    AudienceValue = @AudienceValue,
    IsActive = @IsActive,
    ExpireAt = @ExpireAt,
    LinkUrl = @LinkUrl,
    UpdatedAt = GETDATE(),
    UpdatedByUserID = @UpdatedByUserID
WHERE AdminNotificationID = @AdminNotificationID;", conn))
                        {
                            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
                            cmd.Parameters.Add("@NotificationType", SqlDbType.NVarChar, 50).Value = notificationType;
                            cmd.Parameters.Add("@Severity", SqlDbType.NVarChar, 20).Value = severity;
                            cmd.Parameters.Add("@AudienceType", SqlDbType.NVarChar, 30).Value = audienceType;
                            cmd.Parameters.Add("@AudienceValue", SqlDbType.NVarChar, 200).Value = string.IsNullOrWhiteSpace(audienceValue) ? (object)DBNull.Value : audienceValue;
                            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                            cmd.Parameters.Add("@ExpireAt", SqlDbType.DateTime).Value = expireAt.HasValue ? (object)expireAt.Value : DBNull.Value;
                            cmd.Parameters.Add("@LinkUrl", SqlDbType.NVarChar, 300).Value = string.IsNullOrWhiteSpace(linkUrl) ? (object)DBNull.Value : linkUrl;
                            cmd.Parameters.Add("@UpdatedByUserID", SqlDbType.Int).Value = CurrentUserId > 0 ? (object)CurrentUserId : DBNull.Value;
                            cmd.Parameters.Add("@AdminNotificationID", SqlDbType.Int).Value = notificationId;
                            cmd.ExecuteNonQuery();
                        }

                        ShowMessage("Bildirim güncellendi.", true);
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.AdminNotifications
(
    Title,
    Message,
    NotificationType,
    Severity,
    AudienceType,
    AudienceValue,
    IsActive,
    CreatedByUserID,
    CreatedAt,
    ExpireAt,
    LinkUrl
)
VALUES
(
    @Title,
    @Message,
    @NotificationType,
    @Severity,
    @AudienceType,
    @AudienceValue,
    @IsActive,
    @CreatedByUserID,
    GETDATE(),
    @ExpireAt,
    @LinkUrl
);", conn))
                        {
                            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
                            cmd.Parameters.Add("@NotificationType", SqlDbType.NVarChar, 50).Value = notificationType;
                            cmd.Parameters.Add("@Severity", SqlDbType.NVarChar, 20).Value = severity;
                            cmd.Parameters.Add("@AudienceType", SqlDbType.NVarChar, 30).Value = audienceType;
                            cmd.Parameters.Add("@AudienceValue", SqlDbType.NVarChar, 200).Value = string.IsNullOrWhiteSpace(audienceValue) ? (object)DBNull.Value : audienceValue;
                            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                            cmd.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CurrentUserId > 0 ? (object)CurrentUserId : DBNull.Value;
                            cmd.Parameters.Add("@ExpireAt", SqlDbType.DateTime).Value = expireAt.HasValue ? (object)expireAt.Value : DBNull.Value;
                            cmd.Parameters.Add("@LinkUrl", SqlDbType.NVarChar, 300).Value = string.IsNullOrWhiteSpace(linkUrl) ? (object)DBNull.Value : linkUrl;
                            cmd.ExecuteNonQuery();
                        }

                        ShowMessage("Bildirim oluşturuldu.", true);
                    }

                    conn.Close();
                }

                ResetForm();
                LoadStats();
                LoadNotifications();
            }
            catch (Exception ex)
            {
                ShowMessage("Hata: " + ex.Message, false);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
            pnlMessage.Visible = false;
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStats();
            LoadNotifications();
        }

        protected void gvNotifications_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int notificationId;
            if (e.CommandArgument == null || !int.TryParse(e.CommandArgument.ToString(), out notificationId) || notificationId <= 0)
                return;

            if (e.CommandName == "editNotification")
            {
                if (!PermissionHelper.Has("action.admin_notification_broadcast.edit"))
                {
                    ShowMessage("Bildirim düzenleme yetkiniz yok.", false);
                    return;
                }

                LoadNotificationForEdit(notificationId);
                return;
            }

            if (e.CommandName == "deleteNotification")
            {
                if (!PermissionHelper.Has("action.admin_notification_broadcast.delete"))
                {
                    ShowMessage("Bildirim silme yetkiniz yok.", false);
                    return;
                }

                DeleteNotification(notificationId);
                LoadStats();
                LoadNotifications();
                ShowMessage("Bildirim silindi.", true);
            }
        }

        private void LoadRoles()
        {
            lstAudienceRoles.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                bool hasRolesTable = false;
                using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Roles';", conn))
                {
                    hasRolesTable = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                }

                string query;

                if (hasRolesTable)
                {
                    query = @"
SELECT DISTINCT LTRIM(RTRIM(RoleName)) AS RoleName
FROM dbo.Roles
WHERE ISNULL(RoleName, '') <> ''
  AND LOWER(LTRIM(RTRIM(RoleName))) <> 'superuser'
ORDER BY RoleName;";
                }
                else
                {
                    query = @"
SELECT DISTINCT LTRIM(RTRIM(Roles)) AS RoleName
FROM dbo.Users
WHERE ISNULL(Roles, '') <> ''
  AND LOWER(LTRIM(RTRIM(Roles))) <> 'superuser'
ORDER BY RoleName;";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string roleName = r["RoleName"] == DBNull.Value ? "" : r["RoleName"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(roleName))
                        {
                            lstAudienceRoles.Items.Add(new ListItem(roleName, roleName));
                        }
                    }
                }

                conn.Close();
            }
        }

        private void LoadStats()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM dbo.AdminNotifications
WHERE CreatedAt >= DATEADD(DAY, -30, GETDATE());", conn))
                {
                    object o = cmd.ExecuteScalar();
                    lblLast30DayCount.Text = (o == null || o == DBNull.Value) ? "0" : Convert.ToInt32(o).ToString();
                }

                conn.Close();
            }
        }

        private void LoadNotifications()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT
    AdminNotificationID,
    Title,
    NotificationType,
    AudienceType,
    AudienceValue,
    Severity,
    IsActive,
    CreatedAt
FROM dbo.AdminNotifications
WHERE CreatedAt >= DATEADD(DAY, -30, GETDATE())
ORDER BY CreatedAt DESC, AdminNotificationID DESC;", conn))
                {
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        dt.Load(r);
                    }
                }

                conn.Close();
            }

            if (!dt.Columns.Contains("CreatedAtText"))
                dt.Columns.Add("CreatedAtText", typeof(string));

            if (!dt.Columns.Contains("AudienceDisplay"))
                dt.Columns.Add("AudienceDisplay", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                DateTime createdAt = row["CreatedAt"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["CreatedAt"]);
                row["CreatedAtText"] = createdAt.ToString("dd.MM.yyyy HH:mm", new CultureInfo("tr-TR"));

                string audienceType = row["AudienceType"] == DBNull.Value ? "" : row["AudienceType"].ToString().Trim().ToLowerInvariant();
                string audienceValue = row["AudienceValue"] == DBNull.Value ? "" : row["AudienceValue"].ToString().Trim();

                if (audienceType == "all")
                    row["AudienceDisplay"] = "Herkes";
                else if (audienceType == "roles")
                    row["AudienceDisplay"] = string.IsNullOrWhiteSpace(audienceValue) ? "Belirli Roller" : audienceValue;
                else if (audienceType == "user")
                    row["AudienceDisplay"] = string.IsNullOrWhiteSpace(audienceValue) ? "Tek Kullanıcı" : "UserID: " + audienceValue;
                else
                    row["AudienceDisplay"] = audienceValue;
            }

            gvNotifications.DataSource = dt;
            gvNotifications.DataBind();
        }

        private void LoadNotificationForEdit(int notificationId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    AdminNotificationID,
    Title,
    Message,
    NotificationType,
    Severity,
    AudienceType,
    AudienceValue,
    IsActive,
    ExpireAt,
    LinkUrl
FROM dbo.AdminNotifications
WHERE AdminNotificationID = @AdminNotificationID;", conn))
                {
                    cmd.Parameters.Add("@AdminNotificationID", SqlDbType.Int).Value = notificationId;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            ShowMessage("Bildirim bulunamadı.", false);
                            return;
                        }

                        hfEditNotificationId.Value = notificationId.ToString();
                        litFormTitle.Text = "Bildirim Düzenle";

                        txtTitle.Text = r["Title"] == DBNull.Value ? "" : r["Title"].ToString();
                        txtMessage.Text = r["Message"] == DBNull.Value ? "" : r["Message"].ToString();
                        txtNotificationType.Text = r["NotificationType"] == DBNull.Value ? "" : r["NotificationType"].ToString();

                        string severity = r["Severity"] == DBNull.Value ? "info" : r["Severity"].ToString();
                        if (ddlSeverity.Items.FindByValue(severity) != null)
                            ddlSeverity.SelectedValue = severity;

                        string audienceType = r["AudienceType"] == DBNull.Value ? "all" : r["AudienceType"].ToString().Trim().ToLowerInvariant();
                        if (ddlAudienceType.Items.FindByValue(audienceType) != null)
                            ddlAudienceType.SelectedValue = audienceType;
                        else
                            ddlAudienceType.SelectedValue = "all";

                        foreach (ListItem item in lstAudienceRoles.Items)
                            item.Selected = false;

                        txtAudienceUserId.Text = "";

                        string audienceValue = r["AudienceValue"] == DBNull.Value ? "" : r["AudienceValue"].ToString();

                        if (audienceType == "roles")
                        {
                            string[] roles = audienceValue
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => x.Trim())
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .ToArray();

                            foreach (string role in roles)
                            {
                                ListItem li = lstAudienceRoles.Items.FindByValue(role);
                                if (li != null)
                                    li.Selected = true;
                            }
                        }
                        else if (audienceType == "user")
                        {
                            txtAudienceUserId.Text = audienceValue;
                        }

                        txtLinkUrl.Text = r["LinkUrl"] == DBNull.Value ? "" : r["LinkUrl"].ToString();
                        chkIsActive.Checked = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"]);

                        if (r["ExpireAt"] != DBNull.Value)
                        {
                            DateTime expireAt = Convert.ToDateTime(r["ExpireAt"]);
                            txtExpireAt.Text = expireAt.ToString("yyyy-MM-ddTHH:mm");
                        }
                        else
                        {
                            txtExpireAt.Text = "";
                        }
                    }
                }

                conn.Close();
            }

            RegisterAudienceToggleScript();

            ScriptManager.RegisterStartupScript(this, GetType(), "switchToCreateTab",
                "var triggerEl = document.querySelector('#tab-create-tab'); if(triggerEl){ bootstrap.Tab.getOrCreateInstance(triggerEl).show(); }", true);
        }

        private void DeleteNotification(int notificationId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdReads = new SqlCommand(@"
DELETE FROM dbo.AdminNotificationReads
WHERE AdminNotificationID = @AdminNotificationID;", conn))
                {
                    cmdReads.Parameters.Add("@AdminNotificationID", SqlDbType.Int).Value = notificationId;
                    cmdReads.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand(@"
DELETE FROM dbo.AdminNotifications
WHERE AdminNotificationID = @AdminNotificationID;", conn))
                {
                    cmd.Parameters.Add("@AdminNotificationID", SqlDbType.Int).Value = notificationId;
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }

        private void ResetForm()
        {
            hfEditNotificationId.Value = "0";
            litFormTitle.Text = "Yeni Bildirim";

            txtTitle.Text = "";
            txtMessage.Text = "";
            txtNotificationType.Text = "manual_announcement";
            ddlSeverity.SelectedValue = "info";
            ddlAudienceType.SelectedValue = "all";
            txtAudienceUserId.Text = "";
            txtLinkUrl.Text = "~/admin/admin-system-logs.aspx";
            txtExpireAt.Text = "";
            chkIsActive.Checked = true;

            foreach (ListItem item in lstAudienceRoles.Items)
                item.Selected = false;

            RegisterAudienceToggleScript();
        }

        private void ShowMessage(string text, bool success)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                pnlMessage.Visible = false;
                litMessage.Text = "";
                return;
            }

            pnlMessage.Visible = true;
            pnlMessage.CssClass = success ? "alert alert-success mb-3" : "alert alert-danger mb-3";
            litMessage.Text = Server.HtmlEncode(text);
        }

        private void RegisterAudienceToggleScript()
        {
            string script = @"
setTimeout(function () {
    if (typeof toggleAudienceFields === 'function') {
        toggleAudienceFields();
    }
}, 0);";

            ScriptManager.RegisterStartupScript(this, GetType(), "toggleAudienceFields", script, true);
        }
    }
}