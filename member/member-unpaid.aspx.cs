using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class member_unpaid : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private const int PAGE_SIZE = 20;
        private const int REMINDER_COOLDOWN_HOURS = 6;
        private const int BULK_INTERVAL_DAYS = 7;

        private const string NOTIF_TYPE_REMINDER = "PaymentReminder";
        private const string NOTIF_TYPE_MAIL = "PaymentReminder_Email";

        private int PageIndex
        {
            get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
            set { ViewState["PageIndex"] = value < 0 ? 0 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_unpaid.view");

            if (!IsPostBack)
            {
                PageIndex = 0;
                LoadCoursesDropdown();
                BindList(PageIndex);
                ApplyPageActionPermissions();
            }
        }

        private bool CanSendNotification()
        {
            return PermissionHelper.Has("action.member.notification_send");
        }

        private bool CanSendMail()
        {
            return PermissionHelper.Has("action.member.email_send");
        }

        private void ApplyPageActionPermissions()
        {
            btnSendAll.Visible = CanSendNotification();
            pnlReadOnlyInfo.Visible = !CanSendNotification() && !CanSendMail();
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
            ddlCourse.Items.Add(new ListItem("Tümü", ""));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT CourseID, CourseName FROM Courses ORDER BY CourseName;", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        ddlCourse.Items.Add(new ListItem(r["CourseName"].ToString(), r["CourseID"].ToString()));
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
                int c = Convert.ToInt32(cmd.ExecuteScalar());
                return c > 0;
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
            catch
            {
                return false;
            }
        }

        private void EnsureNotificationModel1OrWarn()
        {
            if (HasNotificationModel1Columns()) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "needCols",
                "Swal.fire('Eksik Kolon','Notifications tablosunda LastSentAt/SendCount/IsRead/ReadAt kolonları yok. SQL patch çalıştırmalısın.','warning');", true);
        }

        private void BindWidgets(int courseIdFilter, string search)
        {
            int unpaidTotal = 0;
            int expiredTotal = 0;
            decimal totalDebt = 0m;
            int todayReminder = 0;

            bool hasModel1 = HasNotificationModel1Columns();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
;WITH x AS (
    SELECT
        cs.CourseStudentID,
        cs.EndDate,
        (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS RemainingAmount
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
      AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
      AND ISNULL(cp.PaymentStatus, 1) <> 2
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT
    COUNT(1) AS UnpaidTotal,
    SUM(CASE WHEN EndDate IS NOT NULL AND CAST(EndDate AS date) < CAST(GETDATE() AS date) THEN 1 ELSE 0 END) AS ExpiredTotal,
    SUM(RemainingAmount) AS TotalDebt
FROM x;", conn))
                {
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            unpaidTotal = rd["UnpaidTotal"] == DBNull.Value ? 0 : Convert.ToInt32(rd["UnpaidTotal"]);
                            expiredTotal = rd["ExpiredTotal"] == DBNull.Value ? 0 : Convert.ToInt32(rd["ExpiredTotal"]);
                            totalDebt = rd["TotalDebt"] == DBNull.Value ? 0m : Convert.ToDecimal(rd["TotalDebt"]);
                        }
                    }
                }

                if (hasModel1)
                {
                    using (SqlCommand cmd2 = new SqlCommand(@"
SELECT COUNT(1)
FROM Notifications n
WHERE n.NotificationType=@T
  AND n.LastSentAt IS NOT NULL
  AND CAST(n.LastSentAt AS date) = CAST(GETDATE() AS date);", conn))
                    {
                        cmd2.Parameters.Add("@T", SqlDbType.NVarChar, 100).Value = NOTIF_TYPE_REMINDER;
                        object o = cmd2.ExecuteScalar();
                        todayReminder = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                    }
                }

                conn.Close();
            }

            lblWidgetUnpaid.Text = unpaidTotal.ToString();
            lblWidgetExpired.Text = expiredTotal.ToString();
            lblWidgetDebt.Text = "₺" + totalDebt.ToString("N2", new CultureInfo("tr-TR"));
            lblWidgetReminderToday.Text = todayReminder.ToString();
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

            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            BindWidgets(courseIdFilter, search);

            bool hasModel1 = HasNotificationModel1Columns();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCount = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
  AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
  AND ISNULL(cp.PaymentStatus, 1) <> 2
  AND (@CourseID = 0 OR cs.CourseID = @CourseID)
  AND (
        @Search = '' OR
        (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
        ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
      );", conn))
                {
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
          AND NotificationType = @NotifType
        ORDER BY ISNULL(LastSentAt, CreatedDate) DESC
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
          AND NotificationType = @NotifType
    ) nf";

                string mailApply = @"
    OUTER APPLY
    (
        SELECT
            COUNT(1) AS MailCount,
            MAX(LastSentAt) AS LastMailAt
        FROM Notifications
        WHERE CourseStudentID = cs.CourseStudentID
          AND NotificationType = @MailType
    ) nm";

                using (SqlCommand cmd = new SqlCommand($@"
;WITH x AS
(
    SELECT
        cs.CourseStudentID,
        cs.CourseStatus,
        u.UserID,
        u.FirstName,
        u.Surname,
        u.Phone,
        u.ProfilePic,
        ISNULL(u.Email,'') AS Email,
        c.CourseName,

        cs.EnrollmentDate,
        cs.StartDate AS StudentStartDate,
        cs.EndDate   AS StudentEndDate,

        ISNULL(cp.CourseFee, 0) AS CourseFee,
        ISNULL(cp.PaidAmount, 0) AS PaidAmount,
        (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS RemainingAmount,

        ISNULL(nf.SendCount, 0) AS ReminderCount,
        nf.LastSentAt AS LastReminderDate,
        nf.IsRead AS NotifIsRead,

        ISNULL(nm.MailCount,0) AS MailCount,
        nm.LastMailAt AS LastMailDate,

        CASE WHEN cs.EndDate IS NOT NULL AND CAST(cs.EndDate AS date) < CAST(GETDATE() AS date) THEN 1 ELSE 0 END AS IsExpired,

        ROW_NUMBER() OVER (
            ORDER BY
                CASE WHEN cs.EndDate IS NOT NULL AND CAST(cs.EndDate AS date) < CAST(GETDATE() AS date) THEN 0 ELSE 1 END ASC,
                CASE WHEN cs.CourseStatus = N'Askıda' THEN 0 ELSE 1 END ASC,
                (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) DESC,
                ISNULL(cs.EndDate,'99991231') ASC,
                cs.CourseStudentID DESC
        ) AS rn
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    {notifApply}
    {mailApply}
    WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
      AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
      AND ISNULL(cp.PaymentStatus, 1) <> 2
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
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;
                    cmd.Parameters.Add("@NotifType", SqlDbType.NVarChar, 100).Value = NOTIF_TYPE_REMINDER;
                    cmd.Parameters.Add("@MailType", SqlDbType.NVarChar, 100).Value = NOTIF_TYPE_MAIL;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            lblTotalCount.Text = totalCount.ToString();

            if (totalCount <= 0)
            {
                pnlEmpty.Visible = true;
                rptUnpaidList.DataSource = null;
                rptUnpaidList.DataBind();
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
            dt.Columns.Add("RemainingText", typeof(string));
            dt.Columns.Add("EndWarnHtml", typeof(string));
            dt.Columns.Add("RowCss", typeof(string));
            dt.Columns.Add("ReminderInfoHtml", typeof(string));
            dt.Columns.Add("ReminderBtnText", typeof(string));
            dt.Columns.Add("CanSend", typeof(int));
            dt.Columns.Add("CooldownText", typeof(string));
            dt.Columns.Add("StatusBadgeHtml", typeof(string));
            dt.Columns.Add("NotifReadBadgeHtml", typeof(string));
            dt.Columns.Add("HasEmail", typeof(bool));
            dt.Columns.Add("EmailHintHtml", typeof(string));
            dt.Columns.Add("MailInfoHtml", typeof(string));
            dt.Columns.Add("HasMail", typeof(bool));
            dt.Columns.Add("MailBtnText", typeof(string));
            dt.Columns.Add("MailResendVisible", typeof(bool));

            CultureInfo tr = new CultureInfo("tr-TR");

            foreach (DataRow row in dt.Rows)
            {
                string firstName = row["FirstName"]?.ToString() ?? "";
                string surname = row["Surname"]?.ToString() ?? "";
                row["FullName"] = (firstName + " " + surname).Trim();
                row["DetailUrl"] = "/member/payment-details.aspx?coursestudentid=" + row["CourseStudentID"].ToString();

                string courseStatus = row["CourseStatus"] == DBNull.Value ? "" : row["CourseStatus"].ToString();
                row["StatusBadgeHtml"] = (courseStatus == "Askıda")
                    ? "<span class='badge badge-soft-secondary'>ASKIDA</span>"
                    : "<span class='badge badge-soft-success'>AKTİF</span>";

                DateTime? endDate = row["StudentEndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentEndDate"]);
                row["EndDateText"] = endDate.HasValue ? endDate.Value.ToString("dd.MM.yyyy") : "-";

                int daysLeft = 0;
                string warnHtml = "";
                string rowCss = "";

                if (endDate.HasValue)
                {
                    int diff = (endDate.Value.Date - today).Days;
                    if (diff < 0)
                    {
                        daysLeft = 0;
                        warnHtml = "<span class='ms-1 text-danger' title='Üyelik süresi geçmiş'><i class='fas fa-exclamation-triangle'></i></span>";
                        rowCss = "table-danger";
                    }
                    else
                    {
                        daysLeft = diff;
                        if (diff <= 7)
                            warnHtml = "<span class='ms-1 text-warning' title='Son 7 gün'><i class='fas fa-exclamation-circle'></i></span>";
                    }
                }

                row["EndWarnHtml"] = warnHtml;
                row["RowCss"] = rowCss;
                row["DaysLeftText"] = endDate.HasValue ? daysLeft.ToString() : "-";

                decimal remaining = row["RemainingAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["RemainingAmount"]);
                row["RemainingText"] = "₺" + remaining.ToString("N2", tr);

                int isRead = row["NotifIsRead"] == DBNull.Value ? 0 : Convert.ToInt32(row["NotifIsRead"]);
                row["NotifReadBadgeHtml"] = (isRead == 1)
                    ? "<span class='badge badge-soft-success'>Okundu</span>"
                    : "<span class='badge badge-soft-warning text-dark'>Okunmadı</span>";

                int sendCount = row["ReminderCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["ReminderCount"]);
                DateTime? lastSent = row["LastReminderDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastReminderDate"]);

                bool hasReminder = sendCount > 0;
                row["ReminderBtnText"] = hasReminder ? "Tekrar Hatırlat" : "Hatırlat";

                int canSend = 1;
                string cooldownText = "";

                if (lastSent.HasValue)
                {
                    double hours = (DateTime.Now - lastSent.Value).TotalHours;
                    if (hours < REMINDER_COOLDOWN_HOURS)
                    {
                        canSend = 0;
                        int left = (int)Math.Ceiling(REMINDER_COOLDOWN_HOURS - hours);
                        if (left < 1) left = 1;
                        cooldownText = $"Son hatırlatma çok yeni. {left} saat sonra tekrar deneyebilirsin.";
                    }
                }

                row["CanSend"] = canSend;
                row["CooldownText"] = cooldownText;

                string lastText = lastSent.HasValue ? lastSent.Value.ToString("dd.MM.yyyy HH:mm") : "-";
                row["ReminderInfoHtml"] = hasReminder
                    ? $"<span class='text-muted'>Adet: <b>{sendCount}</b> • Son: <b>{lastText}</b></span>"
                    : "<span class='text-muted'>Henüz hatırlatma yok</span>";

                int mailCount = row["MailCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["MailCount"]);
                DateTime? lastMail = row["LastMailDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastMailDate"]);

                bool hasMail = mailCount > 0;
                row["HasMail"] = hasMail;
                row["MailBtnText"] = hasMail ? "Mail Gönderildi" : "Mail Gönder";
                row["MailResendVisible"] = hasMail;

                string lastMailText = lastMail.HasValue ? lastMail.Value.ToString("dd.MM.yyyy HH:mm") : "-";
                row["MailInfoHtml"] = hasMail
                    ? $"<span class='text-muted'>Adet: <b>{mailCount}</b> • Son: <b>{lastMailText}</b></span>"
                    : "<span class='text-muted'>Henüz mail yok</span>";

                string email = row["Email"] == DBNull.Value ? "" : (row["Email"].ToString() ?? "");
                bool hasEmail = !string.IsNullOrWhiteSpace(email);
                row["HasEmail"] = hasEmail;
                row["EmailHintHtml"] = hasEmail
                    ? "<span class='text-muted'>📧 " + Server.HtmlEncode(email) + "</span>"
                    : "<span class='text-danger'>📧 Email yok</span>";
            }

            rptUnpaidList.DataSource = dt;
            rptUnpaidList.DataBind();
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

        protected void rptUnpaidList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView drv = e.Item.DataItem as DataRowView;
            if (drv == null) return;

            int canSend = drv["CanSend"] == DBNull.Value ? 1 : Convert.ToInt32(drv["CanSend"]);
            string cooldownText = drv["CooldownText"]?.ToString() ?? "";

            bool hasEmail = drv["HasEmail"] != DBNull.Value && Convert.ToBoolean(drv["HasEmail"]);
            bool hasMail = drv["HasMail"] != DBNull.Value && Convert.ToBoolean(drv["HasMail"]);

            bool canNotification = CanSendNotification();
            bool canMail = CanSendMail();

            LinkButton btnReminder = e.Item.FindControl("btnReminder") as LinkButton;
            LinkButton btnMail = e.Item.FindControl("btnMail") as LinkButton;
            LinkButton btnMailResend = e.Item.FindControl("btnMailResend") as LinkButton;

            if (btnReminder != null)
            {
                btnReminder.Visible = canNotification;
                btnReminder.Enabled = canNotification;

                if (canNotification)
                {
                    if (canSend == 1)
                    {
                        btnReminder.OnClientClick = BuildSwalConfirmPostback(
                            btnReminder.UniqueID,
                            "Hatırlatma gönderilsin mi?",
                            "Bu kullanıcı için ödeme hatırlatma kaydı oluşturulacak / güncellenecek."
                        );
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(cooldownText))
                            cooldownText = "Hatırlatma çok yakın zamanda gönderilmiş. Biraz beklemelisin.";

                        btnReminder.OnClientClick = $@"Swal.fire('Bilgi','{EscapeJs(cooldownText)}','info'); return false;";
                        btnReminder.Attributes["title"] = cooldownText;
                    }
                }
            }

            if (btnMail != null)
            {
                btnMail.Visible = canMail;
                btnMail.Enabled = canMail && hasEmail && !hasMail;

                if (canMail)
                {
                    if (!hasEmail)
                    {
                        btnMail.OnClientClick = "Swal.fire('Uyarı','Bu üyede email adresi yok. Users.Email doldurulmalı.','warning'); return false;";
                    }
                    else if (hasMail)
                    {
                        btnMail.OnClientClick = "Swal.fire('Bilgi','Mail zaten gönderilmiş. Tekrar göndermek için Tekrar Gönder kullan.','info'); return false;";
                    }
                    else
                    {
                        btnMail.OnClientClick = BuildSwalConfirmPostback(
                            btnMail.UniqueID,
                            "Mail gönderilsin mi?",
                            "Üyeye ödeme hatırlatma maili gönderilecek."
                        );
                    }
                }
            }

            if (btnMailResend != null)
            {
                btnMailResend.Visible = canMail && Convert.ToBoolean(drv["MailResendVisible"]);
                btnMailResend.Enabled = canMail && hasEmail;

                if (btnMailResend.Visible)
                {
                    if (!hasEmail)
                    {
                        btnMailResend.OnClientClick = "Swal.fire('Uyarı','Bu üyede email adresi yok. Users.Email doldurulmalı.','warning'); return false;";
                    }
                    else
                    {
                        btnMailResend.OnClientClick = BuildSwalConfirmPostback(
                            btnMailResend.UniqueID,
                            "Mail tekrar gönderilsin mi?",
                            "Üyeye yeniden ödeme hatırlatma maili gönderilecek."
                        );
                    }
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

        protected void rptUnpaidList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "remind" && e.CommandName != "mail" && e.CommandName != "remail") return;

            EnsureNotificationModel1OrWarn();
            if (!HasNotificationModel1Columns())
                return;

            if (e.CommandArgument == null ||
                !int.TryParse(e.CommandArgument.ToString(), out int courseStudentId) ||
                courseStudentId <= 0)
                return;

            PaymentMemberAuditInfo info = GetPaymentMemberAuditInfo(courseStudentId);

            if (e.CommandName == "mail" || e.CommandName == "remail")
            {
                if (!CanSendMail())
                {
                    LogHelper.Log(
                        actionType: "Unauthorized",
                        title: "Ödeme hatırlatma maili yetkisiz denemesi",
                        description: $"CourseStudentID: {courseStudentId}",
                        entityType: "Notification",
                        entityId: courseStudentId,
                        isSuccess: false
                    );

                    ShowError("Bu işlem için yetkiniz yok.");
                    return;
                }

                try
                {
                    if (e.CommandName == "mail")
                    {
                        using (SqlConnection conn = new SqlConnection(connStr))
                        {
                            conn.Open();
                            using (SqlCommand cmdExists = new SqlCommand(@"
SELECT COUNT(1)
FROM Notifications
WHERE CourseStudentID=@CSID
  AND NotificationType=@T;", conn))
                            {
                                cmdExists.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                                cmdExists.Parameters.Add("@T", SqlDbType.NVarChar, 100).Value = NOTIF_TYPE_MAIL;
                                int exists = Convert.ToInt32(cmdExists.ExecuteScalar());
                                if (exists > 0)
                                {
                                    ShowInfo("Bu üyeye daha önce mail gönderilmiş. Tekrar göndermek için Tekrar Gönder kullan.");
                                    return;
                                }
                            }
                        }
                    }

                    string err;
                    bool ok = SendPaymentEmail(courseStudentId, out err);

                    LogHelper.Log(
                        actionType: "Update",
                        title: e.CommandName == "mail" ? "Ödeme hatırlatma maili gönderildi" : "Ödeme hatırlatma maili tekrar gönderildi",
                        description: ok
                            ? $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Üye: {info.FullName}, Kurs: {info.CourseName}"
                            : $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Üye: {info.FullName}, Kurs: {info.CourseName}, Hata: {err}",
                        entityType: "Notification",
                        entityId: courseStudentId,
                        isSuccess: ok
                    );

                    if (ok) ShowSuccess("Mail gönderildi.");
                    else ShowError("Mail gönderilemedi: " + err);

                    BindList(PageIndex);
                    ApplyPageActionPermissions();
                    return;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(
                        actionType: "Update",
                        title: "Ödeme hatırlatma maili gönderimi başarısız",
                        description: $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Mesaj: {ex.Message}",
                        entityType: "Notification",
                        entityId: courseStudentId,
                        isSuccess: false
                    );

                    ShowError("Mail gönderilemedi: " + ex.Message);
                    return;
                }
            }

            if (!CanSendNotification())
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Ödeme hatırlatma yetkisiz denemesi",
                    description: $"CourseStudentID: {courseStudentId}",
                    entityType: "Notification",
                    entityId: courseStudentId,
                    isSuccess: false
                );

                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            string title = "Ödeme Hatırlatması";
            string msg = "Ödemeniz tamamlanmamıştır. Kalan ödeme için lütfen bizimle iletişime geçiniz.";
            string type = NOTIF_TYPE_REMINDER;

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
                        cmdGet.Parameters.Add("@T", SqlDbType.NVarChar, 100).Value = type;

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
                        ShowInfo("Bu kullanıcıya çok yakın zamanda hatırlatma gönderilmiş. Biraz bekleyin.");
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
                            cmdIns.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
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
                    title: "Ödeme hatırlatması oluşturuldu",
                    description: $"CourseStudentID: {courseStudentId}, UserID: {info.UserId}, Üye: {info.FullName}, Kurs: {info.CourseName}",
                    entityType: "Notification",
                    entityId: courseStudentId,
                    isSuccess: true
                );

                ShowSuccess("Hatırlatma kaydı oluşturuldu / güncellendi.");
                BindList(PageIndex);
                ApplyPageActionPermissions();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Ödeme hatırlatması başarısız",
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
                    title: "Toplu ödeme hatırlatma yetkisiz denemesi",
                    description: "Kullanıcı toplu ödeme hatırlatması göndermeyi yetkisiz denedi.",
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
            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            string title = "Ödeme Hatırlatması";
            string msg = "Ödemeniz tamamlanmamıştır. Kalan ödeme için lütfen bizimle iletişime geçiniz.";
            string type = NOTIF_TYPE_REMINDER;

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
    INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
      AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
      AND ISNULL(cp.PaymentStatus, 1) <> 2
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
                        cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
                        cmd.Parameters.Add("@IntervalDays", SqlDbType.Int).Value = BULK_INTERVAL_DAYS;

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read()) affected++;
                        }

                        ShowSuccess("Toplu hatırlatma işlendi. Etkilenen kayıt: " + affected);
                    }

                    conn.Close();
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Toplu ödeme hatırlatması gönderildi",
                    description: $"Etkilenen kayıt: {affected}, Search: {search}, CourseID: {courseIdFilter}",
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
                    title: "Toplu ödeme hatırlatması başarısız",
                    description: $"Search: {search}, CourseID: {courseIdFilter}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("Toplu işlem başarısız: " + ex.Message);
            }
        }

        private bool ColumnExistsSafe(string table, string column)
        {
            try { return ColumnExists(table, column); } catch { return false; }
        }

        private bool SendPaymentEmail(int courseStudentId, out string error)
        {
            error = null;

            int userId = 0;
            string toEmail = "";
            string fullName = "";
            string courseName = "";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    cs.UserID,
    ISNULL(u.Email,'') AS Email,
    (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) AS FullName,
    ISNULL(c.CourseName,'') AS CourseName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStudentID=@CSID;", conn))
            {
                cmd.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                conn.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        error = "Kayıt bulunamadı.";
                        return false;
                    }

                    userId = r["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(r["UserID"]);
                    toEmail = r["Email"] == DBNull.Value ? "" : (r["Email"].ToString() ?? "");
                    fullName = r["FullName"] == DBNull.Value ? "" : (r["FullName"].ToString() ?? "");
                    courseName = r["CourseName"] == DBNull.Value ? "" : (r["CourseName"].ToString() ?? "");
                }
            }

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                error = "Kullanıcı email boş.";
                return false;
            }

            string subject = "Ödeme Hatırlatması";
            string body =
                "Merhaba " + (string.IsNullOrWhiteSpace(fullName) ? "" : fullName) + ",\n\n" +
                (!string.IsNullOrWhiteSpace(courseName) ? ("Kurs: " + courseName + "\n\n") : "") +
                "Ödemeniz tamamlanmamıştır. Kalan ödeme için lütfen bizimle iletişime geçiniz.\n\n" +
                "primeonX";

            bool ok = SendEmailCore(toEmail, subject, body, out string sendErr);

            try
            {
                LogEmailToNotifications(userId, courseStudentId, subject, ok ? body : (body + "\n\n[EMAIL HATA] " + (sendErr ?? "")),
                    NOTIF_TYPE_MAIL, "Email", ok);
            }
            catch { }

            if (!ok) error = sendErr;
            return ok;
        }

        private void LogEmailToNotifications(int userId, int courseStudentId, string title, string message, string type, string channel, bool isSent)
        {
            System.Collections.Generic.List<string> cols = new System.Collections.Generic.List<string> { "UserID", "Title", "Message", "NotificationType" };
            System.Collections.Generic.List<string> vals = new System.Collections.Generic.List<string> { "@UserID", "@Title", "@Message", "@Type" };

            if (ColumnExistsSafe("Notifications", "CourseStudentID")) { cols.Add("CourseStudentID"); vals.Add("@CSID"); }
            if (ColumnExistsSafe("Notifications", "IsRead")) { cols.Add("IsRead"); vals.Add("0"); }
            if (ColumnExistsSafe("Notifications", "IsSent")) { cols.Add("IsSent"); vals.Add("@IsSent"); }
            if (ColumnExistsSafe("Notifications", "LastSentAt")) { cols.Add("LastSentAt"); vals.Add("GETDATE()"); }
            if (ColumnExistsSafe("Notifications", "SendCount")) { cols.Add("SendCount"); vals.Add("1"); }
            if (ColumnExistsSafe("Notifications", "Channel")) { cols.Add("Channel"); vals.Add("@Channel"); }
            if (ColumnExistsSafe("Notifications", "CreatedAt")) { cols.Add("CreatedAt"); vals.Add("GETDATE()"); }
            else if (ColumnExistsSafe("Notifications", "CreatedDate")) { cols.Add("CreatedDate"); vals.Add("GETDATE()"); }

            string sql = $"INSERT INTO Notifications ({string.Join(",", cols)}) VALUES ({string.Join(",", vals)});";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title ?? "";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message ?? "";
                cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type ?? "";

                if (sql.Contains("@CSID"))
                    cmd.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;

                if (sql.Contains("@IsSent"))
                    cmd.Parameters.Add("@IsSent", SqlDbType.Bit).Value = isSent ? 1 : 0;

                if (sql.Contains("@Channel"))
                    cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = channel ?? "";

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private bool SendEmailCore(string toEmail, string subject, string body, out string error)
        {
            error = null;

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

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromMail, "primeonX");
                    mail.To.Add(new MailAddress(toEmail));
                    if (!string.IsNullOrWhiteSpace(bcc))
                        mail.Bcc.Add(new MailAddress(bcc));

                    mail.Subject = subject ?? "";
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    mail.Body = body ?? "";
                    mail.BodyEncoding = System.Text.Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    using (SmtpClient client = new SmtpClient(host, port))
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

        private PaymentMemberAuditInfo GetPaymentMemberAuditInfo(int courseStudentId)
        {
            PaymentMemberAuditInfo info = new PaymentMemberAuditInfo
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

        private class PaymentMemberAuditInfo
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