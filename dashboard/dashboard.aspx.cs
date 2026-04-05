using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

namespace primeonx_next
{
    public partial class dashboard : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private const int PAGE_SIZE = 5;

        private int UnpaidPage
        {
            get { return ViewState["UnpaidPage"] == null ? 0 : (int)ViewState["UnpaidPage"]; }
            set { ViewState["UnpaidPage"] = value < 0 ? 0 : value; }
        }

        private int AbsentPage
        {
            get { return ViewState["AbsentPage"] == null ? 0 : (int)ViewState["AbsentPage"]; }
            set { ViewState["AbsentPage"] = value < 0 ? 0 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.dashboard.view");

            if (!IsPostBack)
            {
                UnpaidPage = 0;
                AbsentPage = 0;

                LoadWidgets();
                LoadMonthlySummary();
                LoadRecentPayments();
                LoadRecentNotifications();

                LoadUnpaidUsersPaged(UnpaidPage);
                LoadAbsentUsersTodayPaged(AbsentPage);
                LoadExpiringMembers7Days();
            }
        }

        // =========================
        // WIDGETS (GÜNLÜK)
        // =========================
        private void LoadWidgets()
        {
            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);

            int courseActive = 0;
            int coursePassive = 0;
            int todayRegistrations = 0;
            int todayPaymentDistinctCount = 0;

            decimal todayIncome = 0m;
            decimal todayExpense = 0m;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT 
    SUM(CASE WHEN CourseStatus = N'Aktif' THEN 1 ELSE 0 END) AS ActiveCount,
    SUM(CASE WHEN CourseStatus <> N'Aktif' OR CourseStatus IS NULL THEN 1 ELSE 0 END) AS PassiveCount
FROM CourseStudents;", conn))
                {
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            courseActive = r["ActiveCount"] == DBNull.Value ? 0 : Convert.ToInt32(r["ActiveCount"]);
                            coursePassive = r["PassiveCount"] == DBNull.Value ? 0 : Convert.ToInt32(r["PassiveCount"]);
                        }
                    }
                }

                string createdCol = DetectUsersCreatedDateColumn(conn);
                if (!string.IsNullOrEmpty(createdCol))
                {
                    string q = $@"
SELECT COUNT(1)
FROM Users
WHERE LOWER(Roles)='student'
  AND {createdCol} >= @Today AND {createdCol} < @Tomorrow;";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                        cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;
                        object o = cmd.ExecuteScalar();
                        todayRegistrations = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                    }
                }

                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(DISTINCT CourseStudentID)
