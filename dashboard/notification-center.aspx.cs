// notification-center.aspx.cs (FULL)
// NOTE: This version supports multi-channel in a single row: Channel = "InApp;Email"
// - List shows multiple channel badges
// - Channel filter works with "contains" logic
// - Channel dropdown counts work with token logic
// - Send: single row per user (not separate rows per channel)

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class notification_center : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private const int PAGE_SIZE = 20;

        private int PageIndex
        {
            get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
            set { ViewState["PageIndex"] = value < 0 ? 0 : value; }
        }

        private sealed class TargetUser
        {
            public int UserID { get; set; }
            public int? CourseStudentID { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.notification_center.view");

            if (!IsPostBack)
            {
                PageIndex = 0;

                var today = DateTime.Now.Date;
                txtFrom.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
                txtTo.Text = today.ToString("yyyy-MM-dd");

                LoadTypeDropdown();
                LoadChannelDropdown();
                LoadComposeCourses();

                BindList(PageIndex);
            }
            else
            {
                // Postback sonrası modal kapanmasın
                if (hfComposeOpen != null && hfComposeOpen.Value == "1")
                    RunJs("reopenCompose", "openComposeModal();");

                if (hfViewOpen != null && hfViewOpen.Value == "1")
                    RunJs("reopenView", "openViewModal();");
            }
        }

        // =========================
        // Filters
        // =========================
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            BindList(PageIndex);

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedValue = "all";
            ddlType.SelectedIndex = 0;
            if (ddlChannel != null) ddlChannel.SelectedIndex = 0;

            var today = DateTime.Now.Date;
            txtFrom.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
            txtTo.Text = today.ToString("yyyy-MM-dd");

            PageIndex = 0;
            BindList(PageIndex);


        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindList(PageIndex);

        }

        // =========================
        // Pager
        // =========================
        protected void lnkPrev_Click(object sender, EventArgs e)
        {
            PageIndex = Math.Max(0, PageIndex - 1);
            BindList(PageIndex);
        }

        protected void lnkNext_Click(object sender, EventArgs e)
        {
            PageIndex = PageIndex + 1;
            BindList(PageIndex);
        }

        // =========================
        // Dropdowns
        // =========================
        private void LoadTypeDropdown()
        {
            ddlType.Items.Clear();
            ddlType.Items.Add(new ListItem("Tümü", ""));

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(@"
SELECT TOP 200 NotificationType, COUNT(1) AS Cnt
FROM Notifications
GROUP BY NotificationType
ORDER BY COUNT(1) DESC;", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string t = (r["NotificationType"] == DBNull.Value ? "" : r["NotificationType"].ToString()) ?? "";
                            if (string.IsNullOrWhiteSpace(t)) continue;

                            int cnt = r["Cnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["Cnt"]);
                            ddlType.Items.Add(new ListItem($"{t} ({cnt})", t));
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadChannelDropdown()
        {
            if (ddlChannel == null) return;

            ddlChannel.Items.Clear();
            ddlChannel.Items.Add(new ListItem("Tümü", ""));

            // Kanal kolonu yoksa sabit seçenekler göster
            if (!HasColumnSafe("Notifications", "Channel"))
            {
                ddlChannel.Items.Add(new ListItem("Uygulama içi", "InApp"));
                ddlChannel.Items.Add(new ListItem("Email", "Email"));
                ddlChannel.Items.Add(new ListItem("WhatsApp", "WhatsApp"));
                ddlChannel.Items.Add(new ListItem("Push", "Push"));
                return;
            }

            int inAppCnt = 0, emailCnt = 0, waCnt = 0, pushCnt = 0;

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(@"
;WITH x AS
(
    SELECT LOWER(';' + REPLACE(REPLACE(REPLACE(ISNULL(LTRIM(RTRIM(Channel)),'inapp'), ',', ';'), '|', ';'), ' ', '') + ';') AS C
    FROM Notifications
)
SELECT
    SUM(CASE WHEN C LIKE '%;inapp;%' THEN 1 ELSE 0 END) AS InAppCnt,
    SUM(CASE WHEN C LIKE '%;email;%' THEN 1 ELSE 0 END) AS EmailCnt,
    SUM(CASE WHEN C LIKE '%;whatsapp;%' THEN 1 ELSE 0 END) AS WhatsAppCnt,
    SUM(CASE WHEN C LIKE '%;push;%' THEN 1 ELSE 0 END) AS PushCnt
FROM x;", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            inAppCnt = r["InAppCnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["InAppCnt"]);
                            emailCnt = r["EmailCnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["EmailCnt"]);
                            waCnt = r["WhatsAppCnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["WhatsAppCnt"]);
                            pushCnt = r["PushCnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["PushCnt"]);
                        }
                    }
                }
            }
            catch { }

            ddlChannel.Items.Add(new ListItem($"Uygulama içi ({inAppCnt})", "InApp"));
            ddlChannel.Items.Add(new ListItem($"Email ({emailCnt})", "Email"));
            ddlChannel.Items.Add(new ListItem($"WhatsApp ({waCnt})", "WhatsApp"));
            ddlChannel.Items.Add(new ListItem($"Push ({pushCnt})", "Push"));
        }

        private void LoadComposeCourses()
        {
            ddlCourse.Items.Clear();
            ddlCourse.Items.Add(new ListItem("Kurs Seç (opsiyonel)", "0"));

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(@"
SELECT CourseID, CourseName
FROM Courses
ORDER BY CourseName;", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ddlCourse.Items.Add(new ListItem(
                                r["CourseName"].ToString(),
                                r["CourseID"].ToString()
                            ));
                        }
                    }
                }
            }
            catch { }
        }

        // =========================
        // Helpers: schema
        // =========================
        private bool HasColumn(string table, string col)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", conn))
            {
                cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = table;
                cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = col;
                conn.Open();
                int c = Convert.ToInt32(cmd.ExecuteScalar());
                return c > 0;
            }
        }

        private bool HasColumnSafe(string table, string col)
        {
            try { return HasColumn(table, col); } catch { return false; }
        }

        private DateTime ParseDateOrDefault(string s, DateTime def)
        {
            if (DateTime.TryParse(s, out DateTime d)) return d.Date;
            return def.Date;
        }

        private string SafeJs(string s) => (s ?? "").Replace("\\", "\\\\").Replace("'", "\\'");

        private void RunJs(string key, string script)
        {
            // avoid duplicate-key collision on same postback
            string uniqueKey = key + "_" + Guid.NewGuid().ToString("N");
            var sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
                ScriptManager.RegisterStartupScript(this, GetType(), uniqueKey, script, true);
            else
                ClientScript.RegisterStartupScript(GetType(), uniqueKey, script, true);
        }

        // =========================
        // Main Bind
        // =========================
        private void BindList(int pageIndex)
        {
            string search = (txtSearch.Text ?? "").Trim();
            string type = (ddlType.SelectedValue ?? "").Trim();
            string status = (ddlStatus.SelectedValue ?? "all").Trim();
            string channel = (ddlChannel != null ? (ddlChannel.SelectedValue ?? "").Trim() : "");

            DateTime from = ParseDateOrDefault(txtFrom.Text, DateTime.Now.Date.AddDays(-30));
            DateTime to = ParseDateOrDefault(txtTo.Text, DateTime.Now.Date);
            if (to < from) { var tmp = from; from = to; to = tmp; }

            int startRow = (pageIndex * PAGE_SIZE) + 1;
            int endRow = startRow + PAGE_SIZE - 1;

            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasIsDeleted = HasColumnSafe("Notifications", "IsDeleted");
            bool hasPasif = HasColumnSafe("Notifications", "Pasif");

            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
            bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
            bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
            bool hasPriority = HasColumnSafe("Notifications", "Priority");
            bool hasAudience = HasColumnSafe("Notifications", "Audience");

            string colCreated = hasCreatedAt ? "n.CreatedAt" : (hasCreatedDate ? "n.CreatedDate" : "GETDATE()");
            string colIsRead = hasIsRead ? "ISNULL(n.IsRead,0)" : "0";
            string colIsDeleted = hasIsDeleted ? "ISNULL(n.IsDeleted,0)" : (hasPasif ? "ISNULL(n.Pasif,0)" : "0");

            // Raw + Display Channel
            string colChannelRaw = hasChannel ? "ISNULL(LTRIM(RTRIM(n.Channel)),'')" : "''";
            string colChannel = hasChannel
                ? "CASE WHEN " + colChannelRaw + " = '' THEN 'InApp' ELSE " + colChannelRaw + " END"
                : "'InApp'";

            // Token-normalized channel for filtering/searching tokens
            // Example: "InApp;Email" => ";inapp;email;"
            string colChannelNorm = hasChannel
                ? "LOWER(';' + REPLACE(REPLACE(REPLACE(" + colChannelRaw + ", ',', ';'), '|', ';'), ' ', '') + ';')"
                : "LOWER(';inapp;')";

            string colIsSent = hasIsSent ? "ISNULL(n.IsSent,1)" : "1";
            string colLastSentAt = hasLastSentAt ? "n.LastSentAt" : "NULL";
            string colSendCount = hasSendCount ? "ISNULL(n.SendCount,0)" : "0";
            string colPriority = hasPriority ? "ISNULL(n.Priority,0)" : "0";
            string colAudience = hasAudience ? "ISNULL(n.Audience,'')" : "''";

            DataTable dt = new DataTable();
            int totalCount = 0;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmdCount = new SqlCommand($@"
;WITH base AS
(
    SELECT n.NotificationID
    FROM Notifications n
    LEFT JOIN Users u ON u.UserID = n.UserID
    WHERE CAST({colCreated} AS date) BETWEEN @From AND @To
      AND ({colIsDeleted} = 0)
      AND (@Type='' OR ISNULL(n.NotificationType,'') = @Type)
      AND (@Channel='' OR {colChannelNorm} LIKE '%;' + LOWER(@Channel) + ';%')
      AND (
            @Search = '' OR
            ISNULL(n.Title,'') LIKE '%' + @Search + '%' OR
            ISNULL(n.Message,'') LIKE '%' + @Search + '%' OR
            ISNULL(u.FirstName,'') LIKE '%' + @Search + '%' OR
            ISNULL(u.Surname,'') LIKE '%' + @Search + '%'
          )
      AND (
            @Status='all' OR
            (@Status='unread' AND {colIsRead}=0) OR
            (@Status='read' AND {colIsRead}=1)
          )
)
SELECT COUNT(1) FROM base;", conn))
                {
                    cmdCount.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmdCount.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmdCount.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
                    cmdCount.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = channel;
                    cmdCount.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    cmdCount.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;

                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (var cmd = new SqlCommand($@"
;WITH base AS
(
    SELECT
        n.NotificationID,
        n.UserID,
        n.CourseStudentID,
        ISNULL(n.Title,'') AS Title,
        ISNULL(n.Message,'') AS Message,
        ISNULL(n.NotificationType,'General') AS NotificationType,
        {colCreated} AS CreatedDT,
        {colIsRead} AS IsRead,
        {colIsDeleted} AS IsDeleted,
        {colChannel} AS Channel,
        {colIsSent} AS IsSent,
        {colLastSentAt} AS LastSentAt,
        {colSendCount} AS SendCount,
        {colPriority} AS Priority,
        {colAudience} AS Audience,

        u.FirstName,
        u.Surname,
        u.Phone,
        u.Email,
        u.ProfilePic,

        ROW_NUMBER() OVER (ORDER BY {colCreated} DESC, n.NotificationID DESC) AS rn
    FROM Notifications n
    LEFT JOIN Users u ON u.UserID = n.UserID
    WHERE CAST({colCreated} AS date) BETWEEN @From AND @To
      AND ({colIsDeleted} = 0)
      AND (@Type='' OR ISNULL(n.NotificationType,'') = @Type)
      AND (@Channel='' OR {colChannelNorm} LIKE '%;' + LOWER(@Channel) + ';%')
      AND (
            @Search = '' OR
            ISNULL(n.Title,'') LIKE '%' + @Search + '%' OR
            ISNULL(n.Message,'') LIKE '%' + @Search + '%' OR
            ISNULL(u.FirstName,'') LIKE '%' + @Search + '%' OR
            ISNULL(u.Surname,'') LIKE '%' + @Search + '%'
          )
      AND (
            @Status='all' OR
            (@Status='unread' AND {colIsRead}=0) OR
            (@Status='read' AND {colIsRead}=1)
          )
)
SELECT *
FROM base
WHERE rn BETWEEN @StartRow AND @EndRow
ORDER BY rn;", conn))
                {
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
                    cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = channel;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;

                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            lblTotalCount.Text = totalCount.ToString();
            lblWTotal.Text = totalCount.ToString();

            int unread = 0;
            foreach (DataRow r in dt.Rows)
            {
                object v = r["IsRead"];
                int iv = (v == null || v == DBNull.Value) ? 0 : Convert.ToInt32(v);
                if (iv == 0) unread++;
            }
            lblWUnread.Text = unread.ToString();

            int last7 = 0;
            try
            {
                DateTime last7From = DateTime.Now.Date.AddDays(-7);
                foreach (DataRow r in dt.Rows)
                {
                    DateTime created = r["CreatedDT"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["CreatedDT"]);
                    if (created.Date >= last7From) last7++;
                }
            }
            catch { }
            lblWLast7.Text = last7.ToString();

            lblWFailed.Text = "0";

            if (totalCount <= 0)
            {
                pnlEmpty.Visible = true;
                rptList.DataSource = null;
                rptList.DataBind();
                SetPager(totalCount, pageIndex);
                return;
            }

            if (dt.Rows.Count == 0 && pageIndex > 0)
            {
                PageIndex = Math.Max(0, pageIndex - 1);
                BindList(PageIndex);
                return;
            }

            pnlEmpty.Visible = false;

            EnsureWritableColumn(dt, "UserFullName", typeof(string));
            EnsureWritableColumn(dt, "UserPhoneOrEmail", typeof(string));

            EnsureWritableColumn(dt, "CreatedText", typeof(string));
            EnsureWritableColumn(dt, "CreatedAgoText", typeof(string));
            EnsureWritableColumn(dt, "MessagePreview", typeof(string));

            EnsureWritableColumn(dt, "ReadBadgeHtml", typeof(string));
            EnsureWritableColumn(dt, "ReadBtnText", typeof(string));
            EnsureWritableColumn(dt, "RowCss", typeof(string));

            EnsureWritableColumn(dt, "PriorityBadgeHtml", typeof(string));

            EnsureWritableColumn(dt, "TitleHtml", typeof(string));
            EnsureWritableColumn(dt, "NotificationTypeHtml", typeof(string));

            EnsureWritableColumn(dt, "ChannelBadgeHtml", typeof(string));
            EnsureWritableColumn(dt, "SentBadgeHtml", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string fn = row["FirstName"] == DBNull.Value ? "" : (row["FirstName"].ToString() ?? "");
                string sn = row["Surname"] == DBNull.Value ? "" : (row["Surname"].ToString() ?? "");
                string full = (fn + " " + sn).Trim();
                if (string.IsNullOrWhiteSpace(full)) full = "—";

                string phone = row["Phone"] == DBNull.Value ? "" : (row["Phone"].ToString() ?? "");
                string email = row["Email"] == DBNull.Value ? "" : (row["Email"].ToString() ?? "");
                string hint = !string.IsNullOrWhiteSpace(phone) ? phone : (!string.IsNullOrWhiteSpace(email) ? email : "—");

                row["UserFullName"] = Server.HtmlEncode(full);
                row["UserPhoneOrEmail"] = Server.HtmlEncode(hint);

                DateTime created = row["CreatedDT"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["CreatedDT"]);
                row["CreatedText"] = created.ToString("dd.MM.yyyy HH:mm");
                row["CreatedAgoText"] = BuildAgoText(created);

                string msg = row["Message"] == DBNull.Value ? "" : (row["Message"].ToString() ?? "");
                row["MessagePreview"] = BuildPreview(msg, 140);

                int isRead = row["IsRead"] == DBNull.Value ? 0 : Convert.ToInt32(row["IsRead"]);
                row["ReadBadgeHtml"] = isRead == 1
                    ? "<span class='badge badge-soft-success p-2'>Okundu</span>"
                    : "<span class='badge badge-soft-warning p-2'>Okunmadı</span>";

                row["ReadBtnText"] = isRead == 1 ? "Okunmadı" : "Okundu";
                row["RowCss"] = isRead == 0 ? "table-light" : "";

                string ntype = row["NotificationType"] == DBNull.Value ? "" : (row["NotificationType"].ToString() ?? "");
                row["PriorityBadgeHtml"] = (ntype ?? "").ToLowerInvariant().StartsWith("critical_")
                    ? "<span class='badge bg-danger'>Önemli</span>"
                    : "";

                row["TitleHtml"] = Server.HtmlEncode(row["Title"] == DBNull.Value ? "" : (row["Title"].ToString() ?? ""));
                row["NotificationTypeHtml"] = Server.HtmlEncode(ntype);

                string ch = row["Channel"] == DBNull.Value ? "" : (row["Channel"].ToString() ?? "");
                if (string.IsNullOrWhiteSpace(ch)) ch = "InApp";
                row["ChannelBadgeHtml"] = BuildChannelBadgeHtml(ch);

                int isSent = row["IsSent"] == DBNull.Value ? 1 : Convert.ToInt32(row["IsSent"]);
                row["SentBadgeHtml"] = isSent == 1
                    ? "<span class='badge bg-success'>Gönderildi</span>"
                    : "<span class='badge bg-danger'>Başarısız</span>";
            }

            rptList.DataSource = dt;
            rptList.DataBind();

            SetPager(totalCount, pageIndex);
        }

        // =========================
        // Channel badges: MULTI
        // =========================
        private string BuildChannelBadgeHtml(string channel)
        {
            channel = (channel ?? "").Trim();
            if (string.IsNullOrWhiteSpace(channel))
                channel = "InApp";

            var parts = channel
                .Split(new[] { ';', ',', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Equals("inapp", StringComparison.OrdinalIgnoreCase) ? "InApp" : x)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (parts.Count == 0) parts.Add("InApp");

            string html = "";
            foreach (var ch in parts)
            {
                string key = ch.ToLowerInvariant();

                if (key == "email")
                    html += " <span class='badge bg-primary'><i class='ti ti-mail'></i> Email</span>";
                else if (key == "whatsapp")
                    html += " <span class='badge bg-success'><i class='ti ti-brand-whatsapp'></i> WhatsApp</span>";
                else if (key == "push")
                    html += " <span class='badge bg-info'><i class='ti ti-device-mobile'></i> Push</span>";
                else
                    html += " <span class='badge bg-secondary'><i class='ti ti-bell'></i> InApp</span>";
            }

            return html.Trim();
        }

        private string BuildPreview(string s, int maxLen)
        {
            s = (s ?? "").Trim();
            if (s.Length <= maxLen) return Server.HtmlEncode(s);
            return Server.HtmlEncode(s.Substring(0, maxLen).Trim()) + "...";
        }

        private string BuildAgoText(DateTime dt)
        {
            TimeSpan diff = DateTime.Now - dt;
            if (diff.TotalSeconds < 60) return "Şimdi";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} dk önce";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} saat önce";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} gün önce";
            return "";
        }

        private void EnsureWritableColumn(DataTable dt, string colName, Type type)
        {
            if (dt.Columns.Contains(colName))
            {
                var c = dt.Columns[colName];

                if (!string.IsNullOrWhiteSpace(c.Expression))
                {
                    dt.Columns.Remove(colName);
                    dt.Columns.Add(colName, type);
                    return;
                }

                if (c.ReadOnly) c.ReadOnly = false;

                if (c.DataType != type)
                {
                    dt.Columns.Remove(colName);
                    dt.Columns.Add(colName, type);
                    return;
                }
            }
            else
            {
                dt.Columns.Add(colName, type);
            }
        }

        private void SetPager(int totalCount, int pageIndex)
        {
            int totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            if (totalPages <= 0) totalPages = 1;

            lblPageInfo.Text = $"{pageIndex + 1} / {totalPages}";

            lnkPrev.Enabled = pageIndex > 0;
            lnkNext.Enabled = pageIndex < (totalPages - 1);
        }

        // =========================
        // Repeater actions
        // =========================
        protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var drv = e.Item.DataItem as DataRowView;
            if (drv == null) return;

            int isRead = drv["IsRead"] == DBNull.Value ? 0 : Convert.ToInt32(drv["IsRead"]);

            var btnDelete = e.Item.FindControl("btnDelete") as LinkButton;
            if (btnDelete != null)
                btnDelete.OnClientClick = "return confirm('Silinsin mi?');";

            var btnReadToggle = e.Item.FindControl("btnReadToggle") as LinkButton;
            if (btnReadToggle != null)
            {
                btnReadToggle.CssClass = isRead == 1
                    ? "btn btn-sm btn-outline-warning"
                    : "btn btn-sm btn-outline-success";
            }
        }

        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = 0;
            int.TryParse((e.CommandArgument ?? "").ToString(), out id);
            if (id <= 0) return;

            try
            {
                if (e.CommandName == "view")
                {
                    LoadViewModal(id);


                    hfViewOpen.Value = "1";
                    RunJs("openView", "openViewModal();");
                    return;
                }

                if (e.CommandName == "toggleRead")
                {
                    ToggleRead(id);

                    LogHelper.Log(
                        actionType: "Update",
                        title: "Bildirim okundu durumu değiştirildi",
                        description: $"NotificationID: {id}",
                        entityType: "Notification",
                        entityId: id,
                        isSuccess: true
                    );

                    BindList(PageIndex);
                    return;
                }

                if (e.CommandName == "delete")
                {
                    SoftDelete(id);

                    LogHelper.Log(
                        actionType: "Delete",
                        title: "Bildirim silindi/pasife alındı",
                        description: $"NotificationID: {id}",
                        entityType: "Notification",
                        entityId: id,
                        isSuccess: true
                    );

                    BindList(PageIndex);
                    return;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Notification center işlem hatası",
                    description: $"NotificationID: {id}, Command: {e.CommandName}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: id > 0 ? (int?)id : null,
                    isSuccess: false
                );

                RunJs("err", $"alert('Hata: {SafeJs(ex.Message)}');");
            }
        }

        private void LoadViewModal(int id)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
                bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
                bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
                bool hasChannel = HasColumnSafe("Notifications", "Channel");
                bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
                bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
                bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
                bool hasPriority = HasColumnSafe("Notifications", "Priority");
                bool hasAudience = HasColumnSafe("Notifications", "Audience");

                string colCreated = hasCreatedAt ? "n.CreatedAt" : (hasCreatedDate ? "n.CreatedDate" : "GETDATE()");
                string colIsRead = hasIsRead ? "ISNULL(n.IsRead,0)" : "0";

                string colChannelRaw = hasChannel ? "ISNULL(LTRIM(RTRIM(n.Channel)),'')" : "''";
                string colChannel = hasChannel
                    ? "CASE WHEN " + colChannelRaw + " = '' THEN 'InApp' ELSE " + colChannelRaw + " END"
                    : "'InApp'";

                string colIsSent = hasIsSent ? "ISNULL(n.IsSent,1)" : "1";
                string colLastSentAt = hasLastSentAt ? "n.LastSentAt" : "NULL";
                string colSendCount = hasSendCount ? "ISNULL(n.SendCount,0)" : "0";
                string colPriority = hasPriority ? "ISNULL(n.Priority,0)" : "0";
                string colAudience = hasAudience ? "ISNULL(n.Audience,'')" : "''";

                using (var cmd = new SqlCommand($@"
SELECT TOP 1
    n.NotificationID,
    n.Title,
    n.Message,
    ISNULL(n.NotificationType,'General') AS NotificationType,
    {colCreated} AS CreatedDT,
    {colIsRead} AS IsRead,
    {colChannel} AS Channel,
    {colIsSent} AS IsSent,
    {colLastSentAt} AS LastSentAt,
    {colSendCount} AS SendCount,
    {colPriority} AS Priority,
    {colAudience} AS Audience,
    u.FirstName,
    u.Surname,
    u.Email,
    u.Phone
FROM Notifications n
LEFT JOIN Users u ON u.UserID = n.UserID
WHERE n.NotificationID=@ID;", conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return;

                        string title = (r["Title"] == DBNull.Value ? "" : (r["Title"].ToString() ?? ""));
                        string msg = (r["Message"] == DBNull.Value ? "" : (r["Message"].ToString() ?? ""));
                        string type = (r["NotificationType"] == DBNull.Value ? "General" : (r["NotificationType"].ToString() ?? "General"));

                        DateTime created = r["CreatedDT"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["CreatedDT"]);
                        int isRead = r["IsRead"] == DBNull.Value ? 0 : Convert.ToInt32(r["IsRead"]);

                        string fn = r["FirstName"] == DBNull.Value ? "" : (r["FirstName"].ToString() ?? "");
                        string sn = r["Surname"] == DBNull.Value ? "" : (r["Surname"].ToString() ?? "");
                        string full = (fn + " " + sn).Trim();
                        if (string.IsNullOrWhiteSpace(full)) full = "—";

                        string phone = r["Phone"] == DBNull.Value ? "" : (r["Phone"].ToString() ?? "");
                        string email = r["Email"] == DBNull.Value ? "" : (r["Email"].ToString() ?? "");
                        string hint = !string.IsNullOrWhiteSpace(phone) ? phone : (!string.IsNullOrWhiteSpace(email) ? email : "—");

                        string channel = r["Channel"] == DBNull.Value ? "InApp" : (r["Channel"].ToString() ?? "InApp");
                        int sent = r["IsSent"] == DBNull.Value ? 1 : Convert.ToInt32(r["IsSent"]);
                        object sentAtObj = r["LastSentAt"];
                        string sentAtText = (sentAtObj == null || sentAtObj == DBNull.Value) ? "-" : Convert.ToDateTime(sentAtObj).ToString("dd.MM.yyyy HH:mm");
                        int sendCount = r["SendCount"] == DBNull.Value ? 0 : Convert.ToInt32(r["SendCount"]);
                        int priority = r["Priority"] == DBNull.Value ? 0 : Convert.ToInt32(r["Priority"]);
                        string audience = r["Audience"] == DBNull.Value ? "" : (r["Audience"].ToString() ?? "");

                        lblViewTitle.Text = Server.HtmlEncode(title);
                        lblViewMessage.Text = Server.HtmlEncode(msg);
                        lblViewMeta.Text = $"{Server.HtmlEncode(type)} • {created:dd.MM.yyyy HH:mm} • {Server.HtmlEncode(full)} • {Server.HtmlEncode(hint)}";

                        lblViewStatus.Text = isRead == 1
                            ? "<span class='badge badge-soft-success p-2'>Okundu</span>"
                            : "<span class='badge badge-soft-warning p-2'>Okunmadı</span>";

                        lblViewChannel.Text = BuildChannelBadgeHtml(channel);
                        lblViewSent.Text = sent == 1
                            ? "<span class='badge bg-success ms-1'>Gönderildi</span>"
                            : "<span class='badge bg-danger ms-1'>Başarısız</span>";

                        lblViewSentAt.Text = sentAtText;
                        lblViewSendCount.Text = sendCount.ToString();
                        lblViewAudience.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(audience) ? "-" : audience);
                        lblViewPriority.Text = priority > 0
                            ? "<span class='badge bg-danger'>Önemli</span>"
                            : "<span class='badge bg-secondary'>Normal</span>";
                    }
                }

                conn.Close();
            }
        }

        private void ToggleRead(int id)
        {
            if (!HasColumnSafe("Notifications", "IsRead"))
                return;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                int cur = 0;
                using (var cmdGet = new SqlCommand("SELECT ISNULL(IsRead,0) FROM Notifications WHERE NotificationID=@ID;", conn))
                {
                    cmdGet.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    object o = cmdGet.ExecuteScalar();
                    cur = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                int next = cur == 1 ? 0 : 1;

                using (var cmd = new SqlCommand("UPDATE Notifications SET IsRead=@R WHERE NotificationID=@ID;", conn))
                {
                    cmd.Parameters.Add("@R", SqlDbType.Bit).Value = next;
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }

                if (HasColumnSafe("Notifications", "ReadAt"))
                {
                    using (var cmd = new SqlCommand("UPDATE Notifications SET ReadAt = CASE WHEN @R=1 THEN GETDATE() ELSE NULL END WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@R", SqlDbType.Bit).Value = next;
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (HasColumnSafe("Notifications", "ReadDate"))
                {
                    using (var cmd = new SqlCommand("UPDATE Notifications SET ReadDate = CASE WHEN @R=1 THEN GETDATE() ELSE NULL END WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@R", SqlDbType.Bit).Value = next;
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
        }

        private void SoftDelete(int id)
        {
            bool hasIsDeleted = HasColumnSafe("Notifications", "IsDeleted");
            bool hasPasif = HasColumnSafe("Notifications", "Pasif");

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (hasIsDeleted)
                {
                    using (var cmd = new SqlCommand("UPDATE Notifications SET IsDeleted=1 WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (hasPasif)
                {
                    using (var cmd = new SqlCommand("UPDATE Notifications SET Pasif=1 WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (var cmd = new SqlCommand("DELETE FROM Notifications WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
        }

        // =========================
        // Bulk actions
        // =========================
        protected void btnBulkRead_Click(object sender, EventArgs e)
        {
            int affected = BulkSetRead(true);

            LogHelper.Log(
                actionType: "Update",
                title: "Toplu bildirim okundu işaretleme",
                description: $"Etkilenen kayıt: {affected}",
                entityType: "Notification",
                entityId: null,
                isSuccess: true
            );

            BindList(PageIndex);
        }

        protected void btnBulkUnread_Click(object sender, EventArgs e)
        {
            int affected = BulkSetRead(false);

            LogHelper.Log(
                actionType: "Update",
                title: "Toplu bildirim okunmadı işaretleme",
                description: $"Etkilenen kayıt: {affected}",
                entityType: "Notification",
                entityId: null,
                isSuccess: true
            );

            BindList(PageIndex);
        }

        protected void btnBulkDelete_Click(object sender, EventArgs e)
        {
            var ids = ParseIds(hfSelectedIds.Value);
            if (ids.Count == 0) return;

            foreach (var id in ids)
                SoftDelete(id);

            LogHelper.Log(
                actionType: "Delete",
                title: "Toplu bildirim silme/pasife alma",
                description: $"Etkilenen kayıt: {ids.Count}, IDs: {string.Join(",", ids)}",
                entityType: "Notification",
                entityId: null,
                isSuccess: true
            );

            BindList(PageIndex);
        }

        private int BulkSetRead(bool read)
        {
            if (!HasColumnSafe("Notifications", "IsRead")) return 0;

            var ids = ParseIds(hfSelectedIds.Value);
            if (ids.Count == 0) return 0;

            int affected = 0;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                foreach (var id in ids)
                {
                    using (var cmd = new SqlCommand("UPDATE Notifications SET IsRead=@R WHERE NotificationID=@ID;", conn))
                    {
                        cmd.Parameters.Add("@R", SqlDbType.Bit).Value = read;
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        affected += cmd.ExecuteNonQuery();
                    }

                    if (HasColumnSafe("Notifications", "ReadAt"))
                    {
                        using (var cmd = new SqlCommand("UPDATE Notifications SET ReadAt = CASE WHEN @R=1 THEN GETDATE() ELSE NULL END WHERE NotificationID=@ID;", conn))
                        {
                            cmd.Parameters.Add("@R", SqlDbType.Bit).Value = read;
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (HasColumnSafe("Notifications", "ReadDate"))
                    {
                        using (var cmd = new SqlCommand("UPDATE Notifications SET ReadDate = CASE WHEN @R=1 THEN GETDATE() ELSE NULL END WHERE NotificationID=@ID;", conn))
                        {
                            cmd.Parameters.Add("@R", SqlDbType.Bit).Value = read;
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                conn.Close();
            }

            return ids.Count;
        }

        private List<int> ParseIds(string csv)
        {
            var list = new List<int>();
            if (string.IsNullOrWhiteSpace(csv)) return list;

            var parts = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                if (int.TryParse(p.Trim(), out int id) && id > 0)
                    list.Add(id);
            }
            return list.Distinct().ToList();
        }

        // =========================
        // Purge old
        // =========================
        protected void btnPurgeOld_Click(object sender, EventArgs e)
        {
            try
            {
                int affected = PurgeOlderThanMonths(2);

                LogHelper.Log(
                    actionType: "Delete",
                    title: "Eski bildirim temizliği yapıldı",
                    description: $"2 aydan eski bildirimler temizlendi/pasife alındı. Etkilenen kayıt: {affected}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: true
                );

                LoadTypeDropdown();
                LoadChannelDropdown();
                PageIndex = 0;
                BindList(PageIndex);
                RunJs("purged", $"alert('Temizlik tamamlandı. Etkilenen kayıt: {affected}.');");
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Delete",
                    title: "Eski bildirim temizliği başarısız",
                    description: $"Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                RunJs("purgeerr", $"alert('Hata: {SafeJs(ex.Message)}');");
            }
        }

        private int PurgeOlderThanMonths(int months)
        {
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasIsDeleted = HasColumnSafe("Notifications", "IsDeleted");
            bool hasPasif = HasColumnSafe("Notifications", "Pasif");

            string colCreated = hasCreatedAt ? "CreatedAt" : (hasCreatedDate ? "CreatedDate" : null);
            if (string.IsNullOrWhiteSpace(colCreated))
                throw new Exception("Notifications.CreatedAt/CreatedDate bulunamadı. Temizlik için tarih kolonu gerekiyor.");

            string sql;
            if (hasIsDeleted)
                sql = $"UPDATE Notifications SET IsDeleted=1 WHERE ISNULL(IsDeleted,0)=0 AND {colCreated} < DATEADD(month, -@M, GETDATE());";
            else if (hasPasif)
                sql = $"UPDATE Notifications SET Pasif=1 WHERE ISNULL(Pasif,0)=0 AND {colCreated} < DATEADD(month, -@M, GETDATE());";
            else
                sql = $"DELETE FROM Notifications WHERE {colCreated} < DATEADD(month, -@M, GETDATE());";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@M", SqlDbType.Int).Value = months;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // =========================
        // Compose / Audience
        // =========================
        protected void btnPreviewAudience_Click(object sender, EventArgs e)
        {
            try
            {
                string target = (ddlTarget.SelectedValue ?? "all_students").Trim();
                int courseId = 0;
                int.TryParse(ddlCourse.SelectedValue, out courseId);

                int singleUserId = 0;
                int.TryParse((txtSingleUserId.Text ?? "").Trim(), out singleUserId);

                var users = ResolveTargetUsers(target, courseId, singleUserId);
                lblAudienceCount.Text = users.Count.ToString();

            }
            catch
            {
                lblAudienceCount.Text = "-";
            }

            hfComposeOpen.Value = "1";
            RunJs("reopenComposePreview", "openComposeModal();");
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string target = (ddlTarget.SelectedValue ?? "all_students").Trim();
            int courseId = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseId);

            int singleUserId = 0;
            int.TryParse((txtSingleUserId.Text ?? "").Trim(), out singleUserId);

            string type = (txtType.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(type)) type = "General";

            string title = (txtTitle.Text ?? "").Trim();
            string msg = (txtMessage.Text ?? "").Trim();
            string priorityText = (ddlPriority.SelectedValue ?? "normal").Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(msg))
            {
                hfComposeOpen.Value = "1";
                RunJs("need", "alert('Başlık ve mesaj zorunlu.'); openComposeModal();");
                return;
            }

            int priority = priorityText == "high" ? 1 : 0;
            if (priorityText == "high" && !type.ToLowerInvariant().StartsWith("critical_"))
                type = "Critical_" + type;

            bool wantInApp = (chkSendInApp != null && chkSendInApp.Checked);
            bool wantEmail = (chkSendEmail != null && chkSendEmail.Checked);

            if (!wantInApp && !wantEmail)
            {
                hfComposeOpen.Value = "1";
                RunJs("nochannel", "alert('En az 1 kanal seçmelisin (Uygulama içi veya Email).'); openComposeModal();");
                return;
            }

            try
            {
                var targets = ResolveTargetUsers(target, courseId, singleUserId);
                if (targets.Count == 0)
                {
                    hfComposeOpen.Value = "1";
                    RunJs("nouser", "alert('Hedef kullanıcı bulunamadı. (CourseStudents/Users eşleşmesi ve Status alanını kontrol et)'); openComposeModal();");
                    return;
                }

                lblAudienceCount.Text = targets.Count.ToString();
                string audienceText = BuildAudienceText(target, courseId, singleUserId);

                int sentMail = 0;
                int failedMail = 0;

                // ✅ Single DB row per user, multi-channel stored as "InApp;Email"
                foreach (var t in targets)
                {
                    var channels = new List<string>();
                    if (wantInApp) channels.Add("InApp");

                    bool isSentAll = true;
                    string finalMsg = msg;

                    if (wantEmail)
                    {
                        string err;
                        bool ok = SendEmailToUser(t.UserID, title, msg, type, out err);
                        if (ok) sentMail++;
                        else { failedMail++; isSentAll = false; }

                        if (!ok)
                            finalMsg = msg + "\n\n[EMAIL HATA] " + (err ?? "Bilinmeyen hata");

                        channels.Add("Email");
                    }

                    string channelText = string.Join(";", channels);

                    InsertNotifications(
                        new List<TargetUser> { t },
                        title,
                        finalMsg,
                        type,
                        channel: channelText,
                        isSent: isSentAll,
                        priority: priority,
                        audience: audienceText,
                        setIsReadFalse: wantInApp
                    );
                }

                LogHelper.Log(
                    actionType: "Create",
                    title: "Toplu/tekil bildirim gönderildi",
                    description: $"Target: {target}, CourseID: {courseId}, SingleUserID: {singleUserId}, AudienceCount: {targets.Count}, Type: {type}, Title: {title}, InApp: {wantInApp}, Email: {wantEmail}, MailSuccess: {sentMail}, MailFail: {failedMail}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: true
                );

                // formu temizle
                txtTitle.Text = "";
                txtMessage.Text = "";
                txtType.Text = "";
                txtSingleUserId.Text = "";
                ddlCourse.SelectedIndex = 0;
                ddlTarget.SelectedValue = "all_students";
                ddlPriority.SelectedValue = "normal";
                if (chkSendEmail != null) chkSendEmail.Checked = false;
                if (chkSendInApp != null) chkSendInApp.Checked = true;
                lblAudienceCount.Text = "-";

                LoadTypeDropdown();
                LoadChannelDropdown();
                PageIndex = 0;
                BindList(PageIndex);

                hfComposeOpen.Value = "0";

                string mailInfo = wantEmail ? $" Email: başarılı={sentMail}, başarısız={failedMail}." : "";
                RunJs("sent", $"alert('Gönderim kaydedildi. Hedef: {targets.Count}. InApp={(wantInApp ? "evet" : "hayır")}.{mailInfo}');");
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Create",
                    title: "Bildirim gönderimi başarısız",
                    description: $"Target: {target}, CourseID: {courseId}, SingleUserID: {singleUserId}, Type: {type}, Title: {title}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                hfComposeOpen.Value = "1";
                RunJs("senderr", $"alert('Hata: {SafeJs(ex.Message)}'); openComposeModal();");
            }
        }

        private string BuildAudienceText(string target, int courseId, int singleUserId)
        {
            if (target == "single_user") return "single_user:" + singleUserId;
            if (target == "by_course") return "course:" + courseId;
            return "all_students";
        }

        private List<TargetUser> ResolveTargetUsers(string target, int courseId, int singleUserId)
        {
            var list = new List<TargetUser>();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (target == "single_user")
                {
                    if (singleUserId > 0)
                        list.Add(new TargetUser { UserID = singleUserId, CourseStudentID = null });

                    return list;
                }

                bool hasCourseStatus = HasColumnSafe("CourseStudents", "CourseStatus");
                bool hasCsPasif = HasColumnSafe("CourseStudents", "Pasif");
                string csActiveWhere = hasCourseStatus
                    ? "cs.CourseStatus IN (N'Aktif', N'Askıda', N'Active', N'OnHold')"
                    : (hasCsPasif ? "ISNULL(cs.Pasif,0)=0" : "1=1");

                string usersActiveWhere = "(LOWER(ISNULL(u.Status,'')) IN ('active','aktif') OR ISNULL(u.Status,'') IN ('1','True','true'))";

                if (target == "by_course")
                {
                    if (courseId <= 0) return list;

                    using (var cmd = new SqlCommand($@"
SELECT DISTINCT cs.CourseStudentID, cs.UserID
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
WHERE cs.CourseID = @CID
  AND {csActiveWhere}
  AND {usersActiveWhere};", conn))
                    {
                        cmd.Parameters.Add("@CID", SqlDbType.Int).Value = courseId;

                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int csid = r[0] == DBNull.Value ? 0 : Convert.ToInt32(r[0]);
                                int uid = r[1] == DBNull.Value ? 0 : Convert.ToInt32(r[1]);
                                if (uid > 0)
                                    list.Add(new TargetUser { UserID = uid, CourseStudentID = csid > 0 ? (int?)csid : null });
                            }
                        }
                    }

                    return list.GroupBy(x => x.UserID).Select(g => g.First()).ToList();
                }

                using (var cmd = new SqlCommand($@"
SELECT DISTINCT cs.UserID
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
WHERE {csActiveWhere}
  AND {usersActiveWhere};", conn))
                {
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int uid = r[0] == DBNull.Value ? 0 : Convert.ToInt32(r[0]);
                            if (uid > 0)
                                list.Add(new TargetUser { UserID = uid, CourseStudentID = null });
                        }
                    }
                }

                if (list.Count == 0)
                {
                    using (var cmd = new SqlCommand($@"
SELECT DISTINCT u.UserID
FROM Users u
WHERE {usersActiveWhere};", conn))
                    {
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int uid = r[0] == DBNull.Value ? 0 : Convert.ToInt32(r[0]);
                                if (uid > 0)
                                    list.Add(new TargetUser { UserID = uid, CourseStudentID = null });
                            }
                        }
                    }
                }
            }

            return list.GroupBy(x => x.UserID).Select(g => g.First()).ToList();
        }

        private void InsertNotifications(
            List<TargetUser> targets,
            string title,
            string msg,
            string type,
            string channel,
            bool isSent,
            int priority,
            string audience,
            bool setIsReadFalse
        )
        {
            if (targets == null || targets.Count == 0) return;

            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
            bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
            bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
            bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
            bool hasPriority = HasColumnSafe("Notifications", "Priority");
            bool hasAudience = HasColumnSafe("Notifications", "Audience");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasCourseStudentId = HasColumnSafe("Notifications", "CourseStudentID");

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                var cols = new List<string> { "UserID", "Title", "Message", "NotificationType" };
                var vals = new List<string> { "@UserID", "@Title", "@Message", "@Type" };

                if (hasCourseStudentId) { cols.Add("CourseStudentID"); vals.Add("@CourseStudentID"); }
                if (hasIsRead && setIsReadFalse) { cols.Add("IsRead"); vals.Add("0"); }
                if (hasIsSent) { cols.Add("IsSent"); vals.Add("@IsSent"); }
                if (hasLastSentAt) { cols.Add("LastSentAt"); vals.Add("GETDATE()"); }
                if (hasSendCount) { cols.Add("SendCount"); vals.Add("ISNULL(@SendCount,1)"); }
                if (hasPriority) { cols.Add("Priority"); vals.Add("@Priority"); }
                if (hasAudience) { cols.Add("Audience"); vals.Add("@Audience"); }
                if (hasChannel) { cols.Add("Channel"); vals.Add("@Channel"); }

                if (hasCreatedAt) { cols.Add("CreatedAt"); vals.Add("GETDATE()"); }
                else if (hasCreatedDate) { cols.Add("CreatedDate"); vals.Add("GETDATE()"); }

                string sql = $"INSERT INTO Notifications ({string.Join(",", cols)}) VALUES ({string.Join(",", vals)});";

                foreach (var t in targets)
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = t.UserID;
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;

                        if (hasCourseStudentId)
                            cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = (object)t.CourseStudentID ?? DBNull.Value;

                        if (hasIsSent)
                            cmd.Parameters.Add("@IsSent", SqlDbType.Bit).Value = isSent ? 1 : 0;

                        if (hasSendCount)
                            cmd.Parameters.Add("@SendCount", SqlDbType.Int).Value = 1;

                        if (hasPriority)
                            cmd.Parameters.Add("@Priority", SqlDbType.Int).Value = priority;

                        if (hasAudience)
                            cmd.Parameters.Add("@Audience", SqlDbType.NVarChar, 50).Value = (object)(audience ?? "") ?? DBNull.Value;

                        if (hasChannel)
                            cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = (object)(channel ?? "") ?? DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
        }

        // =========================
        // Email (Web.config appSettings CONTACT_*)
        // =========================
        private bool SendEmailToUser(int userId, string title, string message, string type, out string error)
        {
            error = null;

            string toEmail = "";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT Email FROM Users WHERE UserID=@ID;", conn))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = userId;
                conn.Open();
                object o = cmd.ExecuteScalar();
                toEmail = (o == null || o == DBNull.Value) ? "" : (o.ToString() ?? "");
            }

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                error = "Kullanıcı email boş.";
                return false;
            }

            string host = ConfigurationManager.AppSettings["CONTACT_SMTP_HOST"] ?? "";
            int port = 587;
            int.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_PORT"], out port);

            string smtpUser = ConfigurationManager.AppSettings["CONTACT_SMTP_USER"] ?? "";
            string smtpPass = ConfigurationManager.AppSettings["CONTACT_SMTP_PASSWORD"] ?? "";
            bool enableSsl = false;
            bool.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_ENABLESSL"], out enableSsl);

            string fromMail = ConfigurationManager.AppSettings["CONTACT_MAIL_FROM"] ?? smtpUser;
            string bcc = ConfigurationManager.AppSettings["CONTACT_MAIL_BCC"] ?? "";

            if (string.IsNullOrWhiteSpace(host))
            {
                error = "SMTP Host boş.";
                return false;
            }

            string subject = $"[{type}] {title}";

            try
            {
                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromMail, "primeonX");
                    mail.To.Add(new MailAddress(toEmail));
                    if (!string.IsNullOrWhiteSpace(bcc))
                        mail.Bcc.Add(new MailAddress(bcc));

                    mail.Subject = subject;
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    mail.Body = message;
                    mail.BodyEncoding = System.Text.Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    using (var client = new SmtpClient(host, port))
                    {
                        client.EnableSsl = enableSsl;
                        client.Timeout = 30000;

                        client.UseDefaultCredentials = false;
                        if (!string.IsNullOrWhiteSpace(smtpUser))
                            client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                        client.Send(mail);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}