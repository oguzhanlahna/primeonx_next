using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class member_expring : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private const int PAGE_SIZE = 20;
        private const int REMINDER_COOLDOWN_HOURS = 1;
        private const int BULK_INTERVAL_DAYS = 7;

        private int PageIndex
        {
            get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
            set { ViewState["PageIndex"] = value < 0 ? 0 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_expiring.view");

            if (!IsPostBack)
            {
                PageIndex = 0;
                if (ddlDays.Items.FindByValue("7") != null) ddlDays.SelectedValue = "7";
                LoadCoursesDropdown();
                BindList(PageIndex);
                ApplyPageActionPermissions();
            }
        }

        private bool CanSendNotification()
        {
            return PermissionHelper.Has("action.member.notification_send");
        }

        private void ApplyPageActionPermissions()
        {
            btnSendAll.Visible = CanSendNotification();
            pnlReadOnlyInfo.Visible = !CanSendNotification();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            BindList(PageIndex);
            ApplyPageActionPermissions();

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            if (ddlDays.Items.FindByValue("7") != null) ddlDays.SelectedValue = "7";
            ddlCourse.SelectedIndex = 0;

            PageIndex = 0;
            BindList(PageIndex);
            ApplyPageActionPermissions();

        }

        protected void lnkPrev_Click(object sender, EventArgs e)
        {
            PageIndex = Math.Max(0, PageIndex - 1);
            BindList(PageIndex);
            ApplyPageActionPermissions();
        }

        protected void lnkNext_Click(object sender, EventArgs e)
        {
            PageIndex = PageIndex + 1;
            BindList(PageIndex);
            ApplyPageActionPermissions();
        }

        private void LoadCoursesDropdown()
        {
            ddlCourse.Items.Clear();
            ddlCourse.Items.Add(new ListItem("Tümü", "0"));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT CourseID, CourseName FROM Courses ORDER BY CourseName;", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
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

        private bool ColumnExists(string table, string column)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", conn))
            {
                cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = table;
                cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = column;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool HasNotificationModel1Columns()
        {
            try
            {
                return ColumnExists("Notifications", "LastSentAt")
                    && ColumnExists("Notifications", "SendCount")
                    && ColumnExists("Notifications", "IsRead")
                    && ColumnExists("Notifications", "ReadAt")
                    && ColumnExists("Notifications", "CreatedDate");
            }
            catch { return false; }
        }

        private void EnsureNotificationModel1OrWarn()
        {
            if (HasNotificationModel1Columns()) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "needCols",
                "Swal.fire('Eksik Kolon','Notifications tablosunda LastSentAt/SendCount/IsRead/ReadAt/CreatedDate kolonları yok. SQL patch çalıştırmalısın.','warning');", true);
        }

        private void BindWidgets(int courseIdFilter, string search, int days, DateTime today)
        {
            int total = 0;
            int urgent = 0;
            int reminded = 0;
            int unread = 0;

            DateTime endLimit = today.AddDays(days);
            bool hasModel1 = HasNotificationModel1Columns();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
;WITH x AS
(
    SELECT
        cs.CourseStudentID,
        DATEDIFF(DAY, @Today, CAST(cs.EndDate AS date)) AS DaysLeft
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    WHERE cs.CourseStatus = N'Aktif'
      AND cs.EndDate IS NOT NULL
      AND CAST(cs.EndDate AS date) >= @Today
      AND CAST(cs.EndDate AS date) <= @EndLimit
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT
    COUNT(1) AS TotalCount,
    SUM(CASE WHEN DaysLeft BETWEEN 0 AND 2 THEN 1 ELSE 0 END) AS UrgentCount
FROM x;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                    cmd.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            total = rd["TotalCount"] == DBNull.Value ? 0 : Convert.ToInt32(rd["TotalCount"]);
                            urgent = rd["UrgentCount"] == DBNull.Value ? 0 : Convert.ToInt32(rd["UrgentCount"]);
                        }
                    }
                }

                if (hasModel1)
                {
                    using (SqlCommand cmd2 = new SqlCommand(@"
;WITH pop AS
(
    SELECT cs.CourseStudentID
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    WHERE cs.CourseStatus = N'Aktif'
      AND cs.EndDate IS NOT NULL
      AND CAST(cs.EndDate AS date) >= @Today
      AND CAST(cs.EndDate AS date) <= @EndLimit
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT
    SUM(CASE WHEN n.SendCount IS NOT NULL AND n.SendCount > 0 THEN 1 ELSE 0 END) AS RemindedCount,
    SUM(CASE WHEN ISNULL(n.IsRead,0) = 0 AND ISNULL(n.SendCount,0) > 0 THEN 1 ELSE 0 END) AS UnreadCount
FROM pop p
OUTER APPLY
(
    SELECT TOP 1 SendCount, IsRead
    FROM Notifications
    WHERE CourseStudentID = p.CourseStudentID
      AND NotificationType='RenewalReminder'
) n;", conn))
                    {
                        cmd2.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                        cmd2.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;
                        cmd2.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                        cmd2.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                        using (SqlDataReader rd = cmd2.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                reminded = rd["RemindedCount"] == DBNull.Value ? 0 : Convert.ToInt32(rd["RemindedCount"]);
                                unread = rd["UnreadCount"] == DBNull.Value ? 0 : Convert.ToInt32(rd["UnreadCount"]);
                            }
                        }
                    }
                }

                conn.Close();
            }

            lblWidgetTotal.Text = total.ToString();
            lblWidgetUrgent.Text = urgent.ToString();
            lblWidgetReminded.Text = reminded.ToString();
            lblWidgetUnread.Text = unread.ToString();
        }

        private void BindList(int pageIndex)
        {
            EnsureNotificationModel1OrWarn();

            int totalCount = 0;
            DataTable dt = new DataTable();

            int startRow = (pageIndex * PAGE_SIZE) + 1;
            int endRow = startRow + PAGE_SIZE - 1;

            DateTime today = DateTime.Now.Date;
            string search = (txtSearch.Text ?? "").Trim();

            int days = 7;
            int.TryParse(ddlDays.SelectedValue, out days);
            if (days <= 0) days = 7;

            DateTime endLimit = today.AddDays(days);

            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            BindWidgets(courseIdFilter, search, days, today);

            bool hasModel1 = HasNotificationModel1Columns();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCount = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStatus = N'Aktif'
  AND cs.EndDate IS NOT NULL
  AND CAST(cs.EndDate AS date) >= @Today
  AND CAST(cs.EndDate AS date) <= @EndLimit
  AND (@CourseID = 0 OR cs.CourseID = @CourseID)
  AND (
        @Search = '' OR
        (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
        ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
      );", conn))
                {
                    cmdCount.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                    cmdCount.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;
                    cmdCount.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmdCount.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                string notifApply = hasModel1
                    ? @"
    OUTER APPLY
    (
        SELECT TOP 1
            ISNULL(SendCount,0) AS SendCount,
            LastSentAt,
            ISNULL(IsRead,0) AS IsRead,
            ReadAt
        FROM Notifications
        WHERE CourseStudentID = cs.CourseStudentID
          AND NotificationType = 'RenewalReminder'
    ) nf"
                    : @"
    OUTER APPLY
    (
        SELECT
            COUNT(1) AS SendCount,
            MAX(CreatedDate) AS LastSentAt,
            0 AS IsRead,
            NULL AS ReadAt
        FROM Notifications
        WHERE CourseStudentID = cs.CourseStudentID
          AND NotificationType = 'RenewalReminder'
    ) nf";

                using (SqlCommand cmd = new SqlCommand($@"
;WITH x AS
(
    SELECT
        cs.CourseStudentID,
        u.UserID,
        u.FirstName,
        u.Surname,
        u.Phone,
        u.ProfilePic,
        c.CourseName,
        cs.EndDate,

        DATEDIFF(DAY, @Today, CAST(cs.EndDate AS date)) AS DaysLeft,

        ISNULL(nf.SendCount,0) AS ReminderCount,
        nf.LastSentAt AS LastReminderDate,
        nf.IsRead AS NotifIsRead,

        ROW_NUMBER() OVER (
            ORDER BY
                DATEDIFF(DAY, @Today, CAST(cs.EndDate AS date)) ASC,
                cs.CourseStudentID DESC
        ) AS rn
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    {notifApply}
    WHERE cs.CourseStatus = N'Aktif'
      AND cs.EndDate IS NOT NULL
      AND CAST(cs.EndDate AS date) >= @Today
      AND CAST(cs.EndDate AS date) <= @EndLimit
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT *
FROM x
WHERE rn BETWEEN @StartRow AND @EndRow
ORDER BY rn;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                    cmd.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            lblTotalCount.Text = totalCount.ToString();

            if (totalCount <= 0)
            {
                pnlEmpty.Visible = true;
                rptExpiring.DataSource = null;
                rptExpiring.DataBind();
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

            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));
            dt.Columns.Add("EndDateText", typeof(string));
            dt.Columns.Add("DaysLeftText", typeof(string));
            dt.Columns.Add("RowCss", typeof(string));
            dt.Columns.Add("EndWarnHtml", typeof(string));
            dt.Columns.Add("StatusBadgeHtml", typeof(string));
            dt.Columns.Add("NotifReadBadgeHtml", typeof(string));
            dt.Columns.Add("ReminderInfoHtml", typeof(string));
            dt.Columns.Add("ReminderBtnText", typeof(string));
            dt.Columns.Add("CanSend", typeof(int));
            dt.Columns.Add("CooldownText", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string firstName = row["FirstName"]?.ToString() ?? "";
                string surname = row["Surname"]?.ToString() ?? "";
                row["FullName"] = (firstName + " " + surname).Trim();

                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();

                DateTime endDate = Convert.ToDateTime(row["EndDate"]);
                row["EndDateText"] = endDate.ToString("dd.MM.yyyy");

                int daysLeft = row["DaysLeft"] == DBNull.Value ? 0 : Convert.ToInt32(row["DaysLeft"]);
                if (daysLeft < 0) daysLeft = 0;
                row["DaysLeftText"] = daysLeft.ToString();

                string statusHtml = "<span class='badge badge-soft-warning'>Yakında Bitiyor</span>";
                string rowCss = "";
                string warnHtml = "";

                if (daysLeft <= 2)
                {
                    statusHtml = "<span class='badge badge-soft-danger'>Acil</span>";
                    warnHtml = "<span class='ms-1 text-danger' title='0-2 gün kaldı'><i class='fas fa-exclamation-triangle'></i></span>";
                    rowCss = "table-danger";
                }
                else if (daysLeft <= 7)
                {
                    warnHtml = "<span class='ms-1 text-warning' title='Son 7 gün'><i class='fas fa-exclamation-circle'></i></span>";
                }

                row["StatusBadgeHtml"] = statusHtml;
                row["RowCss"] = rowCss;
                row["EndWarnHtml"] = warnHtml;

                int isRead = row["NotifIsRead"] == DBNull.Value ? 0 : Convert.ToInt32(row["NotifIsRead"]);
                int sendCount = row["ReminderCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["ReminderCount"]);
                DateTime? lastSent = row["LastReminderDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastReminderDate"]);

                if (sendCount <= 0)
                    row["NotifReadBadgeHtml"] = "<span class='badge badge-soft-secondary'>Bildirim yok</span>";
                else
                    row["NotifReadBadgeHtml"] = (isRead == 1)
                        ? "<span class='badge badge-soft-success'>Okundu</span>"
                        : "<span class='badge badge-soft-warning text-dark'>Okunmadı</span>";

                if (sendCount <= 0)
                {
                    row["ReminderInfoHtml"] = "<span class='text-muted font-13'>Hatırlatma yok</span>";
                }
                else
                {
                    string lastText = lastSent.HasValue ? lastSent.Value.ToString("dd.MM.yyyy HH:mm") : "-";
                    row["ReminderInfoHtml"] =
                        $"<div class='font-13'><span class='fw-semibold'>Hatırlatma Adet:</span> {sendCount}</div>" +
                        $"<div class='text-muted font-13'><span class='fw-semibold'>Son:</span> {lastText}</div>";
                }

                row["ReminderBtnText"] = (sendCount > 0) ? "Tekrar Hatırlat" : "Hatırlat";

                int canSend = 1;
                string cooldown = "";

                if (lastSent.HasValue)
                {
                    double hours = (DateTime.Now - lastSent.Value).TotalHours;
                    if (hours < REMINDER_COOLDOWN_HOURS)
                    {
                        canSend = 0;
                        int left = (int)Math.Ceiling(REMINDER_COOLDOWN_HOURS - hours);
                        if (left < 1) left = 1;
                        cooldown = $"Son hatırlatma çok yeni. {left} saat sonra tekrar deneyebilirsin.";
                    }
                }

                row["CanSend"] = canSend;
                row["CooldownText"] = cooldown;
            }

            rptExpiring.DataSource = dt;
            rptExpiring.DataBind();
            SetPager(totalCount, pageIndex);
        }

        private void SetPager(int totalCount, int pageIndex)
        {
            int totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            if (totalPages <= 0) totalPages = 1;

            lblCurrentPage.Text = (pageIndex + 1).ToString();
            lblPageInfo.Text = $"{pageIndex + 1} / {totalPages}";

            lnkPrev.Enabled = pageIndex > 0;
            lnkNext.Enabled = pageIndex < (totalPages - 1);
        }

        protected void rptExpiring_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView drv = e.Item.DataItem as DataRowView;
            if (drv == null) return;

            int canSend = drv["CanSend"] == DBNull.Value ? 1 : Convert.ToInt32(drv["CanSend"]);
            string cooldownText = drv["CooldownText"]?.ToString() ?? "";

            LinkButton btn = e.Item.FindControl("btnReminder") as LinkButton;
            if (btn != null)
            {
                btn.Visible = CanSendNotification();

                if (!CanSendNotification())
                    return;

                if (canSend == 1)
                {
                    btn.OnClientClick = BuildSwalConfirmPostback(
                        btn.UniqueID,
                        "Hatırlatma gönderilsin mi?",
                        "Bu üye için yenileme hatırlatma kaydı oluşturulacak / güncellenecek ve sayaç artacak."
                    );
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(cooldownText))
                        cooldownText = "Hatırlatma çok yakın zamanda gönderilmiş. Biraz beklemelisin.";

                    btn.OnClientClick = $@"Swal.fire('Bilgi','{EscapeJs(cooldownText)}','info'); return false;";
                    btn.Attributes["title"] = cooldownText;
                }
            }
        }

        private string BuildSwalConfirmPostback(string uniqueId, string title, string text)
        {
            return $@"
Swal.fire({{
  title: '{EscapeJs(title)}',
  text: '{EscapeJs(text)}',
  icon: 'question',
  showCancelButton: true,
  confirmButtonText: 'Evet',
  cancelButtonText: 'Vazgeç',
  reverseButtons: true
}}).then((result) => {{
  if (result.isConfirmed) {{
    __doPostBack('{uniqueId}', '');
  }}
}});
return false;";
        }

        private string EscapeJs(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("'", "\\'");
        }

        protected void rptExpiring_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "remind") return;

            if (!CanSendNotification())
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Yenileme hatırlatma yetkisiz denemesi",
                    description: $"CourseStudentID: {Convert.ToString(e.CommandArgument)}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            EnsureNotificationModel1OrWarn();
            if (!HasNotificationModel1Columns())
                return;

            if (e.CommandArgument == null ||
                !int.TryParse(e.CommandArgument.ToString(), out int courseStudentId) ||
                courseStudentId <= 0)
                return;

            ExpiringMemberAuditInfo info = GetExpiringMemberAuditInfo(courseStudentId);

            string title = "Üyelik Yenileme Hatırlatması";
            string msg = "Üyeliğinizin bitiş tarihi yaklaşıyor. Yenileme için bizimle iletişime geçebilirsiniz.";
            string type = "RenewalReminder";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    int userId = 0;
                    using (SqlCommand cmdUser = new SqlCommand(@"SELECT UserID FROM CourseStudents WHERE CourseStudentID=@ID;", conn))
                    {
                        cmdUser.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentId;
                        object o = cmdUser.ExecuteScalar();
                        if (o == null || o == DBNull.Value) return;
                        userId = Convert.ToInt32(o);
                    }

                    int existingId = 0;
                    DateTime? lastSent = null;

                    using (SqlCommand cmdGet = new SqlCommand(@"
SELECT TOP 1 NotificationID, LastSentAt
FROM Notifications
WHERE CourseStudentID=@CSID AND NotificationType=@T;", conn))
                    {
                        cmdGet.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                        cmdGet.Parameters.Add("@T", SqlDbType.NVarChar, 50).Value = type;

                        using (SqlDataReader rd = cmdGet.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                existingId = rd["NotificationID"] == DBNull.Value ? 0 : Convert.ToInt32(rd["NotificationID"]);
                                lastSent = rd["LastSentAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["LastSentAt"]);
                            }
                        }
                    }

                    if (lastSent.HasValue && (DateTime.Now - lastSent.Value).TotalHours < REMINDER_COOLDOWN_HOURS)
                    {
                        ShowInfo("Bu üyeye çok yakın zamanda hatırlatma gönderilmiş. Biraz bekleyin.");
                        return;
                    }

                    if (existingId <= 0)
                    {
                        using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO Notifications
(UserID, CourseStudentID, Title, Message, NotificationType, CreatedDate, LastSentAt, SendCount, IsRead, ReadAt)
VALUES
(@UserID, @CourseStudentID, @Title, @Message, @Type, GETDATE(), GETDATE(), 1, 0, NULL);", conn))
                        {
                            cmdIns.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmdIns.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                            cmdIns.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                            cmdIns.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                            cmdIns.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = type;
                            cmdIns.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand cmdUpd = new SqlCommand(@"
UPDATE Notifications
SET
    Title=@Title,
    Message=@Message,
    LastSentAt=GETDATE(),
    SendCount = ISNULL(SendCount,0) + 1,
    IsRead = 0,
    ReadAt = NULL
WHERE NotificationID=@ID;", conn))
                        {
                            cmdUpd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                            cmdUpd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                            cmdUpd.Parameters.Add("@ID", SqlDbType.Int).Value = existingId;
                            cmdUpd.ExecuteNonQuery();
                        }
                    }

                    conn.Close();
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Yenileme hatırlatması oluşturuldu",
                    description: $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Üye: {info.FullName}, Kurs: {info.CourseName}",
                    entityType: "Notification",
                    entityId: courseStudentId,
                    isSuccess: true
                );

                ShowSuccess("Yenileme hatırlatması oluşturuldu / güncellendi.");
                BindList(PageIndex);
                ApplyPageActionPermissions();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Yenileme hatırlatması başarısız",
                    description: $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: courseStudentId,
                    isSuccess: false
                );

                ShowError("İşlem başarısız: " + ex.Message);
            }
        }

        protected void btnSendAll_Click(object sender, EventArgs e)
        {
            if (!CanSendNotification())
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Toplu yenileme hatırlatma yetkisiz denemesi",
                    description: "Kullanıcı toplu yenileme hatırlatması göndermeyi yetkisiz denedi.",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            EnsureNotificationModel1OrWarn();
            if (!HasNotificationModel1Columns())
                return;

            string search = (txtSearch.Text ?? "").Trim();

            int days = 7;
            int.TryParse(ddlDays.SelectedValue, out days);
            if (days <= 0) days = 7;

            DateTime today = DateTime.Now.Date;
            DateTime endLimit = today.AddDays(days);

            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            string title = "Üyelik Yenileme Hatırlatması";
            string msg = "Üyeliğinizin bitiş tarihi yaklaşıyor. Yenileme için bizimle iletişime geçebilirsiniz.";
            string type = "RenewalReminder";

            try
            {
                int affected = 0;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
;WITH src AS
(
    SELECT
        cs.CourseStudentID,
        cs.UserID
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    WHERE cs.CourseStatus = N'Aktif'
      AND cs.EndDate IS NOT NULL
      AND CAST(cs.EndDate AS date) >= @Today
      AND CAST(cs.EndDate AS date) <= @EndLimit
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
MERGE Notifications AS t
USING src AS s
ON  t.CourseStudentID = s.CourseStudentID
AND t.NotificationType = @Type
WHEN MATCHED AND (t.LastSentAt IS NULL OR t.LastSentAt < DATEADD(DAY, -@IntervalDays, GETDATE()))
    THEN UPDATE SET
        Title=@Title,
        Message=@Message,
        LastSentAt=GETDATE(),
        SendCount = ISNULL(t.SendCount,0) + 1,
        IsRead = 0,
        ReadAt = NULL
WHEN NOT MATCHED
    THEN INSERT (UserID, CourseStudentID, Title, Message, NotificationType, CreatedDate, LastSentAt, SendCount, IsRead, ReadAt)
         VALUES (s.UserID, s.CourseStudentID, @Title, @Message, @Type, GETDATE(), GETDATE(), 1, 0, NULL)
OUTPUT $action AS MergeAction;", conn))
                    {
                        cmd.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                        cmd.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;
                        cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = type;
                        cmd.Parameters.Add("@IntervalDays", SqlDbType.Int).Value = BULK_INTERVAL_DAYS;

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read()) affected++;
                        }

                        ShowSuccess("Toplu hatırlatma işlendi (adetler arttı). Etkilenen: " + affected);
                    }

                    conn.Close();
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Toplu yenileme hatırlatması gönderildi",
                    description: $"Etkilenen: {affected}, Search: {search}, Days: {days}, CourseID: {courseIdFilter}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: true
                );

                PageIndex = 0;
                BindList(PageIndex);
                ApplyPageActionPermissions();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Toplu yenileme hatırlatması başarısız",
                    description: $"Search: {search}, Days: {days}, CourseID: {courseIdFilter}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("Toplu işlem başarısız: " + ex.Message);
            }
        }

        private ExpiringMemberAuditInfo GetExpiringMemberAuditInfo(int courseStudentId)
        {
            ExpiringMemberAuditInfo info = new ExpiringMemberAuditInfo
            {
                CourseStudentId = courseStudentId,
                UserId = 0,
                FullName = "-",
                CourseName = "-"
            };

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    cs.CourseStudentID,
    cs.UserID,
    ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'') AS FullName,
    ISNULL(c.CourseName,'') AS CourseName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStudentID = @CSID;", conn))
            {
                cmd.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                conn.Open();

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        info.UserId = rd["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(rd["UserID"]);
                        info.FullName = rd["FullName"] == DBNull.Value ? "-" : rd["FullName"].ToString();
                        info.CourseName = rd["CourseName"] == DBNull.Value ? "-" : rd["CourseName"].ToString();
                    }
                }
            }

            return info;
        }

        private class ExpiringMemberAuditInfo
        {
            public int CourseStudentId { get; set; }
            public int UserId { get; set; }
            public string FullName { get; set; }
            public string CourseName { get; set; }
        }

        private void ShowSuccess(string message)
        {
            string safe = EscapeJs(message);
            ScriptManager.RegisterStartupScript(this, GetType(), "swalSuccess_" + Guid.NewGuid().ToString("N"),
                $"Swal.fire('Başarılı','{safe}','success');", true);
        }

        private void ShowError(string message)
        {
            string safe = EscapeJs(message);
            ScriptManager.RegisterStartupScript(this, GetType(), "swalError_" + Guid.NewGuid().ToString("N"),
                $"Swal.fire('Hata','{safe}','error');", true);
        }

        private void ShowInfo(string message)
        {
            string safe = EscapeJs(message);
            ScriptManager.RegisterStartupScript(this, GetType(), "swalInfo_" + Guid.NewGuid().ToString("N"),
                $"Swal.fire('Bilgi','{safe}','info');", true);
        }
    }
}