FROM CoursePaymentHistory
WHERE PaymentDate >= @Today AND PaymentDate < @Tomorrow
  AND PaidAmount > 0;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;
                    object o = cmd.ExecuteScalar();
                    todayPaymentDistinctCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (SqlCommand cmd = new SqlCommand(@"
SELECT
    ISNULL(SUM(CASE WHEN PaidAmount > 0 THEN PaidAmount ELSE 0 END), 0) AS Income,
    ISNULL(SUM(CASE WHEN PaidAmount < 0 THEN -PaidAmount ELSE 0 END), 0) AS Expense
FROM CoursePaymentHistory
WHERE PaymentDate >= @Today AND PaymentDate < @Tomorrow;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            todayIncome = r["Income"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Income"]);
                            todayExpense = r["Expense"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Expense"]);
                        }
                    }
                }

                conn.Close();
            }

            decimal todayProfit = todayIncome - todayExpense;

            lblUsersActive.Text = courseActive.ToString();
            lblUsersPassive.Text = coursePassive.ToString();

            lblTodayRegistrations.Text = todayRegistrations.ToString();
            lblTodayPaymentCount.Text = todayPaymentDistinctCount.ToString();

            lblTodayIncome.Text = "₺" + FormatTry(todayIncome);
            lblTodayExpense.Text = "₺" + FormatTry(todayExpense);
            lblTodayProfit.Text = "₺" + FormatTry(todayProfit);
        }

        // =========================
        // AYLIK ÖZET (BU AY)
        // =========================
        private void LoadMonthlySummary()
        {
            DateTime now = DateTime.Now;
            DateTime monthStart = new DateTime(now.Year, now.Month, 1);
            DateTime nextMonth = monthStart.AddMonths(1);

            decimal income = 0m;
            decimal expense = 0m;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT
    ISNULL(SUM(CASE WHEN PaidAmount > 0 THEN PaidAmount ELSE 0 END), 0) AS Income,
    ISNULL(SUM(CASE WHEN PaidAmount < 0 THEN -PaidAmount ELSE 0 END), 0) AS Expense
FROM CoursePaymentHistory
WHERE PaymentDate >= @Start AND PaymentDate < @End;", conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = monthStart;
                    cmd.Parameters.Add("@End", SqlDbType.DateTime).Value = nextMonth;

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            income = r["Income"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Income"]);
                            expense = r["Expense"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Expense"]);
                        }
                    }
                }

                conn.Close();
            }

            decimal profit = income - expense;

            lblMonthIncome.Text = "₺" + FormatTry(income);
            lblMonthExpense.Text = "₺" + FormatTry(expense);
            lblMonthProfit.Text = "₺" + FormatTry(profit);
        }

        // =========================
        // SON ÖDEMELER (TOP 5)
        // =========================
        private void LoadRecentPayments()
        {
            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT TOP 5
    cph.PaymentHistoryID,
    cph.CourseStudentID,
    cph.PaymentDate,
    cph.PaidAmount,
    u.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName
FROM CoursePaymentHistory cph
INNER JOIN CourseStudents cs ON cs.CourseStudentID = cph.CourseStudentID
INNER JOIN Users u ON u.UserID = cs.UserID
WHERE cph.PaidAmount > 0
ORDER BY cph.PaymentDate DESC, cph.PaymentHistoryID DESC;", conn))
                {
                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptRecentPayments.DataSource = null;
                rptRecentPayments.DataBind();
                pnlRecentPaymentsEmpty.Visible = true;
                return;
            }

            pnlRecentPaymentsEmpty.Visible = false;

            dt.Columns.Add("AmountText", typeof(string));
            dt.Columns.Add("PaymentDateText", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                decimal amt = row["PaidAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["PaidAmount"]);
                row["AmountText"] = "₺" + amt.ToString("N2", new CultureInfo("tr-TR"));

                DateTime d = row["PaymentDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["PaymentDate"]);
                row["PaymentDateText"] = d.ToString("dd.MM.yyyy HH:mm");

                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();
            }

            rptRecentPayments.DataSource = dt;
            rptRecentPayments.DataBind();
        }

        // =========================
        // SON BİLDİRİMLER (TOP 5)
        // =========================
        private void LoadRecentNotifications()
        {
            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Notifications tablonda CreatedAt/CreatedDate olabilir, IsDeleted/Deleted olabilir.
                string createdCol = DetectNotificationsCreatedColumn(conn);
                string isDeletedExpr = DetectNotificationsIsDeletedExpr(conn);

                string sql = $@"
SELECT TOP 5
    n.NotificationID,
    n.UserID,
    ISNULL(n.Title,'') AS Title,
    ISNULL(n.Channel,'') AS Channel,
    {createdCol} AS CreatedAt,
    ISNULL(u.FirstName + ' ' + u.Surname,'') AS FullName
FROM Notifications n
LEFT JOIN Users u ON u.UserID = n.UserID
WHERE ({isDeletedExpr} = 0)
ORDER BY {createdCol} DESC, n.NotificationID DESC;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptRecentNotifications.DataSource = null;
                rptRecentNotifications.DataBind();
                pnlRecentNotificationsEmpty.Visible = true;
                return;
            }

            pnlRecentNotificationsEmpty.Visible = false;

            dt.Columns.Add("CreatedAtText", typeof(string));
            dt.Columns.Add("ChannelBadges", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                DateTime d = row["CreatedAt"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["CreatedAt"]);
                row["CreatedAtText"] = d.ToString("dd.MM.yyyy HH:mm");

                string ch = (row["Channel"] == DBNull.Value ? "" : row["Channel"].ToString());
                row["ChannelBadges"] = BuildChannelBadges(ch);
            }

            rptRecentNotifications.DataSource = dt;
            rptRecentNotifications.DataBind();
        }

        private string BuildChannelBadges(string channel)
        {
            // Channel: "InApp;Email" gibi
            if (string.IsNullOrWhiteSpace(channel)) return "";

            var tokens = channel.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => x.Trim())
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

            var html = "";
            foreach (var t in tokens)
            {
                string cls = "badge badge-soft-secondary";
                string text = t;

                if (t.Equals("InApp", StringComparison.OrdinalIgnoreCase) || t.Equals("Uygulama", StringComparison.OrdinalIgnoreCase))
                    cls = "badge badge-soft-primary";
                else if (t.Equals("Email", StringComparison.OrdinalIgnoreCase) || t.Equals("E-Posta", StringComparison.OrdinalIgnoreCase))
                    cls = "badge badge-soft-success";
                else if (t.Equals("SMS", StringComparison.OrdinalIgnoreCase))
                    cls = "badge badge-soft-warning";

                html += $"<span class='{cls} me-1'>{System.Web.HttpUtility.HtmlEncode(text)}</span>";
            }
            return html;
        }

        private string DetectNotificationsCreatedColumn(SqlConnection conn)
        {
            // varsayılan güvenli ifade
            var candidates = new[] { "CreatedAt", "CreatedDate", "CreatedOn", "CreateDate", "InsertDate" };

            var existing = GetColumns(conn, "Notifications");
            foreach (var c in candidates)
                if (existing.Contains(c))
                    return "n.[" + c + "]";

            // yoksa bile null dönmesin
            return "GETDATE()";
        }

        private string DetectNotificationsIsDeletedExpr(SqlConnection conn)
        {
            // var olan bir flag kolonu yakala: IsDeleted, Deleted, Pasif vs.
            var existing = GetColumns(conn, "Notifications");

            if (existing.Contains("IsDeleted")) return "ISNULL(n.[IsDeleted],0)";
            if (existing.Contains("Deleted")) return "ISNULL(n.[Deleted],0)";
            if (existing.Contains("Pasif")) return "ISNULL(n.[Pasif],0)";
            if (existing.Contains("IsPassive")) return "ISNULL(n.[IsPassive],0)";

            // yoksa filtreyi bozmayalım
            return "0";
        }

        private HashSet<string> GetColumns(SqlConnection conn, string tableName)
        {
            DataTable cols = new DataTable();
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @T;", conn))
            {
                cmd.Parameters.AddWithValue("@T", tableName);
                using (SqlDataReader r = cmd.ExecuteReader())
                    cols.Load(r);
            }

            return cols.AsEnumerable()
                .Select(x => x.Field<string>("COLUMN_NAME"))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // ======================================================
        // 1) Ödemesi Tamamlanmamış Kullanıcılar (PAGING)
        // ======================================================
        private void LoadUnpaidUsersPaged(int pageIndex)
        {
            int totalCount = 0;
            DataTable dt = new DataTable();

            int startRow = (pageIndex * PAGE_SIZE) + 1;
            int endRow = startRow + PAGE_SIZE - 1;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCount = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents cs
INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStatus = N'Aktif'
  AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
  AND ISNULL(cp.PaymentStatus, 1) <> 2;", conn))
                {
                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (SqlCommand cmd = new SqlCommand(@"
;WITH x AS
(
    SELECT
        u.UserID,
        (u.FirstName + ' ' + u.Surname) AS FullName,
        u.Phone,
        cs.CourseStudentID,
        ISNULL(cp.CourseFee, 0) AS CourseFee,
        ISNULL(cp.PaidAmount, 0) AS PaidAmount,
        (ISNULL(cp.CourseFee, 0) - ISNULL(cp.PaidAmount, 0)) AS RemainingAmount,
        ROW_NUMBER() OVER (ORDER BY (ISNULL(cp.CourseFee, 0) - ISNULL(cp.PaidAmount, 0)) DESC, cs.CourseStudentID DESC) AS rn
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    WHERE cs.CourseStatus = N'Aktif'
      AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
      AND ISNULL(cp.PaymentStatus, 1) <> 2
)
SELECT *
FROM x
WHERE rn BETWEEN @StartRow AND @EndRow
ORDER BY rn;", conn))
                {
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            lblUnpaidUsersCount.Text = totalCount.ToString();

            if (totalCount <= 0)
            {
                rptUnpaidUsers.DataSource = null;
                rptUnpaidUsers.DataBind();
                pnlUnpaidEmpty.Visible = true;
                pnlUnpaidPager.Visible = false;
                return;
            }

            if (dt.Rows.Count == 0 && pageIndex > 0)
            {
                UnpaidPage = Math.Max(0, pageIndex - 1);
                LoadUnpaidUsersPaged(UnpaidPage);
                return;
            }

            pnlUnpaidEmpty.Visible = false;

            dt.Columns.Add("AmountText", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                decimal remaining = row["RemainingAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["RemainingAmount"]);
                row["AmountText"] = "₺" + remaining.ToString("N2", new CultureInfo("tr-TR"));
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();
            }

            rptUnpaidUsers.DataSource = dt;
            rptUnpaidUsers.DataBind();

            RenderPager_Unpaid(totalCount, pageIndex);
        }

        private void RenderPager_Unpaid(int totalCount, int pageIndex)
        {
            int totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            if (totalPages <= 1)
            {
                pnlUnpaidPager.Visible = false;
                return;
            }

            pnlUnpaidPager.Visible = true;
            lblUnpaidPageInfo.Text = $"{pageIndex + 1} / {totalPages}";

            lnkUnpaidPrev.Enabled = pageIndex > 0;
            lnkUnpaidNext.Enabled = pageIndex < (totalPages - 1);
        }

        protected void lnkUnpaidPrev_Click(object sender, EventArgs e)
        {
            UnpaidPage = Math.Max(0, UnpaidPage - 1);
            LoadUnpaidUsersPaged(UnpaidPage);
        }

        protected void lnkUnpaidNext_Click(object sender, EventArgs e)
        {
            UnpaidPage = UnpaidPage + 1;
            LoadUnpaidUsersPaged(UnpaidPage);
        }

        // ======================================================
        // 2) Derse Katılmayan Kullanıcılar (PAGING - BUGÜN)
        // ======================================================
        private void LoadAbsentUsersTodayPaged(int pageIndex)
        {
            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);

            int totalCount = 0;
            DataTable dt = new DataTable();

            int startRow = (pageIndex * PAGE_SIZE) + 1;
            int endRow = startRow + PAGE_SIZE - 1;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCount = new SqlCommand(@"
SELECT COUNT(1)
FROM
(
    SELECT DISTINCT sa.UserID
    FROM StudentAttendance sa
    INNER JOIN Users u ON u.UserID = sa.UserID
    WHERE LOWER(u.Roles)='student'
      AND u.Status='Active'
      AND sa.AbsentDate >= @Today AND sa.AbsentDate < @Tomorrow
) t;", conn))
                {
                    cmdCount.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmdCount.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (SqlCommand cmd = new SqlCommand(@"
;WITH latestPerUser AS
(
    SELECT
        sa.AttendanceID,
        sa.UserID,
        sa.AbsentDate,
        sa.Notification,
        u.FirstName,
        u.Surname,
        ROW_NUMBER() OVER (PARTITION BY sa.UserID ORDER BY sa.AbsentDate DESC, sa.AttendanceID DESC) AS rnUser
    FROM StudentAttendance sa
    INNER JOIN Users u ON u.UserID = sa.UserID
    WHERE LOWER(u.Roles)='student'
      AND u.Status='Active'
      AND sa.AbsentDate >= @Today AND sa.AbsentDate < @Tomorrow
),
paged AS
(
    SELECT
        AttendanceID,
        UserID,
        FirstName,
        Surname,
        AbsentDate,
        Notification,
        ROW_NUMBER() OVER (ORDER BY AbsentDate DESC, AttendanceID DESC) AS rn
    FROM latestPerUser
    WHERE rnUser = 1
)
SELECT *
FROM paged
WHERE rn BETWEEN @StartRow AND @EndRow
ORDER BY rn;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            lblNoCourseUsersCount.Text = totalCount.ToString();

            if (totalCount <= 0)
            {
                rptNoCourseUsers.DataSource = null;
                rptNoCourseUsers.DataBind();
                pnlNoCourseEmpty.Visible = true;
                pnlAbsentPager.Visible = false;
                return;
            }

            if (dt.Rows.Count == 0 && pageIndex > 0)
            {
                AbsentPage = Math.Max(0, pageIndex - 1);
                LoadAbsentUsersTodayPaged(AbsentPage);
                return;
            }

            pnlNoCourseEmpty.Visible = false;

            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("AbsentDateText", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));
            dt.Columns.Add("HasNotification", typeof(bool));
            dt.Columns.Add("WarningBtnText", typeof(string));
            dt.Columns.Add("ResendBtnVisible", typeof(bool));

            foreach (DataRow row in dt.Rows)
            {
                row["FullName"] = ((row["FirstName"]?.ToString() ?? "") + " " + (row["Surname"]?.ToString() ?? "")).Trim();

                DateTime absentDate = Convert.ToDateTime(row["AbsentDate"]);
                row["AbsentDateText"] = absentDate.ToString("dd.MM.yyyy");

                string userId = row["UserID"].ToString();
                row["DetailUrl"] = "/member/member-details.aspx?id=" + userId;

                string notif = row["Notification"] == DBNull.Value ? "" : row["Notification"].ToString().Trim();
                bool hasNotif = !string.IsNullOrWhiteSpace(notif);

                row["HasNotification"] = hasNotif;
                row["WarningBtnText"] = hasNotif ? "Uyarı Gönderildi" : "Uyarı Gönder";
                row["ResendBtnVisible"] = hasNotif;
            }

            rptNoCourseUsers.DataSource = dt;
            rptNoCourseUsers.DataBind();

            RenderPager_Absent(totalCount, pageIndex);
        }

        private void RenderPager_Absent(int totalCount, int pageIndex)
        {
            int totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            if (totalPages <= 1)
            {
                pnlAbsentPager.Visible = false;
                return;
            }

            pnlAbsentPager.Visible = true;
            lblAbsentPageInfo.Text = $"{pageIndex + 1} / {totalPages}";

            lnkAbsentPrev.Enabled = pageIndex > 0;
            lnkAbsentNext.Enabled = pageIndex < (totalPages - 1);
        }

        protected void lnkAbsentPrev_Click(object sender, EventArgs e)
        {
            AbsentPage = Math.Max(0, AbsentPage - 1);
            LoadAbsentUsersTodayPaged(AbsentPage);
        }

        protected void lnkAbsentNext_Click(object sender, EventArgs e)
        {
            AbsentPage = AbsentPage + 1;
            LoadAbsentUsersTodayPaged(AbsentPage);
        }

        protected void rptNoCourseUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "sendWarning" && e.CommandName != "resendWarning") return;

            int attendanceId = 0;
            if (e.CommandArgument == null || !int.TryParse(e.CommandArgument.ToString(), out attendanceId) || attendanceId <= 0)
                return;

            string msg = "Derse katılım sağlanmadığı için bilgilendirme yapılmıştır. Lütfen bir sonraki derse katılım sağlayınız.";

            try
            {
                if (e.CommandName == "sendWarning")
                    SaveAttendanceNotificationIfEmpty(attendanceId, msg);
                else
                    SaveAttendanceNotification(attendanceId, msg);

                ScriptManager.RegisterStartupScript(this, GetType(), "warnOk",
                    "executeExample('customPosition','Gönderildi','Uyarı mesajı kaydedildi.');", true);

                LoadAbsentUsersTodayPaged(AbsentPage);
            }
            catch (Exception ex)
            {
                string safe = (ex.Message ?? "").Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "warnErr",
                    $"executeExample('customPositionError','Hata','İşlem başarısız: {safe}');", true);
            }
        }

        private void SaveAttendanceNotificationIfEmpty(int attendanceId, string message)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
UPDATE StudentAttendance
SET Notification = @Notification
WHERE AttendanceID = @ID
  AND (Notification IS NULL OR LTRIM(RTRIM(Notification))='');", conn))
                {
                    cmd.Parameters.Add("@Notification", SqlDbType.NVarChar, 500).Value = (message ?? "").Trim();
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = attendanceId;
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }

        private void SaveAttendanceNotification(int attendanceId, string message)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
UPDATE StudentAttendance
SET Notification = @Notification
WHERE AttendanceID = @ID;", conn))
                {
                    cmd.Parameters.Add("@Notification", SqlDbType.NVarChar, 500).Value = (message ?? "").Trim();
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = attendanceId;
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }

        // ======================================================
        // 3) Kurs bitimine 7 gün kalan üyeler (TOP 5 + COUNT)
        // ======================================================
        private void LoadExpiringMembers7Days()
        {
            DateTime today = DateTime.Now.Date;
            DateTime endLimit = today.AddDays(7);

            DataTable dt = new DataTable();
            int totalCount = 0;
            int notifiedTodayCount = 0;
            int renewedThisWeekCount = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
;WITH x AS
(
    SELECT
        cs.CourseStudentID,
        cs.CourseID,
        u.UserID,
        u.FirstName,
        u.Surname,
        u.Phone,
        u.ProfilePic,
        c.CourseName,
        c.Duration AS PackageName,
        c.CourseDays,
        cs.EnrollmentDate,
        cs.StartDate,
        cs.EndDate,
        cs.CourseDurationTime
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    WHERE cs.CourseStatus = N'Aktif'
      AND cs.EndDate IS NOT NULL
)
SELECT TOP 5 *
FROM x
WHERE CAST(EndDate AS date) >= @Today
  AND CAST(EndDate AS date) <= @EndLimit
ORDER BY CAST(EndDate AS date) ASC, CourseStudentID DESC;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                    cmd.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                using (SqlCommand cmdCount = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents cs
WHERE cs.CourseStatus = N'Aktif'
  AND cs.EndDate IS NOT NULL
  AND CAST(cs.EndDate AS date) >= @Today
  AND CAST(cs.EndDate AS date) <= @EndLimit;", conn))
                {
                    cmdCount.Parameters.Add("@Today", SqlDbType.Date).Value = today;
                    cmdCount.Parameters.Add("@EndLimit", SqlDbType.Date).Value = endLimit;

                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                // Sadece yenileme hatırlatma bildirimi say
                notifiedTodayCount = GetRenewalRemindersSentToday(conn, today);

                // Bu hafta yenilenen üyeler
                DateTime weekStart = today.AddDays(-6);

                using (SqlCommand cmdRenewed = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents
WHERE CourseStatus = N'Aktif'
  AND EnrollmentDate IS NOT NULL
  AND CAST(EnrollmentDate AS date) >= @WeekStart
  AND CAST(EnrollmentDate AS date) <= @Today;", conn))
                {
                    cmdRenewed.Parameters.Add("@WeekStart", SqlDbType.Date).Value = weekStart;
                    cmdRenewed.Parameters.Add("@Today", SqlDbType.Date).Value = today;

                    object o = cmdRenewed.ExecuteScalar();
                    renewedThisWeekCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                conn.Close();
            }

            lblExpiringMembersCount.Text = totalCount.ToString();
            lblExpiringIn7Days.Text = totalCount.ToString();
            lblExpiringNotifiedToday.Text = notifiedTodayCount.ToString();
            lblRenewedThisWeek.Text = renewedThisWeekCount.ToString();

            if (dt.Rows.Count == 0)
            {
                rptExpiringMembersCarousel.DataSource = null;
                rptExpiringMembersCarousel.DataBind();
                pnlExpiringMembersEmpty.Visible = true;
                return;
            }

            pnlExpiringMembersEmpty.Visible = false;

            if (!dt.Columns.Contains("FullName")) dt.Columns.Add("FullName", typeof(string));
            if (!dt.Columns.Contains("PhotoUrl")) dt.Columns.Add("PhotoUrl", typeof(string));
            if (!dt.Columns.Contains("EndDateText")) dt.Columns.Add("EndDateText", typeof(string));
            if (!dt.Columns.Contains("DaysLeft")) dt.Columns.Add("DaysLeft", typeof(int));
            if (!dt.Columns.Contains("TotalLessonCount")) dt.Columns.Add("TotalLessonCount", typeof(int));
            if (!dt.Columns.Contains("RemainingLessonCount")) dt.Columns.Add("RemainingLessonCount", typeof(int));
            if (!dt.Columns.Contains("RenewalBtnText")) dt.Columns.Add("RenewalBtnText", typeof(string));
            if (!dt.Columns.Contains("HasRenewalNotification")) dt.Columns.Add("HasRenewalNotification", typeof(bool));
            if (!dt.Columns.Contains("DetailUrl")) dt.Columns.Add("DetailUrl", typeof(string));

            var remindedTodayMap = GetRenewalReminderMapForToday(
                dt.AsEnumerable()
                  .Select(x => x["CourseStudentID"] == DBNull.Value ? 0 : Convert.ToInt32(x["CourseStudentID"]))
                  .Where(x => x > 0)
                  .Distinct()
                  .ToList()
            );

            foreach (DataRow row in dt.Rows)
            {
                string firstName = row["FirstName"] == DBNull.Value ? "" : row["FirstName"].ToString();
                string surname = row["Surname"] == DBNull.Value ? "" : row["Surname"].ToString();
                row["FullName"] = (firstName + " " + surname).Trim();

                string profilePic = row["ProfilePic"] == DBNull.Value ? "" : row["ProfilePic"].ToString();
                row["PhotoUrl"] = GetAvatarUrl(profilePic);

                DateTime endDate = Convert.ToDateTime(row["EndDate"]);
                int daysLeft = (endDate.Date - today).Days;
                if (daysLeft < 0) daysLeft = 0;

                row["DaysLeft"] = daysLeft;
                row["EndDateText"] = endDate.ToString("dd.MM.yyyy");
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();

                int totalLessons = row["CourseDurationTime"] == DBNull.Value ? 0 : Convert.ToInt32(row["CourseDurationTime"]);
                row["TotalLessonCount"] = totalLessons;

                DateTime enrollDate = row["EnrollmentDate"] == DBNull.Value ? today : Convert.ToDateTime(row["EnrollmentDate"]);
                DateTime countUntil = today.AddDays(-1);

                int passedLessons = CountPassedLessons(
                    enrollDate.Date,
                    countUntil,
                    endDate.Date,
                    row["CourseDays"] == DBNull.Value ? "" : row["CourseDays"].ToString()
                );

                int remainingLessons = totalLessons - passedLessons;
                if (remainingLessons < 0) remainingLessons = 0;
                row["RemainingLessonCount"] = remainingLessons;

                int courseStudentId = row["CourseStudentID"] == DBNull.Value ? 0 : Convert.ToInt32(row["CourseStudentID"]);
                bool remindedToday = remindedTodayMap.Contains(courseStudentId);

                row["HasRenewalNotification"] = remindedToday;
                row["RenewalBtnText"] = remindedToday ? "Hatırlatıldı" : "Hatırlat Gönder";
            }

            rptExpiringMembersCarousel.DataSource = dt;
            rptExpiringMembersCarousel.DataBind();
        }

        private bool HasColumn(string tableName, string columnName)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", conn))
            {
                cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = tableName;
                cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = columnName;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }



        private bool HasColumnSafe(string tableName, string columnName)
        {
            try { return HasColumn(tableName, columnName); }
            catch { return false; }
        }

        private int CurrentUserId
        {
            get
            {
                object o = Session["UserID"];
                if (o == null) return 0;

                int id;
                return int.TryParse(o.ToString(), out id) ? id : 0;
            }
        }

        private HashSet<int> GetRenewalReminderMapForToday(List<int> courseStudentIds)
        {
            var result = new HashSet<int>();
            if (courseStudentIds == null || courseStudentIds.Count == 0) return result;

            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);

            bool hasCourseStudentId = HasColumnSafe("Notifications", "CourseStudentID");
            if (!hasCourseStudentId) return result;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string createdCol = DetectNotificationsCreatedColumn(conn);
                string isDeletedExpr = DetectNotificationsIsDeletedExpr(conn);

                var sql = new StringBuilder();
                sql.Append($@"
SELECT DISTINCT n.CourseStudentID
FROM Notifications n
WHERE ({isDeletedExpr} = 0)
  AND ISNULL(n.NotificationType,'') = @Type
  AND {createdCol} >= @Today
  AND {createdCol} < @Tomorrow
  AND n.CourseStudentID IN (");

                for (int i = 0; i < courseStudentIds.Count; i++)
                {
                    if (i > 0) sql.Append(",");
                    sql.Append("@ID" + i);
                }

                sql.Append(");");

                using (SqlCommand cmd = new SqlCommand(sql.ToString(), conn))
                {
                    cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = "RenewalReminder";
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    for (int i = 0; i < courseStudentIds.Count; i++)
                        cmd.Parameters.Add("@ID" + i, SqlDbType.Int).Value = courseStudentIds[i];

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int csid = r[0] == DBNull.Value ? 0 : Convert.ToInt32(r[0]);
                            if (csid > 0) result.Add(csid);
                        }
                    }
                }

                conn.Close();
            }

            return result;
        }

        private bool HasRenewalReminderSentToday(int courseStudentId)
        {
            if (courseStudentId <= 0) return false;
            if (!HasColumnSafe("Notifications", "CourseStudentID")) return false;

            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string createdCol = DetectNotificationsCreatedColumn(conn);
                string isDeletedExpr = DetectNotificationsIsDeletedExpr(conn);

                string sql = $@"
SELECT COUNT(1)
FROM Notifications n
WHERE ({isDeletedExpr} = 0)
  AND ISNULL(n.NotificationType,'') = @Type
  AND n.CourseStudentID = @CourseStudentID
  AND {createdCol} >= @Today
  AND {createdCol} < @Tomorrow;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = "RenewalReminder";
                    cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    object o = cmd.ExecuteScalar();
                    return (o != null && o != DBNull.Value && Convert.ToInt32(o) > 0);
                }
            }
        }

        private int GetRenewalRemindersSentToday(SqlConnection conn, DateTime today)
        {
            DateTime tomorrow = today.AddDays(1);

            string createdCol = DetectNotificationsCreatedColumn(conn);
            string isDeletedExpr = DetectNotificationsIsDeletedExpr(conn);

            string sql = $@"
SELECT COUNT(1)
FROM Notifications n
WHERE ({isDeletedExpr} = 0)
  AND ISNULL(n.NotificationType,'') = @Type
  AND {createdCol} >= @Today
  AND {createdCol} < @Tomorrow;";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = "RenewalReminder";
                cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        private void SendRenewalReminderNotification(int courseStudentId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string courseName = "";
                string fullName = "";
                DateTime? endDate = null;
                int userId = 0;

                using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    cs.CourseStudentID,
    cs.UserID,
    cs.EndDate,
    c.CourseName,
    (u.FirstName + ' ' + u.Surname) AS FullName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStudentID = @CourseStudentID;", conn))
                {
                    cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                            throw new Exception("Kurs öğrenci kaydı bulunamadı.");

                        userId = r["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(r["UserID"]);
                        courseName = r["CourseName"] == DBNull.Value ? "" : r["CourseName"].ToString();
                        fullName = r["FullName"] == DBNull.Value ? "" : r["FullName"].ToString();
                        endDate = r["EndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["EndDate"]);
                    }
                }

                if (userId <= 0)
                    throw new Exception("Kullanıcı bilgisi bulunamadı.");

                string title = "Kurs yenileme hatırlatması";
                string message = string.IsNullOrWhiteSpace(courseName)
                    ? $"{fullName}, kurs süreniz yakında sona erecek. Yenileme işlemi için bizimle iletişime geçebilirsiniz."
                    : $"{fullName}, {courseName} kursunuzun süresi {(endDate.HasValue ? endDate.Value.ToString("dd.MM.yyyy") + " tarihinde" : "yakında")} sona erecek. Yenileme işlemi için bizimle iletişime geçebilirsiniz.";

                bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
                bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
                bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
                bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
                bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
                bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
                bool hasPriority = HasColumnSafe("Notifications", "Priority");
                bool hasAudience = HasColumnSafe("Notifications", "Audience");
                bool hasChannel = HasColumnSafe("Notifications", "Channel");
                bool hasCourseStudentId = HasColumnSafe("Notifications", "CourseStudentID");

                var cols = new List<string> { "UserID", "Title", "Message", "NotificationType" };
                var vals = new List<string> { "@UserID", "@Title", "@Message", "@NotificationType" };

                if (hasCourseStudentId)
                {
                    cols.Add("CourseStudentID");
                    vals.Add("@CourseStudentID");
                }

                if (hasIsRead)
                {
                    cols.Add("IsRead");
                    vals.Add("0");
                }

                if (hasIsSent)
                {
                    cols.Add("IsSent");
                    vals.Add("1");
                }

                if (hasLastSentAt)
                {
                    cols.Add("LastSentAt");
                    vals.Add("GETDATE()");
                }

                if (hasSendCount)
                {
                    cols.Add("SendCount");
                    vals.Add("1");
                }

                if (hasPriority)
                {
                    cols.Add("Priority");
                    vals.Add("0");
                }

                if (hasAudience)
                {
                    cols.Add("Audience");
                    vals.Add("@Audience");
                }

                if (hasChannel)
                {
                    cols.Add("Channel");
                    vals.Add("@Channel");
                }

                if (hasCreatedAt)
                {
                    cols.Add("CreatedAt");
                    vals.Add("GETDATE()");
                }
                else if (hasCreatedDate)
                {
                    cols.Add("CreatedDate");
                    vals.Add("GETDATE()");
                }

                string sql = $"INSERT INTO Notifications ({string.Join(",", cols)}) VALUES ({string.Join(",", vals)});";

                using (SqlCommand cmdInsert = new SqlCommand(sql, conn))
                {
                    cmdInsert.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    cmdInsert.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                    cmdInsert.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
                    cmdInsert.Parameters.Add("@NotificationType", SqlDbType.NVarChar, 100).Value = "RenewalReminder";

                    if (hasCourseStudentId)
                        cmdInsert.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;

                    if (hasAudience)
                        cmdInsert.Parameters.Add("@Audience", SqlDbType.NVarChar, 50).Value = "dashboard_expiring_members";

                    if (hasChannel)
                        cmdInsert.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = "InApp";

                    cmdInsert.ExecuteNonQuery();
                }

                conn.Close();
            }
        }


        protected void rptExpiringMembersCarousel_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "sendRenewalReminder") return;

            int courseStudentId = 0;
            if (e.CommandArgument == null || !int.TryParse(e.CommandArgument.ToString(), out courseStudentId) || courseStudentId <= 0)
                return;

            try
            {
                bool alreadySentToday = HasRenewalReminderSentToday(courseStudentId);

                if (alreadySentToday)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "renExists",
                        "executeExample('customPositionInfo','Bilgi','Bu üyeye bugün zaten hatırlatma gönderilmiş.');", true);

                    LoadExpiringMembers7Days();
                    LoadRecentNotifications();
                    return;
                }

                SendRenewalReminderNotification(courseStudentId);

                ScriptManager.RegisterStartupScript(this, GetType(), "renOk",
                    "executeExample('customPosition','Gönderildi','Yenileme hatırlatma bildirimi gönderildi.');", true);

                LoadExpiringMembers7Days();
                LoadRecentNotifications();
            }
            catch (Exception ex)
            {
                string safe = (ex.Message ?? "").Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "renErr",
                    $"executeExample('customPositionError','Hata','İşlem başarısız: {safe}');", true);
            }
        }

      

        // =========================
        // Helpers
        // =========================
        private string FormatTry(decimal amount)
        {
            return amount.ToString("N2", new CultureInfo("tr-TR"));
        }

        private string GetAvatarUrl(string profilePic)
        {
            if (string.IsNullOrWhiteSpace(profilePic))
                return "assets/images/users/user-default.png";

            if (profilePic.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                profilePic.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return profilePic;

            return ResolveUrl("~/" + profilePic.TrimStart('/'));
        }

        private int CountPassedLessons(DateTime enrollDate, DateTime todayOrCountUntil, DateTime endDate, string courseDaysStr)
        {
            var courseDays = ParseCourseDays(courseDaysStr);
            if (courseDays.Count == 0) return 0;

            DateTime iterEnd = todayOrCountUntil <= endDate ? todayOrCountUntil : endDate;

            int passed = 0;
            for (DateTime d = enrollDate; d <= iterEnd; d = d.AddDays(1))
            {
                if (courseDays.Contains(d.DayOfWeek))
                    passed++;
            }
            return passed;
        }

        private HashSet<DayOfWeek> ParseCourseDays(string courseDaysStr)
        {
            var set = new HashSet<DayOfWeek>();
            if (string.IsNullOrWhiteSpace(courseDaysStr)) return set;

            var parts = courseDaysStr
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x));

            foreach (var p in parts)
            {
                if (TryParseDayOfWeek(p, out DayOfWeek dow))
                    set.Add(dow);
            }

            return set;
        }

        private bool TryParseDayOfWeek(string dayText, out DayOfWeek dow)
        {
            dow = DayOfWeek.Monday;

            switch (dayText)
            {
                case "Pazartesi": dow = DayOfWeek.Monday; return true;
                case "Salı": dow = DayOfWeek.Tuesday; return true;
                case "Çarşamba": dow = DayOfWeek.Wednesday; return true;
                case "Perşembe": dow = DayOfWeek.Thursday; return true;
                case "Cuma": dow = DayOfWeek.Friday; return true;
                case "Cumartesi": dow = DayOfWeek.Saturday; return true;
                case "Pazar": dow = DayOfWeek.Sunday; return true;
            }

            switch (dayText)
            {
                case "Monday": dow = DayOfWeek.Monday; return true;
                case "Tuesday": dow = DayOfWeek.Tuesday; return true;
                case "Wednesday": dow = DayOfWeek.Wednesday; return true;
                case "Thursday": dow = DayOfWeek.Thursday; return true;
                case "Friday": dow = DayOfWeek.Friday; return true;
                case "Saturday": dow = DayOfWeek.Saturday; return true;
                case "Sunday": dow = DayOfWeek.Sunday; return true;
            }

            return false;
        }

        private string DetectUsersCreatedDateColumn(SqlConnection conn)
        {
            string[] candidates = new[]
            {
                "Created_Date","CreatedDate","CreateDate","CreatedAt","CreatedOn","RegisterDate","RegistrationDate"
            };

            DataTable cols = new DataTable();
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users';", conn))
            {
                using (SqlDataReader r = cmd.ExecuteReader())
                    cols.Load(r);
            }

            var existing = cols.AsEnumerable()
                .Select(x => x.Field<string>("COLUMN_NAME"))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var c in candidates)
                if (existing.Contains(c))
                    return "[" + c + "]";

            return null;
        }
    }
}

