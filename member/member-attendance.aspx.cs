using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class member_attendance : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private const int PAGE_SIZE = 20;

        private int PageIndex
        {
            get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
            set { ViewState["PageIndex"] = value < 0 ? 0 : value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_attendance.view");

            if (!IsPostBack)
            {
                PageIndex = 0;

                DateTime today = DateTime.Now.Date;
                txtFrom.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
                txtTo.Text = today.ToString("yyyy-MM-dd");

                LoadCoursesDropdown();
                BindList(PageIndex);
                ApplyAttendancePermissions();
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

        private void ApplyAttendancePermissions()
        {
            bool canSendNotification = CanSendNotification();
            bool canSendMail = CanSendMail();

            btnSendAll.Visible = canSendNotification;
            pnlReadOnlyInfo.Visible = !canSendNotification && !canSendMail;
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            BindList(PageIndex);
            ApplyAttendancePermissions();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlCourse.SelectedIndex = 0;

            DateTime today = DateTime.Now.Date;
            txtFrom.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
            txtTo.Text = today.ToString("yyyy-MM-dd");

            PageIndex = 0;
            BindList(PageIndex);
            ApplyAttendancePermissions();
        }

        protected void lnkPrev_Click(object sender, EventArgs e)
        {
            PageIndex = Math.Max(0, PageIndex - 1);
            BindList(PageIndex);
            ApplyAttendancePermissions();
        }

        protected void lnkNext_Click(object sender, EventArgs e)
        {
            PageIndex = PageIndex + 1;
            BindList(PageIndex);
            ApplyAttendancePermissions();
        }

        private void LoadCoursesDropdown()
        {
            ddlCourse.Items.Clear();
            ddlCourse.Items.Add(new ListItem("Tümü", "0"));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
SELECT CourseID, CourseName
FROM Courses
ORDER BY CourseName;", conn))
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

        private bool CourseHasSessionStartTimeColumn()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Courses' AND COLUMN_NAME = 'SessionStartTime';", conn))
            {
                conn.Open();
                int c = Convert.ToInt32(cmd.ExecuteScalar());
                return c > 0;
            }
        }

        private TimeSpan GetCourseStartTime(int courseId)
        {
            try
            {
                if (!CourseHasSessionStartTimeColumn())
                    return TimeSpan.Zero;

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT SessionStartTime FROM Courses WHERE CourseID=@ID;", conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseId;
                    conn.Open();
                    object o = cmd.ExecuteScalar();
                    if (o == null || o == DBNull.Value) return TimeSpan.Zero;

                    if (o is TimeSpan ts) return ts;
                    if (TimeSpan.TryParse(o.ToString(), out ts)) return ts;

                    return TimeSpan.Zero;
                }
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }

        private DayOfWeek ConvertTurkishDayToDayOfWeek(string turkishDay)
        {
            turkishDay = (turkishDay ?? "").Trim();
            switch (turkishDay)
            {
                case "Pazartesi": return DayOfWeek.Monday;
                case "Salı": return DayOfWeek.Tuesday;
                case "Çarşamba": return DayOfWeek.Wednesday;
                case "Perşembe": return DayOfWeek.Thursday;
                case "Cuma": return DayOfWeek.Friday;
                case "Cumartesi": return DayOfWeek.Saturday;
                case "Pazar": return DayOfWeek.Sunday;
                default: throw new ArgumentException("Geçersiz gün: " + turkishDay);
            }
        }

        private List<DayOfWeek> ParseCourseDaysToDayOfWeekList(string courseDaysStr)
        {
            List<DayOfWeek> list = new List<DayOfWeek>();
            if (string.IsNullOrWhiteSpace(courseDaysStr)) return list;

            List<string> parts = courseDaysStr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                              .Select(x => x.Trim())
                                              .Where(x => !string.IsNullOrWhiteSpace(x))
                                              .ToList();

            foreach (string p in parts)
            {
                if (Enum.TryParse(p, true, out DayOfWeek dow))
                {
                    if (!list.Contains(dow)) list.Add(dow);
                    continue;
                }

                try
                {
                    dow = ConvertTurkishDayToDayOfWeek(p);
                    if (!list.Contains(dow)) list.Add(dow);
                }
                catch { }
            }

            return list;
        }

        private Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> GetCourseSessionOverrides(int courseId, DateTime start, DateTime end)
        {
            Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> dict = new Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)>();
            if (end < start) return dict;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT SessionDate, IsCancelled, SessionType
FROM CourseSessions
WHERE CourseID=@CourseID
  AND SessionDate BETWEEN @S AND @E;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@S", SqlDbType.Date).Value = start.Date;
                cmd.Parameters.Add("@E", SqlDbType.Date).Value = end.Date;

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        DateTime d = Convert.ToDateTime(rd["SessionDate"]).Date;
                        bool isCancelled = rd["IsCancelled"] != DBNull.Value && Convert.ToBoolean(rd["IsCancelled"]);
                        byte stype = rd["SessionType"] != DBNull.Value ? Convert.ToByte(rd["SessionType"]) : (byte)0;
                        bool isMakeup = stype == 1;
                        dict[d] = (isCancelled, isMakeup);
                    }
                }
            }

            return dict;
        }

        private bool IsSessionScheduled(int courseId, DateTime date, List<DayOfWeek> courseDays, Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> sessionMap)
        {
            bool normal = (courseDays == null || courseDays.Count == 0) ? true : courseDays.Contains(date.DayOfWeek);

            bool isMakeup = false;
            bool isCancelled = false;
            if (sessionMap != null && sessionMap.TryGetValue(date.Date, out var ov))
            {
                isCancelled = ov.IsCancelled;
                isMakeup = ov.IsMakeup;
            }

            if (isMakeup) return !isCancelled;
            if (normal) return !isCancelled;
            return false;
        }

        private List<DateTime> BuildScheduledDates(
            int courseId,
            DateTime rangeStart,
            DateTime rangeEnd,
            List<DayOfWeek> courseDays,
            Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> sessionMap)
        {
            List<DateTime> list = new List<DateTime>();
            if (rangeEnd < rangeStart) return list;

            for (DateTime d = rangeStart.Date; d <= rangeEnd.Date; d = d.AddDays(1))
            {
                bool scheduled = IsSessionScheduled(courseId, d, courseDays, sessionMap);
                if (scheduled) list.Add(d.Date);
            }

            list.Sort();
            return list;
        }

        private static int LowerBound(List<DateTime> list, DateTime value)
        {
            int lo = 0, hi = list.Count;
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) / 2);
                if (list[mid] < value) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        private static int UpperBound(List<DateTime> list, DateTime value)
        {
            int lo = 0, hi = list.Count;
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) / 2);
                if (list[mid] <= value) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        private static int CountDatesInRange(List<DateTime> sortedDates, DateTime start, DateTime end)
        {
            if (sortedDates == null || sortedDates.Count == 0) return 0;
            if (end < start) return 0;

            int left = LowerBound(sortedDates, start.Date);
            int right = UpperBound(sortedDates, end.Date);
            int cnt = right - left;
            return cnt < 0 ? 0 : cnt;
        }

        private DateTime? ResolveStudentStartDateTime(DateTime? enrollmentDateTime, DateTime? startDateTime, TimeSpan courseStartTime)
        {
            if (startDateTime.HasValue)
            {
                DateTime sdt = startDateTime.Value;

                DateTime startSessionDT = (sdt.TimeOfDay == TimeSpan.Zero)
                    ? sdt.Date.Add(courseStartTime)
                    : sdt;

                if (enrollmentDateTime.HasValue && enrollmentDateTime.Value > startSessionDT)
                    return enrollmentDateTime.Value;

                return startSessionDT;
            }

            if (enrollmentDateTime.HasValue)
                return enrollmentDateTime.Value;

            return null;
        }

        private DateTime AdjustCountingStartDate(DateTime baseStartDate, DateTime? studentStartDateTime, TimeSpan courseStartTime)
        {
            if (!studentStartDateTime.HasValue) return baseStartDate.Date;

            DateTime sdt = studentStartDateTime.Value;
            DateTime start = baseStartDate.Date;

            if (sdt.Date == start && sdt.TimeOfDay > courseStartTime)
                return start.AddDays(1);

            return start;
        }

        private int? ExtractUserId(string createdBy)
        {
            if (string.IsNullOrWhiteSpace(createdBy)) return null;

            if (int.TryParse(createdBy.Trim(), out int n))
                return n;

            var m = System.Text.RegularExpressions.Regex.Match(createdBy, @"(?i)user\s*id\s*[:=]\s*(\d+)");
            if (m.Success && int.TryParse(m.Groups[1].Value, out n))
                return n;

            m = System.Text.RegularExpressions.Regex.Match(createdBy, @"(?i)userid\s*[:=]\s*(\d+)");
            if (m.Success && int.TryParse(m.Groups[1].Value, out n))
                return n;

            return null;
        }

        private Dictionary<int, string> GetUserFullNames(IEnumerable<int> userIds)
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();
            List<int> ids = (userIds ?? Enumerable.Empty<int>()).Distinct().Where(x => x > 0).ToList();
            if (ids.Count == 0) return dict;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT UserID, FirstName, Surname FROM Users WHERE UserID IN (");

                for (int i = 0; i < ids.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    string p = "@id" + i;
                    sb.Append(p);
                    cmd.Parameters.Add(p, SqlDbType.Int).Value = ids[i];
                }

                sb.Append(");");
                cmd.CommandText = sb.ToString();

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = Convert.ToInt32(r["UserID"]);
                        string fn = r["FirstName"] == DBNull.Value ? "" : (r["FirstName"].ToString() ?? "");
                        string sn = r["Surname"] == DBNull.Value ? "" : (r["Surname"].ToString() ?? "");
                        string full = (fn + " " + sn).Trim();
                        if (string.IsNullOrWhiteSpace(full)) full = id.ToString();
                        dict[id] = full;
                    }
                }
            }

            return dict;
        }

        private void BindList(int pageIndex)
        {
            string search = (txtSearch.Text ?? "").Trim();

            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            DateTime fromDate = DateTime.Now.Date.AddDays(-30);
            DateTime toDate = DateTime.Now.Date;

            DateTime.TryParse(txtFrom.Text, out fromDate);
            DateTime.TryParse(txtTo.Text, out toDate);

            DateTime from = fromDate.Date;
            DateTime to = toDate.Date;
            if (to < from) { DateTime tmp = from; from = to; to = tmp; }

            DateTime today = DateTime.Now.Date;

            int startRow = (pageIndex * PAGE_SIZE) + 1;
            int endRow = startRow + PAGE_SIZE - 1;

            DataTable dt = new DataTable();
            int totalCount = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCount = new SqlCommand(@"
;WITH base AS
(
    SELECT cs.CourseStudentID
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID
    OUTER APPLY
    (
        SELECT COUNT(1) AS AbsentCount
        FROM StudentAttendance sa
        WHERE sa.CourseStudentID = cs.CourseStudentID
          AND sa.Status = 0
          AND CAST(sa.AbsentDate AS date) BETWEEN @From AND @To
    ) a
    WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
      AND u.Status='Active'
      AND (LOWER(u.Roles)='student' OR u.Roles='Student')
      AND a.AbsentCount > 0
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT COUNT(1) FROM base;", conn))
                {
                    cmdCount.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmdCount.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmdCount.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmdCount.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                    object o = cmdCount.ExecuteScalar();
                    totalCount = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (SqlCommand cmd = new SqlCommand(@"
;WITH base AS
(
    SELECT
        cs.CourseStudentID,
        cs.CourseID,
        cs.UserID,
        cs.CourseStatus,

        cs.EnrollmentDate,
        cs.StartDate AS StudentStartDate,
        cs.EndDate   AS StudentEndDate,
        cs.CourseDurationTime,
        cs.ExtraLessons,

        u.FirstName, u.Surname, u.Phone, u.ProfilePic, u.Email,
        c.CourseName,
        c.CourseDays,

        a.AbsentCount,
        a.AbsentDatesText,
        a.LastAbsentDate,
        a.LastAttendanceBy,
        a.LastAttendanceAt,

        nf.ReminderCount,
        nf.LastReminderDate,

        nm.MailCount,
        nm.LastMailDate,

        ROW_NUMBER() OVER (
            ORDER BY
              CASE WHEN a.AbsentCount >= 3 THEN 0 WHEN a.AbsentCount >= 2 THEN 1 ELSE 2 END,
              a.AbsentCount DESC,
              ISNULL(cs.EndDate,'99991231') ASC,
              cs.CourseStudentID DESC
        ) AS rn
    FROM CourseStudents cs
    INNER JOIN Users u ON u.UserID = cs.UserID
    INNER JOIN Courses c ON c.CourseID = cs.CourseID

    OUTER APPLY
    (
        SELECT
            COUNT(1) AS AbsentCount,
            MAX(CAST(AbsentDate AS date)) AS LastAbsentDate,
            MAX(CreatedAt) AS LastAttendanceAt,
            MAX(CreatedBy) AS LastAttendanceBy,
            STUFF((
                SELECT ', ' + CONVERT(varchar(10), CAST(sa2.AbsentDate AS date), 104)
                FROM StudentAttendance sa2
                WHERE sa2.CourseStudentID = cs.CourseStudentID
                  AND sa2.Status = 0
                  AND CAST(sa2.AbsentDate AS date) BETWEEN @From AND @To
                ORDER BY sa2.AbsentDate DESC
                FOR XML PATH(''), TYPE
            ).value('.', 'nvarchar(max)'), 1, 2, '') AS AbsentDatesText
        FROM StudentAttendance sa
        WHERE sa.CourseStudentID = cs.CourseStudentID
          AND sa.Status = 0
          AND CAST(sa.AbsentDate AS date) BETWEEN @From AND @To
    ) a

    OUTER APPLY
    (
        SELECT
            COUNT(1) AS ReminderCount,
            MAX(CreatedDate) AS LastReminderDate
        FROM Notifications
        WHERE CourseStudentID = cs.CourseStudentID
          AND NotificationType = 'AttendanceWarning'
    ) nf

    OUTER APPLY
    (
        SELECT
            COUNT(1) AS MailCount,
            MAX(CreatedDate) AS LastMailDate
        FROM Notifications
        WHERE CourseStudentID = cs.CourseStudentID
          AND NotificationType = 'AttendanceEmail'
    ) nm

    WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
      AND u.Status='Active'
      AND (LOWER(u.Roles)='student' OR u.Roles='Student')
      AND a.AbsentCount > 0
      AND (@CourseID = 0 OR cs.CourseID = @CourseID)
      AND (
            @Search = '' OR
            (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
            ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
          )
)
SELECT *
FROM base
WHERE rn BETWEEN @StartRow AND @EndRow
ORDER BY rn;", conn))
                {
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                    cmd.Parameters.Add("@StartRow", SqlDbType.Int).Value = startRow;
                    cmd.Parameters.Add("@EndRow", SqlDbType.Int).Value = endRow;

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }
            }

            lblWTotal.Text = totalCount.ToString();

            int wAbsentTotal = 0;
            int wAlarm2 = 0;
            int wAlarm3 = 0;

            foreach (DataRow row in dt.Rows)
            {
                int ac = row["AbsentCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["AbsentCount"]);
                wAbsentTotal += ac;
                if (ac >= 2) wAlarm2++;
                if (ac >= 3) wAlarm3++;
            }

            lblWAbsentTotal.Text = wAbsentTotal.ToString();
            lblWAlarm2.Text = wAlarm2.ToString();
            lblWAlarm3.Text = wAlarm3.ToString();
            lblTotalCount.Text = totalCount.ToString();

            if (totalCount <= 0)
            {
                pnlEmpty.Visible = true;
                rptAbsentList.DataSource = null;
                rptAbsentList.DataBind();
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

            EnsureWritableColumn(dt, "FullName", typeof(string));
            EnsureWritableColumn(dt, "DetailUrl", typeof(string));
            EnsureWritableColumn(dt, "CourseDaysShort", typeof(string));
            EnsureWritableColumn(dt, "EndDateText", typeof(string));
            EnsureWritableColumn(dt, "DaysLeftText", typeof(string));
            EnsureWritableColumn(dt, "EndWarnHtml", typeof(string));
            EnsureWritableColumn(dt, "RemainingLessonsText", typeof(string));
            EnsureWritableColumn(dt, "AttendedCount", typeof(int));
            EnsureWritableColumn(dt, "AbsentDatesText", typeof(string));
            EnsureWritableColumn(dt, "LastAttendanceText", typeof(string));
            EnsureWritableColumn(dt, "LastAttendanceBy", typeof(string));
            EnsureWritableColumn(dt, "LastReminderText", typeof(string));
            EnsureWritableColumn(dt, "HasWarn", typeof(bool));
            EnsureWritableColumn(dt, "WarnBtnText", typeof(string));
            EnsureWritableColumn(dt, "ResendVisible", typeof(bool));
            EnsureWritableColumn(dt, "AlarmBadgeHtml", typeof(string));
            EnsureWritableColumn(dt, "RowCss", typeof(string));
            EnsureWritableColumn(dt, "HasEmail", typeof(bool));
            EnsureWritableColumn(dt, "EmailHintHtml", typeof(string));
            EnsureWritableColumn(dt, "LastMailText", typeof(string));
            EnsureWritableColumn(dt, "HasMail", typeof(bool));
            EnsureWritableColumn(dt, "MailBtnText", typeof(string));
            EnsureWritableColumn(dt, "MailResendVisible", typeof(bool));

            Dictionary<int, (TimeSpan StartTime, List<DayOfWeek> Days, Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> Map, List<DateTime> ScheduledDates)> courseCache
                = new Dictionary<int, (TimeSpan StartTime, List<DayOfWeek> Days, Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> Map, List<DateTime> ScheduledDates)>();

            DateTime scheduleStart = from;
            DateTime scheduleEnd = to;
            if (scheduleEnd > today) scheduleEnd = today;

            List<int> createdByIds = new List<int>();
            foreach (DataRow row in dt.Rows)
            {
                string cb = row["LastAttendanceBy"] == DBNull.Value ? "" : (row["LastAttendanceBy"].ToString() ?? "");
                int? id = ExtractUserId(cb);
                if (id.HasValue) createdByIds.Add(id.Value);
            }
            Dictionary<int, string> createdByNameMap = GetUserFullNames(createdByIds);

            foreach (DataRow row in dt.Rows)
            {
                string firstName = row["FirstName"]?.ToString() ?? "";
                string surname = row["Surname"]?.ToString() ?? "";
                row["FullName"] = (firstName + " " + surname).Trim();
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();

                int courseId = row["CourseID"] == DBNull.Value ? 0 : Convert.ToInt32(row["CourseID"]);
                string courseDaysStr = row["CourseDays"] == DBNull.Value ? "" : row["CourseDays"].ToString();
                row["CourseDaysShort"] = BuildDaysShort(courseDaysStr);

                DateTime? enrollmentDT = row["EnrollmentDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["EnrollmentDate"]);
                DateTime? stDT = row["StudentStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentStartDate"]);
                DateTime? enDT = row["StudentEndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentEndDate"]);

                TimeSpan courseStartTime = GetCourseStartTime(courseId);
                DateTime? studentStartDT = ResolveStudentStartDateTime(enrollmentDT, stDT, courseStartTime);

                DateTime endDate = enDT.HasValue ? enDT.Value.Date : DateTime.MinValue;
                row["EndDateText"] = (endDate == DateTime.MinValue) ? "-" : endDate.ToString("dd.MM.yyyy");

                int daysLeft = (endDate == DateTime.MinValue) ? 0 : (endDate.Date - today).Days;
                if (daysLeft < 0) daysLeft = 0;
                row["DaysLeftText"] = daysLeft.ToString();

                string endWarn = "";
                if (endDate != DateTime.MinValue)
                {
                    int dl = (endDate.Date - today).Days;
                    if (dl < 0) endWarn = "<span class='ms-1 text-danger' title='Üyelik bitmiş'>⛔</span>";
                    else if (dl <= 7) endWarn = "<span class='ms-1 text-warning' title='Son 7 gün'>⚠️</span>";
                }
                row["EndWarnHtml"] = endWarn;

                int absentCount = row["AbsentCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["AbsentCount"]);
                string alarm = "";
                string rowCss = "";

                if (absentCount >= 3)
                {
                    alarm = "<span class='badge bg-dark ms-2'>KRİTİK 3+</span>";
                    rowCss = "table-danger";
                }
                else if (absentCount >= 2)
                {
                    alarm = "<span class='badge bg-danger ms-2'>ALARM 2+</span>";
                    rowCss = "table-warning";
                }

                row["AlarmBadgeHtml"] = alarm;
                row["RowCss"] = rowCss;

                if (courseId > 0 && !courseCache.ContainsKey(courseId))
                {
                    List<DayOfWeek> cd = ParseCourseDaysToDayOfWeekList(courseDaysStr);
                    Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> map = GetCourseSessionOverrides(courseId, scheduleStart, scheduleEnd);
                    List<DateTime> scheduled = BuildScheduledDates(courseId, scheduleStart, scheduleEnd, cd, map);
                    courseCache[courseId] = (courseStartTime, cd, map, scheduled);
                }

                int scheduledCount = 0;
                if (courseId > 0 && courseCache.TryGetValue(courseId, out var cache))
                {
                    if (studentStartDT.HasValue)
                    {
                        DateTime countingStart = AdjustCountingStartDate(studentStartDT.Value.Date, studentStartDT, cache.StartTime);

                        DateTime effStart = countingStart;
                        if (effStart < scheduleStart) effStart = scheduleStart;

                        DateTime effEnd = scheduleEnd;
                        if (endDate != DateTime.MinValue && endDate < effEnd) effEnd = endDate;

                        if (effEnd > today) effEnd = today;

                        if (effEnd >= effStart)
                            scheduledCount = CountDatesInRange(cache.ScheduledDates, effStart, effEnd);
                    }
                }

                int attended = scheduledCount - absentCount;
                if (attended < 0) attended = 0;
                row["AttendedCount"] = attended;

                int baseLessons = row["CourseDurationTime"] != DBNull.Value ? Convert.ToInt32(row["CourseDurationTime"]) : 0;
                int extraLessons = row["ExtraLessons"] != DBNull.Value ? Convert.ToInt32(row["ExtraLessons"]) : 0;
                if (extraLessons < 0) extraLessons = 0;
                int totalLessons = baseLessons + extraLessons;

                int remaining = totalLessons - scheduledCount;
                if (remaining < 0) remaining = 0;
                row["RemainingLessonsText"] = remaining.ToString();

                string absentDatesText = row["AbsentDatesText"] == DBNull.Value ? "-" : (row["AbsentDatesText"].ToString() ?? "-");
                if (string.IsNullOrWhiteSpace(absentDatesText)) absentDatesText = "-";
                row["AbsentDatesText"] = absentDatesText;

                int reminderCount = row["ReminderCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["ReminderCount"]);
                DateTime? lastRem = row["LastReminderDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastReminderDate"]);
                row["LastReminderText"] = lastRem.HasValue ? lastRem.Value.ToString("dd.MM.yyyy HH:mm") : "-";

                bool hasWarn = reminderCount > 0;
                row["HasWarn"] = hasWarn;
                row["WarnBtnText"] = hasWarn ? "Hatırlatma Yapıldı" : "Hatırlat";
                row["ResendVisible"] = hasWarn;

                DateTime? lastAttAt = row["LastAttendanceAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastAttendanceAt"]);
                string lastByRaw = row["LastAttendanceBy"] == DBNull.Value ? "-" : (row["LastAttendanceBy"].ToString() ?? "-");
                row["LastAttendanceText"] = lastAttAt.HasValue ? lastAttAt.Value.ToString("dd.MM.yyyy HH:mm") : "-";

                string lastByDisplay = "-";
                int? lastById = ExtractUserId(lastByRaw);
                if (lastById.HasValue && createdByNameMap.TryGetValue(lastById.Value, out string nm))
                    lastByDisplay = nm;
                else
                    lastByDisplay = string.IsNullOrWhiteSpace(lastByRaw) ? "-" : lastByRaw;

                row["LastAttendanceBy"] = lastByDisplay;

                string email = row.Table.Columns.Contains("Email") ? (row["Email"] == DBNull.Value ? "" : (row["Email"].ToString() ?? "")) : "";
                bool hasEmail = !string.IsNullOrWhiteSpace(email);
                row["HasEmail"] = hasEmail;
                row["EmailHintHtml"] = hasEmail
                    ? "<span class='text-muted'>📧 " + Server.HtmlEncode(email) + "</span>"
                    : "<span class='text-danger'>📧 Email yok</span>";

                int mailCount = row["MailCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["MailCount"]);
                DateTime? lastMail = row["LastMailDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastMailDate"]);
                row["LastMailText"] = lastMail.HasValue ? lastMail.Value.ToString("dd.MM.yyyy HH:mm") : "-";

                bool hasMail = mailCount > 0;
                row["HasMail"] = hasMail;
                row["MailBtnText"] = hasMail ? "Mail Gönderildi" : "Mail Gönder";
                row["MailResendVisible"] = hasMail;
            }

            rptAbsentList.DataSource = dt;
            rptAbsentList.DataBind();

            SetPager(totalCount, pageIndex);
        }

        private void EnsureWritableColumn(DataTable dt, string colName, Type type)
        {
            if (dt.Columns.Contains(colName))
            {
                DataColumn c = dt.Columns[colName];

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

            lblCurrentPage.Text = (pageIndex + 1).ToString();
            lblPageInfo.Text = $"{pageIndex + 1} / {totalPages}";

            lnkPrev.Enabled = pageIndex > 0;
            lnkNext.Enabled = pageIndex < (totalPages - 1);
        }

        private string BuildDaysShort(string courseDaysStr)
        {
            List<DayOfWeek> list = ParseCourseDaysToDayOfWeekList(courseDaysStr);
            if (list == null || list.Count == 0) return "Gün: -";

            string Map(DayOfWeek d)
            {
                switch (d)
                {
                    case DayOfWeek.Monday: return "Pzt";
                    case DayOfWeek.Tuesday: return "Sal";
                    case DayOfWeek.Wednesday: return "Çar";
                    case DayOfWeek.Thursday: return "Per";
                    case DayOfWeek.Friday: return "Cum";
                    case DayOfWeek.Saturday: return "Cmt";
                    case DayOfWeek.Sunday: return "Paz";
                    default: return "";
                }
            }

            return "Gün: " + string.Join(", ", list.Select(Map));
        }

        protected void rptAbsentList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView drv = e.Item.DataItem as DataRowView;
            if (drv == null) return;

            bool hasWarn = drv["HasWarn"] != DBNull.Value && Convert.ToBoolean(drv["HasWarn"]);
            bool hasEmail = drv["HasEmail"] != DBNull.Value && Convert.ToBoolean(drv["HasEmail"]);
            bool hasMail = drv["HasMail"] != DBNull.Value && Convert.ToBoolean(drv["HasMail"]);

            bool canSendNotification = CanSendNotification();
            bool canSendMail = CanSendMail();

            LinkButton btnWarn = e.Item.FindControl("btnWarn") as LinkButton;
            LinkButton btnResend = e.Item.FindControl("btnResend") as LinkButton;
            LinkButton btnMail = e.Item.FindControl("btnMail") as LinkButton;
            LinkButton btnMailResend = e.Item.FindControl("btnMailResend") as LinkButton;

            if (btnWarn != null)
            {
                btnWarn.Visible = canSendNotification;
                btnWarn.Enabled = canSendNotification && !hasWarn;

                if (canSendNotification)
                {
                    string title = hasWarn ? "Hatırlatma zaten yapılmış" : "Hatırlatma gönderilsin mi?";
                    string text = hasWarn ? "Tekrar hatırlatma için 'Tekrar Hatırlat' kullan." : "Bu üye için devamsızlık hatırlatması oluşturulacak.";
                    btnWarn.OnClientClick = BuildSwalConfirmPostback(btnWarn.UniqueID, title, text);
                }
            }

            if (btnResend != null)
            {
                btnResend.Visible = canSendNotification && Convert.ToBoolean(drv["ResendVisible"]);
                btnResend.Enabled = canSendNotification;

                if (btnResend.Visible)
                {
                    btnResend.OnClientClick = BuildSwalConfirmPostback(
                        btnResend.UniqueID,
                        "Tekrar hatırlatılsın mı?",
                        "Yeni bir devamsızlık hatırlatması oluşturulacak."
                    );
                }
            }

            if (btnMail != null)
            {
                btnMail.Visible = canSendMail;
                btnMail.Enabled = canSendMail && hasEmail && !hasMail;

                if (canSendMail)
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
                            "Üyeye devamsızlık bilgilendirme maili gönderilecek."
                        );
                    }
                }
            }

            if (btnMailResend != null)
            {
                btnMailResend.Visible = canSendMail && Convert.ToBoolean(drv["MailResendVisible"]);
                btnMailResend.Enabled = canSendMail && hasEmail;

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
                            "Üyeye yeniden devamsızlık bilgilendirme maili gönderilecek."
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

        protected void rptAbsentList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "warn" && e.CommandName != "rewarn" && e.CommandName != "mail" && e.CommandName != "remail")
                return;

            int courseStudentId = 0;
            if (e.CommandArgument == null || !int.TryParse(e.CommandArgument.ToString(), out courseStudentId) || courseStudentId <= 0)
                return;

            try
            {
                AttendanceAuditInfo info = GetAttendanceAuditInfo(courseStudentId);

                if (e.CommandName == "mail" || e.CommandName == "remail")
                {
                    if (!CanSendMail())
                    {
                        LogHelper.Log(
                            actionType: "Unauthorized",
                            title: "Devamsızlık maili yetkisiz denemesi",
                            description: $"Kullanıcı devamsızlık maili göndermeyi yetkisiz denedi. CourseStudentID: {courseStudentId}",
                            entityType: "Attendance",
                            entityId: courseStudentId,
                            isSuccess: false
                        );

                        ShowError("Bu işlem için yetkiniz yok.");
                        return;
                    }

                    if (e.CommandName == "mail")
                    {
                        using (SqlConnection conn = new SqlConnection(connStr))
                        {
                            conn.Open();
                            using (SqlCommand cmdExists = new SqlCommand(@"
SELECT COUNT(1)
FROM Notifications
WHERE CourseStudentID=@CSID
  AND NotificationType='AttendanceEmail';", conn))
                            {
                                cmdExists.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                                int exists = Convert.ToInt32(cmdExists.ExecuteScalar());
                                if (exists > 0)
                                {
                                    ShowInfo("Bu üyeye daha önce mail gönderilmiş. Tekrar göndermek için Tekrar Gönder kullan.");
                                    return;
                                }
                            }
                        }
                    }

                    SendAttendanceEmail(courseStudentId);

                    LogHelper.Log(
                        actionType: "Update",
                        title: e.CommandName == "mail" ? "Devamsızlık maili gönderildi" : "Devamsızlık maili tekrar gönderildi",
                        description: $"Devamsızlık maili gönderildi. Üye: {info.FullName}, UserID: {info.UserId}, CourseStudentID: {courseStudentId}, Kurs: {info.CourseName}",
                        entityType: "Attendance",
                        entityId: courseStudentId,
                        isSuccess: true
                    );

                    ShowSuccess("Mail gönderildi.");
                    BindList(PageIndex);
                    ApplyAttendancePermissions();
                    return;
                }

                if (!CanSendNotification())
                {
                    LogHelper.Log(
                        actionType: "Unauthorized",
                        title: "Devamsızlık hatırlatma yetkisiz denemesi",
                        description: $"Kullanıcı devamsızlık hatırlatması oluşturmayı yetkisiz denedi. CourseStudentID: {courseStudentId}",
                        entityType: "Attendance",
                        entityId: courseStudentId,
                        isSuccess: false
                    );

                    ShowError("Bu işlem için yetkiniz yok.");
                    return;
                }

                string title = "Devamsızlık Hatırlatması";
                string msg = "Derse katılım sağlanmadığı için bilgilendirme yapılmıştır. Lütfen bir sonraki derse katılım sağlayınız.";

                int userId = 0;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmdUser = new SqlCommand(@"
SELECT UserID
FROM CourseStudents
WHERE CourseStudentID=@ID;", conn))
                    {
                        cmdUser.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentId;
                        object o = cmdUser.ExecuteScalar();
                        if (o == null || o == DBNull.Value) return;
                        userId = Convert.ToInt32(o);
                    }

                    if (e.CommandName == "warn")
                    {
                        using (SqlCommand cmdExists = new SqlCommand(@"
SELECT COUNT(1)
FROM Notifications
WHERE CourseStudentID=@CSID
  AND NotificationType='AttendanceWarning';", conn))
                        {
                            cmdExists.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                            int exists = Convert.ToInt32(cmdExists.ExecuteScalar());
                            if (exists > 0)
                            {
                                ShowInfo("Bu üyeye daha önce hatırlatma yapılmış. Tekrar göndermek için Tekrar Hatırlat kullan.");
                                return;
                            }
                        }
                    }

                    using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO Notifications
(UserID, CourseStudentID, Title, Message, NotificationType)
VALUES
(@UserID, @CourseStudentID, @Title, @Message, @Type);", conn))
                    {
                        cmdIns.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                        cmdIns.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                        cmdIns.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmdIns.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                        cmdIns.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = "AttendanceWarning";
                        cmdIns.ExecuteNonQuery();
                    }
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: e.CommandName == "warn" ? "Devamsızlık hatırlatması oluşturuldu" : "Devamsızlık hatırlatması tekrar oluşturuldu",
                    description: $"Devamsızlık hatırlatması oluşturuldu. Üye: {info.FullName}, UserID: {info.UserId}, CourseStudentID: {courseStudentId}, Kurs: {info.CourseName}",
                    entityType: "Attendance",
                    entityId: courseStudentId,
                    isSuccess: true
                );

                ShowSuccess("Devamsızlık hatırlatması oluşturuldu.");
                BindList(PageIndex);
                ApplyAttendancePermissions();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Devamsızlık işlemi başarısız",
                    description: $"Devamsızlık uyarı/mail işlemi başarısız oldu. CourseStudentID: {courseStudentId}, İşlem: {e.CommandName}, Mesaj: {ex.Message}",
                    entityType: "Attendance",
                    entityId: courseStudentId,
                    isSuccess: false
                );

                ShowError("İşlem başarısız: " + ex.Message);
            }
        }

        private void SendAttendanceEmail(int courseStudentId)
        {
            DateTime fromDate = DateTime.Now.Date.AddDays(-30);
            DateTime toDate = DateTime.Now.Date;
            DateTime.TryParse(txtFrom.Text, out fromDate);
            DateTime.TryParse(txtTo.Text, out toDate);

            DateTime from = fromDate.Date;
            DateTime to = toDate.Date;
            if (to < from) { DateTime tmp = from; from = to; to = tmp; }

            int userId;
            string email, fullName, courseName;
            int absentCount;
            DateTime? lastAbsent;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT
    cs.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName,
    u.Email,
    c.CourseName,
    a.AbsentCount,
    a.LastAbsentDate
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
OUTER APPLY
(
    SELECT
        COUNT(1) AS AbsentCount,
        MAX(CAST(AbsentDate AS date)) AS LastAbsentDate
    FROM StudentAttendance sa
    WHERE sa.CourseStudentID = cs.CourseStudentID
      AND sa.Status = 0
      AND CAST(sa.AbsentDate AS date) BETWEEN @From AND @To
) a
WHERE cs.CourseStudentID=@CSID;", conn))
                {
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmd.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new Exception("Kayıt bulunamadı.");

                        userId = Convert.ToInt32(r["UserID"]);
                        fullName = (r["FullName"] == DBNull.Value ? "" : r["FullName"].ToString()) ?? "";
                        email = (r["Email"] == DBNull.Value ? "" : r["Email"].ToString()) ?? "";
                        courseName = (r["CourseName"] == DBNull.Value ? "" : r["CourseName"].ToString()) ?? "";
                        absentCount = (r["AbsentCount"] == DBNull.Value ? 0 : Convert.ToInt32(r["AbsentCount"]));
                        lastAbsent = (r["LastAbsentDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["LastAbsentDate"]));
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Üyenin email adresi boş. Users.Email doldurulmalı.");

            string host = ConfigurationManager.AppSettings["CONTACT_SMTP_HOST"] ?? "";
            int port = 587;
            int.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_PORT"], out port);

            string smtpUser = ConfigurationManager.AppSettings["CONTACT_SMTP_USER"] ?? "";
            string smtpPass = ConfigurationManager.AppSettings["CONTACT_SMTP_PASSWORD"] ?? "";
            bool enableSsl = false;
            bool.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_ENABLESSL"], out enableSsl);

            string fromMail = ConfigurationManager.AppSettings["CONTACT_MAIL_FROM"] ?? smtpUser;

            if (string.IsNullOrWhiteSpace(host))
                throw new Exception("SMTP Host boş. Web.config appSettings kontrol et.");

            string subject = "Devamsızlık Bilgilendirme";
            string lastAbsentText = lastAbsent.HasValue ? lastAbsent.Value.ToString("dd.MM.yyyy") : "-";

            string body = $@"
Merhaba {fullName},

{courseName} kursunda, {from:dd.MM.yyyy} - {to:dd.MM.yyyy} tarih aralığında devamsızlık kaydınız bulunmaktadır.

Devamsızlık Adedi: {absentCount}
Son Devamsızlık: {lastAbsentText}

Lütfen bir sonraki derse katılım sağlamaya özen gösteriniz.

Teşekkürler,
primeonX";

            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress(fromMail, "primeonX");
                message.To.Add(new MailAddress(email));
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = false;

                using (SmtpClient client = new SmtpClient(host, port))
                {
                    client.EnableSsl = enableSsl;

                    if (!string.IsNullOrWhiteSpace(smtpUser))
                        client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                    else
                        client.UseDefaultCredentials = true;

                    client.Send(message);
                }
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO Notifications (UserID, CourseStudentID, Title, Message, NotificationType)
VALUES (@UserID, @CSID, @Title, @Message, @Type);", conn))
                {
                    cmdIns.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    cmdIns.Parameters.Add("@CSID", SqlDbType.Int).Value = courseStudentId;
                    cmdIns.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = "Devamsızlık Maili";
                    cmdIns.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = "Devamsızlık bilgilendirme maili gönderildi: " + email;
                    cmdIns.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = "AttendanceEmail";
                    cmdIns.ExecuteNonQuery();
                }
            }
        }

        protected void btnSendAll_Click(object sender, EventArgs e)
        {
            if (!CanSendNotification())
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Toplu devamsızlık hatırlatma yetkisiz denemesi",
                    description: "Kullanıcı toplu devamsızlık hatırlatması göndermeyi yetkisiz olarak denedi.",
                    entityType: "Attendance",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            DateTime fromDate = DateTime.Now.Date.AddDays(-30);
            DateTime toDate = DateTime.Now.Date;
            DateTime.TryParse(txtFrom.Text, out fromDate);
            DateTime.TryParse(txtTo.Text, out toDate);

            DateTime from = fromDate.Date;
            DateTime to = toDate.Date;
            if (to < from) { DateTime tmp = from; from = to; to = tmp; }

            string search = (txtSearch.Text ?? "").Trim();
            int courseIdFilter = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseIdFilter);

            try
            {
                List<(int CourseStudentID, int UserID)> list = new List<(int CourseStudentID, int UserID)>();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT cs.CourseStudentID, cs.UserID
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
OUTER APPLY
(
    SELECT COUNT(1) AS AbsentCount
    FROM StudentAttendance sa
    WHERE sa.CourseStudentID = cs.CourseStudentID
      AND sa.Status = 0
      AND CAST(sa.AbsentDate AS date) BETWEEN @From AND @To
) a
WHERE cs.CourseStatus IN (N'Aktif', N'Askıda')
  AND u.Status='Active'
  AND (LOWER(u.Roles)='student' OR u.Roles='Student')
  AND a.AbsentCount > 0
  AND (@CourseID = 0 OR cs.CourseID = @CourseID)
  AND (
        @Search = '' OR
        (u.FirstName + ' ' + u.Surname) LIKE '%' + @Search + '%' OR
        ISNULL(u.Phone,'') LIKE '%' + @Search + '%'
      );", conn))
                    {
                        cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                        cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                        cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseIdFilter;
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                list.Add((Convert.ToInt32(r["CourseStudentID"]), Convert.ToInt32(r["UserID"])));
                            }
                        }
                    }

                    string title = "Devamsızlık Hatırlatması";
                    string msg = "Derse katılım sağlanmadığı için bilgilendirme yapılmıştır. Lütfen bir sonraki derse katılım sağlayınız.";

                    foreach (var it in list)
                    {
                        using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO Notifications (UserID, CourseStudentID, Title, Message, NotificationType)
VALUES (@UserID, @CSID, @Title, @Message, @Type);", conn))
                        {
                            cmdIns.Parameters.Add("@UserID", SqlDbType.Int).Value = it.UserID;
                            cmdIns.Parameters.Add("@CSID", SqlDbType.Int).Value = it.CourseStudentID;
                            cmdIns.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                            cmdIns.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = msg;
                            cmdIns.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = "AttendanceWarning";
                            cmdIns.ExecuteNonQuery();
                        }
                    }
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Toplu devamsızlık hatırlatması gönderildi",
                    description: $"Toplu devamsızlık hatırlatması oluşturuldu. Kayıt sayısı: {list.Count}, Tarih Aralığı: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}, CourseFilter: {courseIdFilter}, Search: {(string.IsNullOrWhiteSpace(search) ? "-" : search)}",
                    entityType: "Attendance",
                    entityId: null,
                    isSuccess: true
                );

                ShowSuccess("Listeye hatırlatma gönderildi.");
                BindList(PageIndex);
                ApplyAttendancePermissions();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Toplu devamsızlık hatırlatması başarısız",
                    description: $"Toplu devamsızlık hatırlatması sırasında hata oluştu. Tarih Aralığı: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}, CourseFilter: {courseIdFilter}, Search: {(string.IsNullOrWhiteSpace(search) ? "-" : search)}, Mesaj: {ex.Message}",
                    entityType: "Attendance",
                    entityId: null,
                    isSuccess: false
                );

                ShowError("İşlem başarısız: " + ex.Message);
            }
        }

        private AttendanceAuditInfo GetAttendanceAuditInfo(int courseStudentId)
        {
            AttendanceAuditInfo info = new AttendanceAuditInfo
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
WHERE cs.CourseStudentID = @CourseStudentID;", conn))
            {
                cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                conn.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        info.UserId = r["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(r["UserID"]);
                        info.FullName = (r["FullName"] == DBNull.Value ? "" : r["FullName"].ToString()) ?? "-";
                        info.CourseName = (r["CourseName"] == DBNull.Value ? "" : r["CourseName"].ToString()) ?? "-";
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(info.FullName))
                info.FullName = "-";

            if (string.IsNullOrWhiteSpace(info.CourseName))
                info.CourseName = "-";

            return info;
        }

        private class AttendanceAuditInfo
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