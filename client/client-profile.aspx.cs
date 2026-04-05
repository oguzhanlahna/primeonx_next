// client-profile.aspx.cs (FULL - FIXED)
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next.client
{
    public partial class client_profile1 : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected string performanceDataJson;
        protected string chartDataJson = "{}";
        protected string attendanceDataJson = "[]";
        protected string lessonEventsJson = "[]";
        protected string courseTimeText = "";
        protected string courseLessonTimeText = "";
        protected string popupNotifJsonScript = "null";

        protected void Page_Load(object sender, EventArgs e)
        {
            HandleMarkReadRequest();

            if (!IsPostBack)
            {
                performanceDataJson = "{}";
                chartDataJson = "{}";
                attendanceDataJson = "[]";
                lessonEventsJson = "[]";
                courseTimeText = "";
                courseLessonTimeText = "";
                popupNotifJsonScript = "null";

                string userId = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(userId))
                {
                    hdnUserID.Value = userId;

                    LoadUser(userId);
                    LoadCourseInfo(userId);
                    LoadInstructorProfile(userId);
                    LoadStudentPerformance(userId);
                    LoadHealthStatus(userId);
                    LoadStudentAttendance(userId);
                    LoadLessonEvents(userId);
                    BindPaymentCourseFilter(userId);
                    LoadPayments(userId);
                    CheckPaymentStatus(userId);
                    LoadChartData(userId);
                    PrepareNotificationPopup(userId);
                }
            }
        }

        private void HandleMarkReadRequest()
        {
            string userId = Request.QueryString["id"];
            string markRead = Request.QueryString["markRead"];

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(markRead))
                return;

            if (!int.TryParse(markRead, out int nid) || nid <= 0)
                return;

            try { MarkNotificationRead(userId, nid); } catch { }

            Response.Redirect($"~/client/client-profile.aspx?id={userId}");
        }

        private void PrepareNotificationPopup(string userId)
        {
            try
            {
                var notif = GetLatestUnreadInAppNotification(userId);
                if (notif == null)
                {
                    popupNotifJsonScript = "null";
                    return;
                }

                popupNotifJsonScript = JsonConvert.SerializeObject(notif);
            }
            catch
            {
                popupNotifJsonScript = "null";
            }
        }

        private object GetLatestUnreadInAppNotification(string userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT TOP 1
    NotificationID,
    ISNULL(Title,'') AS Title,
    ISNULL(Message,'') AS Message
FROM Notifications
WHERE UserID = @UserID
  AND ISNULL(IsRead,0) = 0
  AND (
        Channel IS NULL OR LTRIM(RTRIM(Channel)) = ''
        OR LOWER(Channel) LIKE '%inapp%'
      )
ORDER BY CreatedDate DESC, NotificationID DESC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;

                        int id = rd["NotificationID"] == DBNull.Value ? 0 : Convert.ToInt32(rd["NotificationID"]);
                        string title = rd["Title"]?.ToString() ?? "";
                        string message = rd["Message"]?.ToString() ?? "";

                        if (id <= 0) return null;

                        return new { id = id, title = title, message = message };
                    }
                }
            }
        }

        private void MarkNotificationRead(string userId, int notificationId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                bool hasReadAt = HasColumnSafe(conn, "Notifications", "ReadAt");

                string sql = hasReadAt
                    ? @"UPDATE Notifications SET IsRead=1, ReadAt=GETDATE() WHERE NotificationID=@ID AND UserID=@UserID;"
                    : @"UPDATE Notifications SET IsRead=1 WHERE NotificationID=@ID AND UserID=@UserID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", notificationId);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool HasColumnSafe(SqlConnection openConn, string table, string col)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", openConn))
                {
                    cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = table;
                    cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = col;
                    int c = Convert.ToInt32(cmd.ExecuteScalar());
                    return c > 0;
                }
            }
            catch { return false; }
        }

        private bool HasTableSafe(SqlConnection openConn, string table)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME=@T;", openConn))
                {
                    cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = table;
                    int c = Convert.ToInt32(cmd.ExecuteScalar());
                    return c > 0;
                }
            }
            catch { return false; }
        }

        private string GetCoursesTimeSelectSql(SqlConnection openConn)
        {
            if (HasColumnSafe(openConn, "Courses", "SessionStartTime"))
                return "ISNULL(CONVERT(varchar(5), c.SessionStartTime, 108),'') AS CourseTimeText";

            if (HasColumnSafe(openConn, "Courses", "CourseTime"))
                return "ISNULL(CONVERT(varchar(5), c.CourseTime, 108),'') AS CourseTimeText";

            if (HasColumnSafe(openConn, "Courses", "StartTime"))
                return "ISNULL(CONVERT(varchar(5), c.StartTime, 108),'') AS CourseTimeText";

            if (HasColumnSafe(openConn, "Courses", "LessonTime"))
                return "ISNULL(CONVERT(varchar(5), c.LessonTime, 108),'') AS CourseTimeText";

            if (HasColumnSafe(openConn, "Courses", "CourseHour"))
                return "ISNULL(CAST(c.CourseHour as varchar(50)),'') AS CourseTimeText";

            if (HasColumnSafe(openConn, "Courses", "Hour"))
                return "ISNULL(CAST(c.Hour as varchar(50)),'') AS CourseTimeText";

            return "'' AS CourseTimeText";
        }

        private void LoadLessonEvents(string userId)
        {
            var events = new List<LessonEvent>();

            try
            {
                var sched = GetCourseSchedule(userId);
                courseTimeText = sched.UiText;
                courseLessonTimeText = sched.CourseTime.HasValue ? sched.CourseTime.Value.ToString(@"hh\:mm") : "";

                DateTime today = DateTime.Today;
                DateTime start = today.AddDays(-60);
                DateTime end = today.AddDays(30);

                var plannedDates = new List<DateTime>();
                if (sched.Days.Count > 0)
                {
                    for (DateTime d = start; d <= end; d = d.AddDays(1))
                    {
                        if (sched.Days.Contains(d.DayOfWeek))
                            plannedDates.Add(d.Date);
                    }
                }

                var absentSet = new HashSet<DateTime>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string q = @"SELECT AbsentDate FROM StudentAttendance WHERE UserID=@UserID";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                if (rd["AbsentDate"] != DBNull.Value)
                                {
                                    DateTime ad = Convert.ToDateTime(rd["AbsentDate"]).Date;
                                    absentSet.Add(ad);
                                }
                            }
                        }
                    }
                }

                Dictionary<DateTime, LessonEvent> overrides = new Dictionary<DateTime, LessonEvent>();
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        bool hasTable = HasTableSafe(conn, "StudentLessonStatus");
                        if (hasTable)
                        {
                            bool hasTitle = HasColumnSafe(conn, "StudentLessonStatus", "Title");
                            string sql = hasTitle
                                ? @"SELECT LessonDate, Status, ISNULL(Title,'') AS Title FROM StudentLessonStatus WHERE UserID=@UserID"
                                : @"SELECT LessonDate, Status, '' AS Title FROM StudentLessonStatus WHERE UserID=@UserID";

                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                using (SqlDataReader rd = cmd.ExecuteReader())
                                {
                                    while (rd.Read())
                                    {
                                        if (rd["LessonDate"] == DBNull.Value) continue;
                                        DateTime ld = Convert.ToDateTime(rd["LessonDate"]).Date;
                                        string st = (rd["Status"]?.ToString() ?? "").Trim();
                                        string tt = (rd["Title"]?.ToString() ?? "").Trim();

                                        if (string.IsNullOrWhiteSpace(st)) continue;

                                        overrides[ld] = new LessonEvent
                                        {
                                            date = ld.ToString("yyyy-MM-dd"),
                                            status = NormalizeStatus(st),
                                            title = string.IsNullOrWhiteSpace(tt) ? "Ders" : tt
                                        };
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }

                foreach (var d in plannedDates)
                {
                    LessonEvent ev;

                    if (overrides.TryGetValue(d, out ev))
                    {
                    }
                    else if (absentSet.Contains(d))
                    {
                        ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Katılmadı", title = "Ders" };
                    }
                    else
                    {
                        if (d.Date > today.Date)
                        {
                            ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Gelecek", title = "Ders" };
                        }
                        else if (d.Date == today.Date)
                        {
                            if (sched.CourseTime.HasValue)
                            {
                                DateTime dtLesson = d.Date.Add(sched.CourseTime.Value);
                                if (DateTime.Now < dtLesson)
                                    ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Gelecek", title = "Ders" };
                                else
                                    ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Katıldı", title = "Ders" };
                            }
                            else
                            {
                                ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Gelecek", title = "Ders" };
                            }
                        }
                        else
                        {
                            ev = new LessonEvent { date = d.ToString("yyyy-MM-dd"), status = "Katıldı", title = "Ders" };
                        }
                    }

                    events.Add(ev);
                }

                foreach (var kv in overrides)
                {
                    DateTime d = kv.Key.Date;
                    if (d < start.Date || d > end.Date) continue;
                    if (!plannedDates.Contains(d))
                        events.Add(kv.Value);
                }

                var merged = events
                    .GroupBy(x => x.date)
                    .Select(g => PickBest(g.ToList()))
                    .OrderBy(x => x.date)
                    .ToList();

                lessonEventsJson = JsonConvert.SerializeObject(merged);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadLessonEvents Hata: " + ex);
                lessonEventsJson = "[]";
                courseTimeText = "";
                courseLessonTimeText = "";
            }
        }

        private LessonEvent PickBest(List<LessonEvent> list)
        {
            int Rank(string s)
            {
                s = (s ?? "").ToLowerInvariant();
                if (s.Contains("iptal")) return 1;
                if (s == "telafi") return 2;
                if (s == "katılmadı" || s == "katilmadi") return 3;
                if (s == "katıldı" || s == "katildi") return 4;
                if (s == "gelecek") return 5;
                return 9;
            }

            return list.OrderBy(x => Rank(x.status)).First();
        }

        private string NormalizeStatus(string st)
        {
            st = (st ?? "").Trim();
            string low = st.ToLowerInvariant();

            if (low.Contains("iptal")) return "İptal";
            if (low.Contains("telafi")) return "Telafi";
            if (low.Contains("katil") && !low.Contains("ma")) return "Katıldı";
            if (low.Contains("katıl") && !low.Contains("ma")) return "Katıldı";
            if (low.Contains("katilma") || low.Contains("katılma") || low.Contains("absent") || low.Contains("yok")) return "Katılmadı";
            if (low.Contains("katılmad")) return "Katılmadı";
            if (low.Contains("gelecek") || low.Contains("upcoming") || low.Contains("plan")) return "Gelecek";

            return st;
        }

        private CourseSchedule GetCourseSchedule(string userId)
        {
            var sched = new CourseSchedule();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string timeSelect = GetCoursesTimeSelectSql(conn);

                string sql = $@"
SELECT TOP 1
    ISNULL(c.CourseDays,'') AS CourseDays,
    {timeSelect}
FROM CourseStudents cs
INNER JOIN Courses c ON cs.CourseID = c.CourseID
WHERE cs.UserID = @UserID
ORDER BY
    CASE cs.CourseStatus
        WHEN N'Aktif' THEN 1
        WHEN N'Askıda' THEN 2
        WHEN N'Tamamlandı' THEN 3
        WHEN N'Pasif' THEN 4
        ELSE 5
    END,
    ISNULL(cs.Created_Date, GETDATE()) DESC,
    cs.CourseStudentID DESC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            string days = (rd["CourseDays"]?.ToString() ?? "").Trim();
                            string timeText = (rd["CourseTimeText"]?.ToString() ?? "").Trim();

                            sched.Days = ParseCourseDays(days);
                            sched.CourseTime = ParseCourseTime(timeText);
                            sched.UiText = BuildUiText(days, sched.CourseTime);
                        }
                    }
                }
            }

            return sched;
        }

        private HashSet<DayOfWeek> ParseCourseDays(string days)
        {
            var set = new HashSet<DayOfWeek>();
            if (string.IsNullOrWhiteSpace(days)) return set;

            string s = days.ToLowerInvariant();
            s = s.Replace("/", ",").Replace("-", ",").Replace(";", ",");
            var parts = s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var p0 in parts)
            {
                string p = p0.Trim();
                if (string.IsNullOrWhiteSpace(p)) continue;

                if (p.StartsWith("pzt") || (p.StartsWith("pazart") && !p.StartsWith("pazar"))) set.Add(DayOfWeek.Monday);
                else if (p.StartsWith("sal") || p.StartsWith("sali") || p.StartsWith("tue")) set.Add(DayOfWeek.Tuesday);
                else if (p.StartsWith("çar") || p.StartsWith("car") || p.StartsWith("wed")) set.Add(DayOfWeek.Wednesday);
                else if (p.StartsWith("per") || p.StartsWith("thu")) set.Add(DayOfWeek.Thursday);
                else if (p.StartsWith("cum") || p.StartsWith("fri")) set.Add(DayOfWeek.Friday);
                else if (p.StartsWith("cmt") || p.StartsWith("cumart") || p.StartsWith("sat")) set.Add(DayOfWeek.Saturday);
                else if (p.StartsWith("paz") || p.StartsWith("sun")) set.Add(DayOfWeek.Sunday);
                else if (p.StartsWith("mon")) set.Add(DayOfWeek.Monday);
                else if (p.StartsWith("tues")) set.Add(DayOfWeek.Tuesday);
                else if (p.StartsWith("wednes")) set.Add(DayOfWeek.Wednesday);
                else if (p.StartsWith("thurs")) set.Add(DayOfWeek.Thursday);
                else if (p.StartsWith("friday")) set.Add(DayOfWeek.Friday);
                else if (p.StartsWith("satur")) set.Add(DayOfWeek.Saturday);
                else if (p.StartsWith("sunday")) set.Add(DayOfWeek.Sunday);
            }

            return set;
        }

        private TimeSpan? ParseCourseTime(string timeText)
        {
            if (string.IsNullOrWhiteSpace(timeText)) return null;

            string t = timeText.Trim().Replace(".", ":");
            if (TimeSpan.TryParse(t, out var ts)) return ts;

            if (int.TryParse(t, out int n))
            {
                if (n >= 0 && n <= 23) return new TimeSpan(n, 0, 0);
                if (n >= 0 && n <= 2359)
                {
                    int h = n / 100;
                    int m = n % 100;
                    if (h >= 0 && h <= 23 && m >= 0 && m <= 59) return new TimeSpan(h, m, 0);
                }
            }

            return null;
        }

        private string BuildUiText(string courseDaysRaw, TimeSpan? time)
        {
            string d = (courseDaysRaw ?? "").Trim();
            string t = time.HasValue ? time.Value.ToString(@"hh\:mm") : "";
            if (string.IsNullOrWhiteSpace(d) && string.IsNullOrWhiteSpace(t)) return "";
            if (!string.IsNullOrWhiteSpace(d) && !string.IsNullOrWhiteSpace(t)) return $"{d} {t}";
            return string.IsNullOrWhiteSpace(d) ? t : d;
        }

        private class LessonEvent
        {
            public string date { get; set; }
            public string status { get; set; }
            public string title { get; set; }
        }

        private class CourseSchedule
        {
            public HashSet<DayOfWeek> Days { get; set; } = new HashSet<DayOfWeek>();
            public TimeSpan? CourseTime { get; set; }
            public string UiText { get; set; } = "";
        }

        private string FormatDateTR(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            if (DateTime.TryParse(value.ToString(), out DateTime dt))
                return dt.ToString("dd/MM/yyyy");
            return value.ToString();
        }

        private string FormatCourseTime(object value)
        {
            if (value == null || value == DBNull.Value) return string.IsNullOrWhiteSpace(courseTimeText) ? "-" : courseTimeText;

            if (value is TimeSpan ts)
                return ts.ToString(@"hh\:mm");

            if (DateTime.TryParse(value.ToString(), out DateTime dt))
                return dt.ToString("HH:mm");

            if (TimeSpan.TryParse(value.ToString(), out TimeSpan parsedTs))
                return parsedTs.ToString(@"hh\:mm");

            string txt = value.ToString().Trim();
            return string.IsNullOrWhiteSpace(txt) ? (string.IsNullOrWhiteSpace(courseTimeText) ? "-" : courseTimeText) : txt;
        }

        private string GetSelectedPaymentCourseId()
        {
            return ddlPaymentCourseFilter == null || string.IsNullOrWhiteSpace(ddlPaymentCourseFilter.SelectedValue)
                ? ""
                : ddlPaymentCourseFilter.SelectedValue.Trim();
        }

        private string GetSelectedPaymentType()
        {
            return ddlPaymentTypeFilter == null || string.IsNullOrWhiteSpace(ddlPaymentTypeFilter.SelectedValue)
                ? "all"
                : ddlPaymentTypeFilter.SelectedValue.Trim().ToLowerInvariant();
        }

        private void BindPaymentCourseFilter(string userId)
        {
            if (ddlPaymentCourseFilter == null) return;

            string selectedValue = ddlPaymentCourseFilter.SelectedValue;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT DISTINCT
    cs.CourseID,
    c.CourseName
FROM CourseStudents cs
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.UserID = @UserID
ORDER BY c.CourseName;", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    ddlPaymentCourseFilter.Items.Clear();
                    ddlPaymentCourseFilter.Items.Add(new ListItem("Tüm Kurslar", ""));

                    while (rd.Read())
                    {
                        string courseId = rd["CourseID"].ToString();
                        string courseName = (rd["CourseName"]?.ToString() ?? "").Trim();
                        if (string.IsNullOrWhiteSpace(courseName))
                            courseName = "Kurs";

                        ddlPaymentCourseFilter.Items.Add(new ListItem(courseName, courseId));
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(selectedValue) && ddlPaymentCourseFilter.Items.FindByValue(selectedValue) != null)
                ddlPaymentCourseFilter.SelectedValue = selectedValue;
        }

        private void LoadLastPaymentSummary(string userId, string courseIdFilter = "")
        {
            lblLastPaymentAmount.Text = "-";
            lblLastPaymentDate.Text = "-";
            lblLastPaymentCourse.Text = "-";
            lblLastPaymentMethod.Text = "-";
            lblLastPaymentNote.Text = "-";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    c.CourseName,
    ph.PaidAmount,
    ph.PaymentDate,
    ISNULL(NULLIF(LTRIM(RTRIM(ph.PaymentMethod)),''), '-') AS PaymentMethod,
    ISNULL(NULLIF(LTRIM(RTRIM(ph.PaymentNotification)),''), '-') AS PaymentNotification
FROM CoursePaymentHistory ph
INNER JOIN CourseStudents cs ON ph.CourseStudentID = cs.CourseStudentID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.UserID = @UserID
  AND (@CourseID = '' OR CAST(cs.CourseID AS varchar(20)) = @CourseID)
ORDER BY ISNULL(ph.PaymentDate, cs.Created_Date) DESC, ph.PaymentHistoryID DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@CourseID", courseIdFilter ?? "");

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return;

                    decimal paidAmount = rd["PaidAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(rd["PaidAmount"]);
                    lblLastPaymentAmount.Text = string.Format("{0:N2} ₺", paidAmount);
                    lblLastPaymentDate.Text = FormatDateTR(rd["PaymentDate"]);
                    lblLastPaymentCourse.Text = rd["CourseName"] == DBNull.Value ? "-" : rd["CourseName"].ToString();
                    lblLastPaymentMethod.Text = rd["PaymentMethod"] == DBNull.Value ? "-" : rd["PaymentMethod"].ToString();
                    lblLastPaymentNote.Text = rd["PaymentNotification"] == DBNull.Value ? "-" : rd["PaymentNotification"].ToString();
                }
            }
        }

        protected string GetCourseStatusText(object value)
        {
            string text = (value == null || value == DBNull.Value) ? "-" : value.ToString().Trim();
            string low = text.ToLowerInvariant();

            if (low == "pasif" || low == "tamamlandı" || low == "tamamlandi")
                return "Kurs Tamamlandı";

            if (string.IsNullOrWhiteSpace(text))
                return "-";

            return text;
        }

        protected string GetCourseStatusBadgeCss(object value)
        {
            string text = (GetCourseStatusText(value) ?? "").ToLowerInvariant();

            if (text.Contains("aktif")) return "badge rounded-pill bg-success payment-badge";
            if (text.Contains("askıda") || text.Contains("askida")) return "badge rounded-pill bg-warning text-dark payment-badge";
            if (text.Contains("tamamlandı") || text.Contains("tamamlandi")) return "badge rounded-pill bg-secondary payment-badge";
            return "badge rounded-pill bg-light text-dark payment-badge";
        }

        protected string GetPaymentMethodText(object methodObj)
        {
            string method = (methodObj == null || methodObj == DBNull.Value) ? "-" : methodObj.ToString().Trim();
            if (string.IsNullOrWhiteSpace(method) || method == "-") return "-";

            string low = method.ToLowerInvariant();
            if (low.Contains("refund")) return "İade";
            return method;
        }

        protected string GetPaymentMethodBadgeCss(object methodObj)
        {
            string low = ((methodObj == null || methodObj == DBNull.Value) ? "" : methodObj.ToString().Trim().ToLowerInvariant());
            if (string.IsNullOrWhiteSpace(low) || low == "-") return "badge rounded-pill bg-light text-dark payment-badge";
            if (low.Contains("refund")) return "badge rounded-pill bg-danger payment-badge";
            if (low.Contains("cash") || low.Contains("nakit")) return "badge rounded-pill bg-warning text-dark payment-badge";
            if (low.Contains("card") || low.Contains("kredi") || low.Contains("debit") || low.Contains("pos")) return "badge rounded-pill bg-primary payment-badge";
            if (low.Contains("eft") || low.Contains("havale") || low.Contains("transfer") || low.Contains("iban")) return "badge rounded-pill bg-info text-dark payment-badge";
            return "badge rounded-pill bg-warning text-dark payment-badge";
        }

        protected string GetPaymentNotificationText(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            string methodLow = paymentMethodObj == null || paymentMethodObj == DBNull.Value ? "" : paymentMethodObj.ToString().Trim().ToLowerInvariant();
            if (methodLow.Contains("refund")) return "İADE";

            decimal remaining = 0m;
            decimal.TryParse((remainingAmountObj == null || remainingAmountObj == DBNull.Value ? "0" : remainingAmountObj.ToString()), out remaining);

            int paymentStatus = 0;
            int.TryParse(paymentStatusObj == null || paymentStatusObj == DBNull.Value ? "0" : paymentStatusObj.ToString(), out paymentStatus);

            string text = notificationObj == null || notificationObj == DBNull.Value ? "" : notificationObj.ToString().Trim();
            string low = text.ToLowerInvariant();

            if (remaining <= 0 || paymentStatus == 2 || low.Contains("tamam") || low.Contains("ödendi") || low.Contains("odendi") || low.Contains("başar") || low.Contains("basar"))
                return "ÖDENDİ";

            if (low.Contains("bekli") || paymentStatus == 1)
                return "BEKLİYOR";

            if (low.Contains("kısmi") || low.Contains("kismi") || remaining > 0)
                return "DEVAM EDİYOR";

            return string.IsNullOrWhiteSpace(text) ? "-" : text.ToUpperInvariant();
        }

        protected string GetPaymentNotificationBadgeCss(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            string text = GetPaymentNotificationText(notificationObj, remainingAmountObj, paymentStatusObj, paymentMethodObj);
            if (text == "ÖDENDİ") return "badge rounded-pill bg-success payment-badge";
            if (text == "İADE") return "badge rounded-pill bg-danger payment-badge";
            if (text == "BEKLİYOR") return "badge rounded-pill bg-warning text-dark payment-badge";
            if (text == "DEVAM EDİYOR") return "badge rounded-pill bg-info text-dark payment-badge";
            return "badge rounded-pill bg-light text-dark payment-badge";
        }

        protected void ddlPaymentCourseFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdnActiveTab.Value = "#payments";
            string userId = hdnUserID.Value;
            if (string.IsNullOrWhiteSpace(userId)) return;

            LoadPayments(userId);
            CheckPaymentStatus(userId);
        }

        protected void ddlPaymentTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdnActiveTab.Value = "#payments";
            string userId = hdnUserID.Value;
            if (string.IsNullOrWhiteSpace(userId)) return;

            LoadPayments(userId);
        }

        private void LoadChartData(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"SELECT Freestyle, Backstroke, Breaststroke, Butterfly, 
                             Speed, Technique, Sprint, Endurance, BreathControl, Turns, 
                             MaxDistance, AvgDistance
                             FROM StudentPerformance 
                             WHERE UserID=@UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                var data = new
                                {
                                    Freestyle = rd["Freestyle"].ToString(),
                                    Backstroke = rd["Backstroke"].ToString(),
                                    Breaststroke = rd["Breaststroke"].ToString(),
                                    Butterfly = rd["Butterfly"].ToString(),
                                    Speed = rd["Speed"].ToString(),
                                    Technique = rd["Technique"].ToString(),
                                    Sprint = rd["Sprint"].ToString(),
                                    Endurance = rd["Endurance"].ToString(),
                                    BreathControl = rd["BreathControl"].ToString(),
                                    Turns = rd["Turns"].ToString(),
                                    MaxDistance = rd["MaxDistance"].ToString(),
                                    AvgDistance = rd["AvgDistance"].ToString()
                                };

                                chartDataJson = JsonConvert.SerializeObject(data);
                            }
                            else
                            {
                                chartDataJson = "{}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadChartData Hata: " + ex.Message);
                chartDataJson = "{}";
            }
        }

        private void CheckPaymentStatus(string userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT
    SUM(
        CASE
            WHEN cs.CourseStatus IN (N'Aktif', N'Askıda')
            THEN CASE
                    WHEN cp.RemainingAmount IS NOT NULL THEN cp.RemainingAmount
                    ELSE ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)
                 END
            ELSE 0
        END
    ) AS TotalRemaining
FROM CourseStudents cs
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.UserID = @UserID;", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                decimal remaining = (result == null || result == DBNull.Value) ? 0m : Convert.ToDecimal(result);

                if (remaining > 0)
                {
                    divPaymentAlertDanger.Visible = true;
                    lblPaymentAlertDanger.Text = $"<strong>BİLDİRİM!</strong> Aktif kayıtların için toplam {remaining:N2} ₺ kalan ödemeniz mevcuttur. Ödemenizi lütfen yapınız.";
                    divPaymentAlertSuccess.Visible = false;
                }
                else
                {
                    divPaymentAlertSuccess.Visible = true;
                    lblPaymentAlertSuccess.Text = "<strong>Harika!</strong> Aktif kayıtların için bekleyen ödeme görünmüyor.";
                    divPaymentAlertDanger.Visible = false;
                }
            }
        }

        private void LoadPayments(string userId)
        {
            string courseIdFilter = GetSelectedPaymentCourseId();
            string typeFilter = GetSelectedPaymentType();

            LoadLastPaymentSummary(userId, courseIdFilter);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
;WITH SummaryRows AS
(
    SELECT
        cs.CourseStudentID,
        cs.CourseID,
        c.CourseName,
        cs.CourseStatus,
        CAST(0 AS int) AS SortOrder,
        N'Özet' AS RecordTypeText,
        ISNULL(cp.CourseFee, 0) AS CourseFee,
        ISNULL(cp.PaidAmount, 0) AS PaidAmount,
        CASE
            WHEN cp.RemainingAmount IS NOT NULL THEN cp.RemainingAmount
            ELSE ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)
        END AS RemainingAmount,
        cp.PaymentDate,
        ISNULL(NULLIF(LTRIM(RTRIM(cp.PaymentMethod)), ''), '-') AS PaymentMethod,
        ISNULL(NULLIF(LTRIM(RTRIM(cp.PaymentNotification)), ''), '-') AS PaymentNotification,
        ISNULL(cp.PaymentStatus, 0) AS PaymentStatus
    FROM CourseStudents cs
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    WHERE cs.UserID = @UserID
),
PaymentRows AS
(
    SELECT
        cs.CourseStudentID,
        cs.CourseID,
        c.CourseName,
        cs.CourseStatus,
        CAST(1 AS int) AS SortOrder,
        N'Ödeme' AS RecordTypeText,
        ISNULL(cp.CourseFee, 0) AS CourseFee,
        ISNULL(ph.PaidAmount, 0) AS PaidAmount,
        CASE
            WHEN cp.RemainingAmount IS NOT NULL THEN cp.RemainingAmount
            ELSE ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)
        END AS RemainingAmount,
        ph.PaymentDate,
        ISNULL(NULLIF(LTRIM(RTRIM(ph.PaymentMethod)), ''), '-') AS PaymentMethod,
        ISNULL(NULLIF(LTRIM(RTRIM(ph.PaymentNotification)), ''), '-') AS PaymentNotification,
        ISNULL(cp.PaymentStatus, 0) AS PaymentStatus
    FROM CoursePaymentHistory ph
    INNER JOIN CourseStudents cs ON ph.CourseStudentID = cs.CourseStudentID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
    WHERE cs.UserID = @UserID
),
AllRows AS
(
    SELECT * FROM SummaryRows
    UNION ALL
    SELECT * FROM PaymentRows
)
SELECT
    CourseStudentID,
    CourseID,
    CourseName,
    CourseStatus,
    RecordTypeText,
    CourseFee,
    PaidAmount,
    RemainingAmount,
    ISNULL(CONVERT(varchar(10), PaymentDate, 103), '-') AS PaymentDateText,
    PaymentMethod,
    PaymentNotification,
    PaymentStatus,
    SortOrder
FROM AllRows
WHERE (@CourseID = '' OR CAST(CourseID AS varchar(20)) = @CourseID)
  AND (
        @TypeFilter = 'all'
        OR (@TypeFilter = 'payment' AND SortOrder = 1)
        OR (@TypeFilter = 'summary' AND SortOrder = 0)
      )
ORDER BY CourseName, CourseStudentID DESC, SortOrder, ISNULL(PaymentDate, '19000101') DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@CourseID", courseIdFilter ?? "");
                cmd.Parameters.AddWithValue("@TypeFilter", typeFilter ?? "all");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPayments.DataSource = dt;
                gvPayments.DataBind();
            }
        }

        private void LoadStudentAttendance(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"SELECT AttendanceID, AbsentDate 
                             FROM StudentAttendance
                             WHERE UserID = @UserID
                             ORDER BY AbsentDate ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            var list = new List<object>();

                            while (rd.Read())
                            {
                                list.Add(new
                                {
                                    title = "Derse Katılmadı",
                                    date = Convert.ToDateTime(rd["AbsentDate"]).ToString("yyyy-MM-dd"),
                                    status = "Katılmadı"
                                });
                            }

                            attendanceDataJson = JsonConvert.SerializeObject(list);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadStudentAttendance Hata: " + ex.Message);
                attendanceDataJson = "[]";
            }
        }

        private void LoadStudentPerformance(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"SELECT Freestyle, Backstroke, Breaststroke, Butterfly, 
                                     Speed, Technique, Sprint, Endurance, BreathControl, Turns, 
                                     MaxDistance, AvgDistance
                                     FROM StudentPerformance 
                                     WHERE UserID=@UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                var data = new
                                {
                                    Freestyle = rd["Freestyle"].ToString(),
                                    Backstroke = rd["Backstroke"].ToString(),
                                    Breaststroke = rd["Breaststroke"].ToString(),
                                    Butterfly = rd["Butterfly"].ToString(),
                                    Speed = rd["Speed"].ToString(),
                                    Technique = rd["Technique"].ToString(),
                                    Sprint = rd["Sprint"].ToString(),
                                    Endurance = rd["Endurance"].ToString(),
                                    BreathControl = rd["BreathControl"].ToString(),
                                    Turns = rd["Turns"].ToString(),
                                    MaxDistance = rd["MaxDistance"].ToString(),
                                    AvgDistance = rd["AvgDistance"].ToString()
                                };

                                performanceDataJson = JsonConvert.SerializeObject(data);
                            }
                            else
                            {
                                performanceDataJson = "{}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadStudentPerformance Hata: " + ex.Message);
                performanceDataJson = "{}";
            }
        }

        private void LoadHealthStatus(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
SELECT TOP 1
    ISNULL(NULLIF(LTRIM(RTRIM(HealthStatus)), ''), '') AS HealthStatus,
    ISNULL(NULLIF(LTRIM(RTRIM(Allergy)), ''), '')      AS Allergy
FROM StudentHealth
WHERE UserID = @UserID
ORDER BY CreatedAt DESC;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                string health = rd["HealthStatus"]?.ToString()?.Trim() ?? "";
                                string allergy = rd["Allergy"]?.ToString()?.Trim() ?? "";

                                if (string.IsNullOrWhiteSpace(health))
                                {
                                    divHealthStatus.Attributes["class"] = "alert alert-outline-warning";
                                    divHealthStatus.InnerHtml = "<b>Sağlık:</b> Girilmemiş.";
                                }
                                else
                                {
                                    divHealthStatus.Attributes["class"] = "alert alert-outline-success";
                                    divHealthStatus.InnerHtml = "<b>Sağlık:</b> " + HttpUtility.HtmlEncode(health);
                                }

                                if (string.IsNullOrWhiteSpace(allergy))
                                {
                                    divAllergyStatus.Attributes["class"] = "alert alert-outline-warning mt-2";
                                    divAllergyStatus.InnerHtml = "<b>Alerji:</b> Girilmemiş.";
                                }
                                else
                                {
                                    divAllergyStatus.Attributes["class"] = "alert alert-outline-info mt-2";
                                    divAllergyStatus.InnerHtml = "<b>Alerji:</b> " + HttpUtility.HtmlEncode(allergy);
                                }
                            }
                            else
                            {
                                divHealthStatus.Attributes["class"] = "alert alert-outline-warning";
                                divHealthStatus.InnerHtml = "<b>Sağlık:</b> Kayıt bulunamadı.";

                                divAllergyStatus.Attributes["class"] = "alert alert-outline-warning mt-2";
                                divAllergyStatus.InnerHtml = "<b>Alerji:</b> Kayıt bulunamadı.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                divHealthStatus.Attributes["class"] = "alert alert-outline-danger";
                divHealthStatus.InnerHtml = "Sağlık durumu yüklenemedi.";

                divAllergyStatus.Attributes["class"] = "alert alert-outline-danger mt-2";
                divAllergyStatus.InnerHtml = "Alerji bilgisi yüklenemedi.";

                System.Diagnostics.Debug.WriteLine("LoadHealthStatus Hata: " + ex.ToString());
            }
        }

        private void LoadInstructorProfile(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
SELECT TOP 1
    u.FirstName,
    u.Surname,
    u.Birthdate,
    u.ProfilePic,
    u.Phone,
    u.Email
FROM CourseStudents cs
INNER JOIN Courses c ON cs.CourseID = c.CourseID
INNER JOIN Users u ON c.UserID = u.UserID
WHERE cs.UserID = @UserID
ORDER BY
    CASE cs.CourseStatus
        WHEN N'Aktif' THEN 1
        WHEN N'Askıda' THEN 2
        WHEN N'Tamamlandı' THEN 3
        WHEN N'Pasif' THEN 4
        ELSE 5
    END,
    ISNULL(cs.Created_Date, GETDATE()) DESC,
    cs.CourseStudentID DESC;";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            litFullName.Text = dr["FirstName"].ToString() + " " + dr["Surname"].ToString();

                            litPhone.Text = dr["Phone"] == DBNull.Value || string.IsNullOrWhiteSpace(dr["Phone"].ToString())
                                ? "-"
                                : dr["Phone"].ToString();

                            litEmail.Text = dr["Email"] == DBNull.Value || string.IsNullOrWhiteSpace(dr["Email"].ToString())
                                ? "-"
                                : dr["Email"].ToString();

                            if (DateTime.TryParse(dr["Birthdate"].ToString(), out DateTime birthdate))
                                litBirthdate.Text = birthdate.ToString("dd/MM/yyyy");
                            else
                                litBirthdate.Text = "-";

                            string profilePic = dr["ProfilePic"].ToString();

                            if (!string.IsNullOrWhiteSpace(profilePic))
                            {
                                imgProfile.Visible = true;
                                imgProfile.Src = profilePic;
                                spanNoPhoto.Visible = false;
                            }
                            else
                            {
                                imgProfile.Visible = false;
                                spanNoPhoto.Visible = true;
                            }
                        }
                        else
                        {
                            litFullName.Text = "-";
                            litPhone.Text = "-";
                            litEmail.Text = "-";
                            litBirthdate.Text = "-";
                            imgProfile.Visible = false;
                            spanNoPhoto.Visible = true;
                        }
                    }
                }
            }
            catch
            {
                litFullName.Text = "-";
                litPhone.Text = "-";
                litEmail.Text = "-";
                litBirthdate.Text = "-";
                imgProfile.Visible = false;
                spanNoPhoto.Visible = true;
            }
        }

        private void LoadCourseInfo(string userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string timeSelect = GetCoursesTimeSelectSql(conn);

                    string sql = $@"
SELECT TOP 1
    ISNULL(c.CourseName,'') AS CourseName,
    ISNULL(c.CourseDays,'') AS CourseDays,
    {timeSelect},
    ISNULL(u.FirstName + ' ' + u.Surname, '-') AS InstructorName
FROM CourseStudents cs
INNER JOIN Courses c ON cs.CourseID = c.CourseID
LEFT JOIN Users u ON c.UserID = u.UserID
WHERE cs.UserID = @UserID
ORDER BY
    CASE cs.CourseStatus
        WHEN N'Aktif' THEN 1
        WHEN N'Askıda' THEN 2
        WHEN N'Tamamlandı' THEN 3
        WHEN N'Pasif' THEN 4
        ELSE 5
    END,
    ISNULL(cs.Created_Date, GETDATE()) DESC,
    cs.CourseStudentID DESC;";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string courseName = (dr["CourseName"]?.ToString() ?? "").Trim();
                            string courseDays = (dr["CourseDays"]?.ToString() ?? "").Trim();
                            string courseTimeDb = (dr["CourseTimeText"]?.ToString() ?? "").Trim();
                            string instructorName = (dr["InstructorName"]?.ToString() ?? "").Trim();

                            TimeSpan? parsedTime = ParseCourseTime(courseTimeDb);
                            string finalCourseTime = parsedTime.HasValue
                                ? parsedTime.Value.ToString(@"hh\:mm")
                                : (string.IsNullOrWhiteSpace(courseTimeDb) ? "-" : courseTimeDb);

                            litCourseName.Text = string.IsNullOrWhiteSpace(courseName) ? "-" : courseName;
                            litCourseDays.Text = string.IsNullOrWhiteSpace(courseDays) ? "-" : courseDays;
                            litCourseTime.Text = finalCourseTime;
                            litInstructor.Text = string.IsNullOrWhiteSpace(instructorName) ? "-" : instructorName;

                            if (string.IsNullOrWhiteSpace(lblRoles.Text) || lblRoles.Text.Trim().Equals("Student", StringComparison.OrdinalIgnoreCase) || lblRoles.Text.Trim().Equals("Öğrenci", StringComparison.OrdinalIgnoreCase))
                                lblRoles.Text = "Öğrenci";
                        }
                        else
                        {
                            litCourseName.Text = "Atanmış kurs bulunmuyor";
                            litCourseDays.Text = "-";
                            litCourseTime.Text = "-";
                            litInstructor.Text = "-";

                            if (string.IsNullOrWhiteSpace(lblRoles.Text))
                                lblRoles.Text = "Öğrenci";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litCourseName.Text = "Hata!";
                litCourseDays.Text = "-";
                litCourseTime.Text = "-";
                litInstructor.Text = "-";

                if (string.IsNullOrWhiteSpace(lblRoles.Text))
                    lblRoles.Text = "Öğrenci";

                System.Diagnostics.Debug.WriteLine("LoadCourseInfo Hata: " + ex.ToString());
            }
        }

        private void LoadUser(string userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM users WHERE userID=@userID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userID", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblFullName.Text = reader["firstname"] + " " + reader["surname"];
                            lblRoles.Text = reader["roles"].ToString();
                            lblPhone.Text = reader["phone"].ToString();
                            lblEmail.Text = reader["email"].ToString();

                            if (DateTime.TryParse(reader["birthdate"].ToString(), out DateTime dt))
                                lblWeb.Text = dt.ToString("dd/MM/yyyy");
                            else
                                lblWeb.Text = "-";

                            lnkFacebook.NavigateUrl = reader["SocialFacebook"].ToString();
                            lnkTwitter.NavigateUrl = reader["SocialInstagram"].ToString();
                            lnkLinkedIn.NavigateUrl = reader["SocialLinkedIn"].ToString();
                            lnkInstagram.NavigateUrl = reader["SocialInstagram"].ToString();

                            txtFirstName.Text = reader["firstname"].ToString();
                            txtSurname.Text = reader["surname"].ToString();
                            txtEmail.Text = reader["email"].ToString();
                            txtPhone.Text = reader["phone"].ToString().StartsWith("+90")
                                ? reader["phone"].ToString().Substring(3)
                                : reader["phone"].ToString();

                            txtAddress.Text = reader["Address"].ToString();
                            txtCityCountry.Text = reader["CityCountry"].ToString();
                            SocialFacebook.Text = reader["SocialFacebook"].ToString();
                            txtSocialInstagram.Text = reader["SocialInstagram"].ToString();
                            txtSocialLinkedIn.Text = reader["SocialLinkedIn"].ToString();
                            txtSocialWeb.Text = reader["SocialWeb"].ToString();

                            string avatar = reader["ProfilePic"].ToString();
                            if (!string.IsNullOrEmpty(avatar))
                            {
                                imgAvatar.ImageUrl = avatar;
                                imgAvatar.Visible = true;
                                spnDefaultAvatar.Visible = false;
                            }
                            else
                            {
                                imgAvatar.Visible = false;
                                spnDefaultAvatar.Visible = true;
                            }

                            txtFirstName.ReadOnly = true;
                            txtSurname.ReadOnly = true;
                            txtEmail.ReadOnly = true;
                            txtPhone.ReadOnly = true;
                            txtFirstName.Attributes["readonly"] = "readonly";
                            txtSurname.Attributes["readonly"] = "readonly";
                            txtEmail.Attributes["readonly"] = "readonly";
                            txtPhone.Attributes["readonly"] = "readonly";
                        }
                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            hdnActiveTab.Value = "#Settings";
            string userId = hdnUserID.Value;
            string picPath = imgAvatar.ImageUrl;

            if (fuAvatar.HasFile)
            {
                try
                {
                    using (var client = new HttpClient())
                    using (var content = new MultipartFormDataContent())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer Gm6C-zYmTqGrg3qDeocJmvnQRzstYFQ9N-aC1wV3");

                        var streamContent = new StreamContent(fuAvatar.PostedFile.InputStream);
                        streamContent.Headers.ContentType = new MediaTypeHeaderValue(fuAvatar.PostedFile.ContentType);
                        content.Add(streamContent, "file", fuAvatar.FileName);

                        string url = "https://api.cloudflare.com/client/v4/accounts/9ed42d82f7664bef5d47fe1f3058d98b/images/v1";
                        var response = client.PostAsync(url, content).Result;
                        var jsonString = response.Content.ReadAsStringAsync().Result;
                        var json = JObject.Parse(jsonString);

                        if ((bool)json["success"])
                        {
                            if (json["result"]["variants"] != null && json["result"]["variants"].HasValues)
                                picPath = json["result"]["variants"][0].ToString();
                            else if (json["result"]["id"] != null)
                                picPath = $"https://imagedelivery.net/JkYbR4Ytx76V72J4adx4DA/{json["result"]["id"]}/public";
                        }
                        else
                        {
                            ShowError("Resim yükleme başarısız! Detay loga bakın.");
                            System.Diagnostics.Debug.WriteLine(json.ToString());
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Fotoğraf yükleme sırasında bir hata oluştu: " + ex.Message);
                    return;
                }
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"
                        UPDATE users SET 
                            ProfilePic=@ProfilePic,
                            Address=@Address,
                            CityCountry=@CityCountry, 
                            SocialFacebook=@SocialFacebook,
                            SocialInstagram=@SocialInstagram,
                            SocialLinkedIn=@SocialLinkedIn,
                            SocialWeb=@SocialWeb
                        WHERE userID=@userID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProfilePic", picPath);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@CityCountry", txtCityCountry.Text);
                        cmd.Parameters.AddWithValue("@SocialFacebook", SocialFacebook.Text);
                        cmd.Parameters.AddWithValue("@SocialInstagram", txtSocialInstagram.Text);
                        cmd.Parameters.AddWithValue("@SocialLinkedIn", txtSocialLinkedIn.Text);
                        cmd.Parameters.AddWithValue("@SocialWeb", txtSocialWeb.Text);
                        cmd.Parameters.AddWithValue("@userID", userId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadUser(userId);
                LoadCourseInfo(userId);
                LoadInstructorProfile(userId);
                LoadLessonEvents(userId);
                BindPaymentCourseFilter(userId);
                LoadPayments(userId);

                imgAvatar.Visible = !string.IsNullOrEmpty(picPath);
                spnDefaultAvatar.Visible = string.IsNullOrEmpty(picPath);

                ShowSuccess("Profil başarıyla güncellendi!");
            }
            catch (Exception ex)
            {
                ShowError("Profil güncellenirken hata oluştu: " + ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }

        private void ShowSuccess(string message)
        {
            string script = $@"Swal.fire({{position:'top-end',icon:'success',title:'{message}',showConfirmButton:true}});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "success", script, true);
        }

        private void ShowError(string message)
        {
            string script = $@"Swal.fire({{position:'top-end',icon:'error',title:'{message}',showConfirmButton:true}});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "error", script, true);
        }
    }
}