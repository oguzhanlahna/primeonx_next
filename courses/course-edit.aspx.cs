// course-edit.aspx.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class course_edit : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private int CurrentUserId
        {
            get
            {
                object o = Session["UserID"];
                if (o == null) return 0;
                int.TryParse(o.ToString(), out int id);
                return id;
            }
        }

        private class CourseLogModel
        {
            public int CourseId { get; set; }
            public string CourseName { get; set; }
            public string InstructorName { get; set; }
            public int? InstructorId { get; set; }
            public string Days { get; set; }
            public string Level { get; set; }
            public string Fee { get; set; }
            public string StudentLimit { get; set; }
        }

        private class CourseStudentLogModel
        {
            public int CourseStudentId { get; set; }
            public int StudentUserId { get; set; }
            public string StudentName { get; set; }
            public string CourseName { get; set; }
            public int CourseId { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.course_edit.view");

            int courseId;
            string courseIdStr = Request.QueryString["courseid"];

            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out courseId))
            {
                Response.Redirect("course-list.aspx");
                return;
            }

            try { SyncExpiredStudentsToSuspended(courseId); } catch { }
            try { SyncSuspendedPaidToCompleted(courseId); } catch { }

            if (!IsPostBack)
            {
                LoadInstructors();
                LoadCourse(courseId);
                LoadEnrolledStudents(courseId);
                LoadAllStudents(courseId);

                txtAttendanceDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                txtCancelFrom.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtCancelTo.Text = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");

                txtMakeupDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                LoadCourseAttendance(courseId, DateTime.Now.Date);
            }

            ApplyCourseEditTabPermissions();
            ApplyCourseEditButtonPermissions();
        }

        protected void rptEnrolledStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            bool canPaymentDetails = PermissionHelper.Has("action.course.payment_details");
            bool canExtend = PermissionHelper.Has("action.course.extend");
            bool canStudentRemove = PermissionHelper.Has("action.course.student_remove");
            bool canStudentProgress = PermissionHelper.Has("action.course.student_progress");

            LinkButton btnPaymentDetails = e.Item.FindControl("btnPaymentDetails") as LinkButton;
            LinkButton btnExtend = e.Item.FindControl("btnExtend") as LinkButton;
            LinkButton btnRemoveStudent = e.Item.FindControl("btnRemoveStudent") as LinkButton;
            LinkButton btnStudentProgress = e.Item.FindControl("btnStudentProgress") as LinkButton;

            if (btnPaymentDetails != null)
                btnPaymentDetails.Visible = canPaymentDetails;

            if (btnExtend != null)
                btnExtend.Visible = btnExtend.Visible && canExtend;

            if (btnRemoveStudent != null)
                btnRemoveStudent.Visible = canStudentRemove;

            if (btnStudentProgress != null)
                btnStudentProgress.Visible = canStudentProgress;
        }

        protected void rptAllStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            bool canStudentAdd = PermissionHelper.Has("action.course.student_add");
            bool canPaymentDetails = PermissionHelper.Has("action.course.payment_details");

            LinkButton btnCompletePayment = e.Item.FindControl("btnCompletePayment") as LinkButton;
            LinkButton btnAddStudent = e.Item.FindControl("btnAddStudent") as LinkButton;

            if (btnCompletePayment != null)
                btnCompletePayment.Visible = btnCompletePayment.Visible && canPaymentDetails;

            if (btnAddStudent != null)
                btnAddStudent.Visible = canStudentAdd;
        }

        private void ApplyCourseEditButtonPermissions()
        {
            bool canCourseEdit = PermissionHelper.Has("action.course.edit");
            bool canAttendanceSave = PermissionHelper.Has("action.course.attendance_save");
            bool canSessionCancel = PermissionHelper.Has("action.course.session_cancel");
            bool canMakeupManage = PermissionHelper.Has("action.course.makeup_manage");

            btnUpdate.Visible = canCourseEdit;
            btnUpdateTop.Visible = canCourseEdit;

            btnSaveCourseAttendance.Visible = canAttendanceSave;

            btnApplyCancelSelected.Visible = canSessionCancel;
            btnRevertCancelSelected.Visible = canSessionCancel;

            btnAddMakeupSession.Visible = canMakeupManage;
            btnRemoveMakeupSession.Visible = canMakeupManage;
        }

        private void ApplyCourseEditTabPermissions()
        {
            bool canStudentManage = PermissionHelper.Has("page.course_student_assign.view");
            bool canAttendanceTab = PermissionHelper.Has("page.member_attendance.view");
            bool canCourseEditTab = PermissionHelper.Has("page.course_edit.view");

            liStudentsTab.Visible = canStudentManage;
            studentsTab.Visible = canStudentManage;

            liAddStudentTab.Visible = canStudentManage;
            addStudentTab.Visible = canStudentManage;

            liAttendanceTab.Visible = canAttendanceTab;
            attendanceTab.Visible = canAttendanceTab;

            liEditTab.Visible = canCourseEditTab;
            editTab.Visible = canCourseEditTab;

            if (canStudentManage)
                hfActiveTab.Value = "students-tab";
            else if (canAttendanceTab)
                hfActiveTab.Value = "attendance-tab";
            else if (canCourseEditTab)
                hfActiveTab.Value = "edit-tab";
        }

        private void SyncExpiredStudentsToSuspended(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Askıda'
WHERE CourseID=@CourseID
  AND CourseStatus = N'Aktif'
  AND EndDate IS NOT NULL
  AND CAST(EndDate AS date) < CAST(GETDATE() AS date);", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void SyncSuspendedPaidToCompleted(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE cs
SET cs.CourseStatus = N'Tamamlandı'
FROM CourseStudents cs
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseID = @CourseID
  AND cs.CourseStatus = N'Askıda'
  AND ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0) <= 0;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private decimal GetRemainingDebtForCourseStudent(int courseStudentId, SqlConnection conn, SqlTransaction tran = null)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0) AS RemainingDebt
FROM CourseStudents cs
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStudentID = @ID;", conn, tran))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentId;
                object o = cmd.ExecuteScalar();
                decimal debt = (o == null || o == DBNull.Value) ? 0m : Convert.ToDecimal(o);
                return debt;
            }
        }

        private int GetLatestSuspendedCourseStudentId(int courseId, int userId, SqlConnection conn, SqlTransaction tran = null)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 cs.CourseStudentID
FROM CourseStudents cs
WHERE cs.CourseID=@CourseID
  AND cs.UserID=@UserID
  AND cs.CourseStatus = N'Askıda'
ORDER BY ISNULL(cs.EndDate,'19000101') DESC, cs.CourseStudentID DESC;", conn, tran))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        private void MarkSuspendedAsCompletedIfPaid(int courseStudentId, SqlConnection conn, SqlTransaction tran = null)
        {
            if (courseStudentId <= 0) return;

            decimal debt = GetRemainingDebtForCourseStudent(courseStudentId, conn, tran);
            if (debt > 0) return;

            using (SqlCommand cmd = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Tamamlandı'
WHERE CourseStudentID=@ID
  AND CourseStatus = N'Askıda';", conn, tran))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentId;
                cmd.ExecuteNonQuery();
            }
        }

        private string GetColumnDataType(string tableName, string columnName)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", conn))
            {
                cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = tableName;
                cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = columnName;
                conn.Open();
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? "" : o.ToString();
            }
        }

        private bool IsDateOnlyType(string dataType)
        {
            dataType = (dataType ?? "").ToLowerInvariant().Trim();
            return dataType == "date";
        }

        private SqlDbType GetSqlDbTypeForDateColumn(string tableName, string columnName)
        {
            string dt = GetColumnDataType(tableName, columnName);
            return IsDateOnlyType(dt) ? SqlDbType.Date : SqlDbType.DateTime;
        }

        private bool TryParseFlexibleDateTime(string text, out DateTime value)
        {
            value = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string s = text.Trim();

            string[] formats = new[]
            {
                "yyyy-MM-dd",
                "yyyy-MM-ddTHH:mm",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd HH:mm:ss",
                "dd.MM.yyyy",
                "dd.MM.yyyy HH:mm",
                "dd.MM.yyyy HH:mm:ss"
            };

            if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value))
                return true;

            if (DateTime.TryParseExact(s, formats, new CultureInfo("tr-TR"), DateTimeStyles.AllowWhiteSpaces, out value))
                return true;

            return DateTime.TryParse(s, out value);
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

        private void LoadInstructors()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT UserID, FirstName + ' ' + Surname AS FullName
FROM Users
WHERE Roles='instructor' AND Status='Active'
ORDER BY FirstName;", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    ddlInstructor.Items.Clear();
                    ddlInstructor.Items.Add(new ListItem("Eğitmen Seçin", ""));

                    while (reader.Read())
                        ddlInstructor.Items.Add(new ListItem(reader["FullName"].ToString(), reader["UserID"].ToString()));
                }
            }
        }

        private void LoadCourse(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Courses WHERE CourseID=@CourseID;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;

                    txtCourseName.Text = reader["CourseName"].ToString();
                    txtStartDate.Text = reader["StartDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["StartDate"]).ToString("yyyy-MM-dd");
                    txtEndDate.Text = reader["EndDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["EndDate"]).ToString("yyyy-MM-dd");

                    string days = reader["CourseDays"].ToString();
                    chkMonday.Checked = days.IndexOf("Monday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Pazartesi", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkTuesday.Checked = days.IndexOf("Tuesday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Salı", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkWednesday.Checked = days.IndexOf("Wednesday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Çarşamba", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkThursday.Checked = days.IndexOf("Thursday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Perşembe", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkFriday.Checked = days.IndexOf("Friday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Cuma", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkSaturday.Checked = days.IndexOf("Saturday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Cumartesi", StringComparison.OrdinalIgnoreCase) >= 0;
                    chkSunday.Checked = days.IndexOf("Sunday", StringComparison.OrdinalIgnoreCase) >= 0 || days.IndexOf("Pazar", StringComparison.OrdinalIgnoreCase) >= 0;

                    ddlInstructor.SelectedValue = reader["UserID"].ToString();
                    txtDescription.Text = reader["Description"].ToString();
                    txtStudentLimit.Text = reader["StudentLimit"].ToString();
                    txtCourseGoal.Text = reader["CourseGoal"].ToString();
                    txtFee.Text = reader["Fee"].ToString();
                    txtDuration.Text = reader["Duration"].ToString();
                    ddlLevel.SelectedValue = reader["Level"].ToString();
                }
            }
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

        private List<DateTime> BuildScheduledDates(
            int courseId,
            DateTime rangeStart,
            DateTime rangeEnd,
            List<DayOfWeek> courseDays,
            Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> sessionMap)
        {
            var list = new List<DateTime>();
            if (rangeEnd < rangeStart) return list;

            for (DateTime d = rangeStart.Date; d <= rangeEnd.Date; d = d.AddDays(1))
            {
                bool scheduled = IsSessionScheduled(courseId, d, courseDays, sessionMap);
                if (scheduled) list.Add(d.Date);
            }

            list.Sort();
            return list;
        }

        private void LoadEnrolledStudents(int courseId)
        {
            TimeSpan courseStartTime = GetCourseStartTime(courseId);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
SELECT 
    cs.CourseStudentID,
    u.UserID AS StudentUserID,
    u.FirstName,
    u.Surname,
    u.Phone,
    u.ProfilePic,

    cs.Created_By,
    cs.Created_Date,
    (cu.FirstName + ' ' + cu.Surname) AS CreatedByName,
    cs.Note,

    c.Fee AS CourseFee,
    ISNULL(cp.PaidAmount,0) AS PaidAmount,
    ISNULL(cp.PaymentStatus,0) AS PaymentStatus,

    cs.EnrollmentDate,
    cs.StartDate AS StudentStartDate,
    cs.EndDate   AS StudentEndDate,
    cs.CourseDurationTime,
    cs.ExtraLessons,
    c.CourseDays
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
LEFT JOIN Users cu ON cu.UserID = cs.Created_By
WHERE cs.CourseID=@CourseID
  AND cs.CourseStatus = N'Aktif'
ORDER BY u.FirstName;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;

                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    dt.Columns.Add("RemainingDebt", typeof(decimal));
                    dt.Columns.Add("EndDate", typeof(DateTime));
                    dt.Columns.Add("RemainingDays", typeof(int));
                    dt.Columns.Add("RemainingLessons", typeof(int));
                    dt.Columns.Add("PaymentStatusText", typeof(string));

                    if (!dt.Columns.Contains("EndWarnHtml")) dt.Columns.Add("EndWarnHtml", typeof(string));
                    if (!dt.Columns.Contains("NeedsExtend")) dt.Columns.Add("NeedsExtend", typeof(int));

                    DateTime today = DateTime.Now.Date;
                    DateTime countUntil = today.AddDays(-1);

                    string courseDaysStr = dt.Rows.Count > 0 && dt.Rows[0]["CourseDays"] != DBNull.Value ? dt.Rows[0]["CourseDays"].ToString() : "";
                    var courseDays = ParseCourseDaysToDayOfWeekList(courseDaysStr);

                    DateTime globalStart = today;
                    DateTime globalEnd = DateTime.MinValue;

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime? enrollmentDateTime = row["EnrollmentDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["EnrollmentDate"]);
                        DateTime? startDateTime = row["StudentStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentStartDate"]);
                        DateTime? endDateTimeDb = row["StudentEndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentEndDate"]);

                        DateTime? studentStartDT = ResolveStudentStartDateTime(enrollmentDateTime, startDateTime, courseStartTime);
                        if (studentStartDT.HasValue && studentStartDT.Value.Date < globalStart)
                            globalStart = studentStartDT.Value.Date;

                        if (endDateTimeDb.HasValue && endDateTimeDb.Value.Date > globalEnd)
                            globalEnd = endDateTimeDb.Value.Date;
                    }

                    if (globalEnd == DateTime.MinValue)
                        globalEnd = countUntil;

                    DateTime scheduleEnd = countUntil;
                    if (globalEnd < scheduleEnd) scheduleEnd = globalEnd;
                    if (scheduleEnd < globalStart) scheduleEnd = globalStart;

                    var sessionMap = GetCourseSessionOverrides(courseId, globalStart, scheduleEnd);
                    var scheduledDates = BuildScheduledDates(courseId, globalStart, scheduleEnd, courseDays, sessionMap);

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal courseFee = Convert.ToDecimal(row["CourseFee"]);
                        decimal paidAmount = Convert.ToDecimal(row["PaidAmount"]);
                        row["RemainingDebt"] = courseFee - paidAmount;
                        row["PaymentStatusText"] = GetPaymentStatusText(row["PaymentStatus"]);

                        DateTime? enrollmentDateTime = row["EnrollmentDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["EnrollmentDate"]);
                        DateTime? startDateTime = row["StudentStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentStartDate"]);
                        DateTime? endDateTimeDb = row["StudentEndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StudentEndDate"]);

                        DateTime? studentStartDT = ResolveStudentStartDateTime(enrollmentDateTime, startDateTime, courseStartTime);

                        int baseLessons = row["CourseDurationTime"] != DBNull.Value ? Convert.ToInt32(row["CourseDurationTime"]) : 0;
                        int extraLessons = row["ExtraLessons"] != DBNull.Value ? Convert.ToInt32(row["ExtraLessons"]) : 0;
                        if (extraLessons < 0) extraLessons = 0;
                        int totalLessons = baseLessons + extraLessons;

                        string warnHtml = "";
                        int needsExtend = 0;

                        if (studentStartDT.HasValue && endDateTimeDb.HasValue)
                        {
                            DateTime endDate = endDateTimeDb.Value;
                            row["EndDate"] = endDate;

                            int daysLeft = (endDate.Date - today).Days;

                            if (daysLeft < 0)
                            {
                                warnHtml = "<span class='ms-1 text-danger' title='Paket bitmiş'>⛔</span>";
                                needsExtend = 1;
                            }
                            else if (daysLeft <= 7)
                            {
                                warnHtml = "<span class='ms-1 text-warning' title='Son 7 gün'>⚠️</span>";
                                needsExtend = 1;
                            }

                            row["EndWarnHtml"] = warnHtml;
                            row["NeedsExtend"] = needsExtend;

                            int remainingDays = (endDate.Date - studentStartDT.Value.Date).Days;
                            if (remainingDays < 0) remainingDays = 0;
                            row["RemainingDays"] = remainingDays;

                            DateTime iterEnd = countUntil;
                            if (endDate.Date < iterEnd) iterEnd = endDate.Date;

                            int passedLessons = 0;

                            DateTime countingStartDate = AdjustCountingStartDate(studentStartDT.Value.Date, studentStartDT, courseStartTime);

                            if (iterEnd >= countingStartDate && today >= studentStartDT.Value.Date)
                            {
                                passedLessons = CountDatesInRange(scheduledDates, countingStartDate, iterEnd);
                            }

                            int remainingLessons = totalLessons - passedLessons;
                            if (remainingLessons < 0) remainingLessons = 0;
                            row["RemainingLessons"] = remainingLessons;
                        }
                        else
                        {
                            row["EndDate"] = DBNull.Value;
                            row["RemainingDays"] = DBNull.Value;
                            row["RemainingLessons"] = DBNull.Value;
                            row["EndWarnHtml"] = "";
                            row["NeedsExtend"] = 0;
                        }
                    }

                    rptEnrolledStudents.DataSource = dt;
                    rptEnrolledStudents.DataBind();
                    lblNoStudents.Visible = dt.Rows.Count == 0;
                }
            }
        }

        protected string GetPaymentStatusText(object statusObj)
        {
            int status = 1;
            if (statusObj != null && statusObj != DBNull.Value)
                int.TryParse(statusObj.ToString(), out status);

            switch (status)
            {
                case 0: return "<span class='badge bg-success'>Ödendi</span>";
                case 1: return "<span class='badge bg-warning text-dark'>Bekliyor</span>";
                case 2: return "<span class='badge bg-danger'>İptal</span>";
                default: return "<span class='badge bg-secondary'>Bilinmiyor</span>";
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
            var list = new List<DayOfWeek>();
            if (string.IsNullOrWhiteSpace(courseDaysStr)) return list;

            var parts = courseDaysStr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(x => x.Trim())
                                     .Where(x => !string.IsNullOrWhiteSpace(x))
                                     .ToList();

            foreach (var p in parts)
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

        protected void rptAllStudents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "completePayment" && !PermissionHelper.Has("action.course.payment_details"))
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermCompletePayment",
                    "Swal.fire('Yetkisiz İşlem','Ödeme detayına erişim yetkiniz yok.','error');", true);
                return;
            }

            if (e.CommandName == "addStudent" && !PermissionHelper.Has("action.course.student_add"))
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermAddStudent",
                    "Swal.fire('Yetkisiz İşlem','Kursa öğrenci ekleme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "completePayment")
            {
                int suspendedId = 0;
                var hfSuspended = e.Item.FindControl("hfSuspendedCourseStudentID") as HiddenField;
                if (hfSuspended != null) int.TryParse(hfSuspended.Value, out suspendedId);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    if (suspendedId <= 0)
                        suspendedId = GetLatestSuspendedCourseStudentId(courseId, userId, conn);

                    if (suspendedId > 0)
                    {
                        Response.Redirect(ResolveUrl($"~/member/payment-details.aspx?coursestudentid={suspendedId}"));
                        return;
                    }
                }

                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noSusp",
                    "Swal.fire('Uyarı','Askıda ödeme kaydı bulunamadı.','warning');", true);
                return;
            }

            if (e.CommandName != "addStudent") return;

            int isSuspended = 0;
            decimal suspendedDebt = 0m;
            int suspendedCourseStudentId = 0;

            var hfIsSusp = e.Item.FindControl("hfIsSuspended") as HiddenField;
            var hfSuspId = e.Item.FindControl("hfSuspendedCourseStudentID") as HiddenField;
            var hfDebt = e.Item.FindControl("hfSuspendedRemainingDebt") as HiddenField;

            if (hfIsSusp != null) int.TryParse(hfIsSusp.Value, out isSuspended);
            if (hfSuspId != null) int.TryParse(hfSuspId.Value, out suspendedCourseStudentId);
            if (hfDebt != null) decimal.TryParse(hfDebt.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out suspendedDebt);
            if (hfDebt != null && suspendedDebt == 0m)
                decimal.TryParse(hfDebt.Value, NumberStyles.Any, new CultureInfo("tr-TR"), out suspendedDebt);

            if (isSuspended == 1)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    if (suspendedCourseStudentId <= 0)
                        suspendedCourseStudentId = GetLatestSuspendedCourseStudentId(courseId, userId, conn);

                    if (suspendedCourseStudentId > 0)
                        suspendedDebt = GetRemainingDebtForCourseStudent(suspendedCourseStudentId, conn);

                    if (suspendedDebt > 0)
                    {
                        hfActiveTab.Value = "add-student-tab";
                        ClientScript.RegisterStartupScript(this.GetType(), "needPay",
                            "Swal.fire('Ödeme Tamamlanmamış!','Bu öğrencinin askıda kalan ödemesi var. Önce \"Ödemeyi Tamamla\" butonundan ödemeyi bitirmelisin.','warning');", true);
                        return;
                    }
                }
            }

            TextBox txtStart =
                (TextBox)e.Item.FindControl("txtStudentStartDate") ??
                (TextBox)e.Item.FindControl("txtStartStudentDate") ??
                (TextBox)e.Item.FindControl("txtStartDateStudent") ??
                (TextBox)e.Item.FindControl("txtStartDate");

            TextBox txtEnd =
                (TextBox)e.Item.FindControl("txtStudentEndDate") ??
                (TextBox)e.Item.FindControl("txtEndStudentDate") ??
                (TextBox)e.Item.FindControl("txtEndDateStudent") ??
                (TextBox)e.Item.FindControl("txtDurationDays");

            TextBox txtTime = (TextBox)e.Item.FindControl("txtDurationTime");
            if (txtStart == null || txtEnd == null || txtTime == null) return;

            if (string.IsNullOrWhiteSpace(txtStart.Text) || string.IsNullOrWhiteSpace(txtEnd.Text) || string.IsNullOrWhiteSpace(txtTime.Text))
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "needFields",
                    "Swal.fire('Uyarı','Başlangıç tarihi, bitiş tarihi ve ders sayısı seçmelisiniz.','warning');", true);
                return;
            }

            if (!TryParseFlexibleDateTime(txtStart.Text, out DateTime startDateTime))
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "badStart",
                    "Swal.fire('Uyarı','Başlangıç tarihi geçersiz.','warning');", true);
                return;
            }

            if (!TryParseFlexibleDateTime(txtEnd.Text, out DateTime endDateTime))
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "badEnd",
                    "Swal.fire('Uyarı','Bitiş tarihi geçersiz.','warning');", true);
                return;
            }

            if (endDateTime.Date < startDateTime.Date)
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "endBeforeStart",
                    "Swal.fire('Uyarı','Bitiş tarihi başlangıç tarihinden önce olamaz.','warning');", true);
                return;
            }

            if (!int.TryParse(txtTime.Text, out int durationTime) || durationTime <= 0)
            {
                hfActiveTab.Value = "add-student-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "badLesson",
                    "Swal.fire('Uyarı','Ders sayısı geçersiz.','warning');", true);
                return;
            }

            decimal courseFee = 0;
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmdFee = new SqlCommand("SELECT Fee FROM Courses WHERE CourseID=@CourseID;", conn))
            {
                cmdFee.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                conn.Open();
                object feeObj = cmdFee.ExecuteScalar();
                if (feeObj != null && feeObj != DBNull.Value)
                    courseFee = Convert.ToDecimal(feeObj);
            }

            int actorUserId = CurrentUserId;

            SqlDbType startDbType = GetSqlDbTypeForDateColumn("CourseStudents", "StartDate");
            SqlDbType endDbType = GetSqlDbTypeForDateColumn("CourseStudents", "EndDate");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdCheck = new SqlCommand(@"
SELECT COUNT(1)
FROM CourseStudents
WHERE UserID=@UserID AND CourseID=@CourseID AND CourseStatus=N'Aktif';", conn, tran))
                        {
                            cmdCheck.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmdCheck.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;

                            int activeCount = Convert.ToInt32(cmdCheck.ExecuteScalar());
                            if (activeCount > 0)
                            {
                                tran.Rollback();
                                hfActiveTab.Value = "add-student-tab";
                                ClientScript.RegisterStartupScript(this.GetType(), "alreadyActive",
                                    "Swal.fire('Bilgi','Bu öğrenci zaten bu kursta Aktif.','info');", true);

                                LoadEnrolledStudents(courseId);
                                LoadAllStudents(courseId);
                                if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime dtAttX))
                                    LoadCourseAttendance(courseId, dtAttX.Date);

                                return;
                            }
                        }

                        if (isSuspended == 1 && suspendedCourseStudentId <= 0)
                            suspendedCourseStudentId = GetLatestSuspendedCourseStudentId(courseId, userId, conn, tran);

                        if (suspendedCourseStudentId > 0)
                        {
                            decimal debt = GetRemainingDebtForCourseStudent(suspendedCourseStudentId, conn, tran);
                            if (debt > 0)
                            {
                                tran.Rollback();
                                hfActiveTab.Value = "add-student-tab";
                                ClientScript.RegisterStartupScript(this.GetType(), "needPay2",
                                    "Swal.fire('Ödeme Tamamlanmamış!','Bu öğrencinin askıda kalan ödemesi var. Önce ödeme tamamlanmalı.','warning');", true);
                                return;
                            }
                        }

                        int newCourseStudentId;
                        using (SqlCommand cmdInsertStudent = new SqlCommand(@"
INSERT INTO CourseStudents
(UserID, CourseID, EnrollmentDate, StartDate, EndDate, CourseDurationTime, CourseStatus, Created_By, Created_Date, Note)
OUTPUT INSERTED.CourseStudentID
VALUES
(@UserID, @CourseID, GETDATE(), @StartDate, @EndDate, @CourseDurationTime, N'Aktif', @CreatedBy, GETDATE(), NULL);", conn, tran))
                        {
                            cmdInsertStudent.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmdInsertStudent.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;

                            SqlParameter pS = cmdInsertStudent.Parameters.Add("@StartDate", startDbType);
                            pS.Value = (startDbType == SqlDbType.Date) ? (object)startDateTime.Date : (object)startDateTime;

                            SqlParameter pE = cmdInsertStudent.Parameters.Add("@EndDate", endDbType);
                            pE.Value = (endDbType == SqlDbType.Date) ? (object)endDateTime.Date : (object)endDateTime;

                            cmdInsertStudent.Parameters.Add("@CourseDurationTime", SqlDbType.Int).Value = durationTime;
                            cmdInsertStudent.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (actorUserId == 0 ? userId : actorUserId);

                            newCourseStudentId = (int)cmdInsertStudent.ExecuteScalar();
                        }

                        using (SqlCommand cmdInsertPayment = new SqlCommand(@"
INSERT INTO CoursePayments
(CourseStudentID, CourseFee, PaidAmount, PaymentStatus, PaymentDate, Created_By, Created_Date)
VALUES
(@CourseStudentID, @CourseFee, 0, 1, NULL, @UserID, GETDATE());", conn, tran))
                        {
                            cmdInsertPayment.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = newCourseStudentId;
                            cmdInsertPayment.Parameters.Add("@CourseFee", SqlDbType.Decimal).Value = courseFee;
                            cmdInsertPayment.Parameters.Add("@UserID", SqlDbType.Int).Value = (actorUserId == 0 ? userId : actorUserId);
                            cmdInsertPayment.ExecuteNonQuery();
                        }

                        if (suspendedCourseStudentId > 0)
                            MarkSuspendedAsCompletedIfPaid(suspendedCourseStudentId, conn, tran);

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }

                        try
                        {
                            LogHelper.Log(
                                actionType: "Create",
                                title: "Öğrenci kursa eklenemedi",
                                description:
                                    "CourseId: " + courseId +
                                    " | StudentUserId: " + userId +
                                    " | Hata: " + ex.Message,
                                entityType: "CourseStudent",
                                entityId: courseId,
                                isSuccess: false
                            );
                        }
                        catch { }

                        hfActiveTab.Value = "add-student-tab";
                        string msg = (ex.Message ?? "İşlem başarısız.").Replace("'", "\\'");
                        ClientScript.RegisterStartupScript(this.GetType(), "addErr",
                            $"Swal.fire('Hata','{msg}','error');", true);

                        LoadEnrolledStudents(courseId);
                        LoadAllStudents(courseId);
                        if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime dtAttY))
                            LoadCourseAttendance(courseId, dtAttY.Date);

                        return;
                    }
                }
            }

            try
            {
                string studentName = "";
                using (SqlConnection logConn = new SqlConnection(connStr))
                using (SqlCommand logCmd = new SqlCommand("SELECT ISNULL(FirstName + ' ' + Surname, '') FROM Users WHERE UserID=@UserID;", logConn))
                {
                    logCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    logConn.Open();
                    object studentObj = logCmd.ExecuteScalar();
                    studentName = studentObj == null || studentObj == DBNull.Value ? "" : studentObj.ToString().Trim();
                }

                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Create",
                    title: "Öğrenci kursa eklendi",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Öğrenci: " + SafeText(studentName) +
                        " | StudentUserId: " + userId +
                        " | Başlangıç: " + startDateTime.ToString("yyyy-MM-dd HH:mm") +
                        " | Bitiş: " + endDateTime.ToString("yyyy-MM-dd HH:mm") +
                        " | Ders Sayısı: " + durationTime +
                        " | Askıdan devam: " + (suspendedCourseStudentId > 0 ? "Evet" : "Hayır"),
                    entityType: "CourseStudent",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            try { SyncExpiredStudentsToSuspended(courseId); } catch { }
            try { SyncSuspendedPaidToCompleted(courseId); } catch { }

            LoadEnrolledStudents(courseId);
            LoadAllStudents(courseId);
            if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime dtAtt))
                LoadCourseAttendance(courseId, dtAtt.Date);

            hfActiveTab.Value = "add-student-tab";
            ClientScript.RegisterStartupScript(this.GetType(), "addOk",
                "Swal.fire('Başarılı','Öğrenci kursa eklendi.','success');", true);
        }

        private void LoadAllStudents(int courseId, string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
;WITH LastForCourse AS (
    SELECT
        cs.UserID,
        cs.CourseStudentID,
        cs.CourseStatus,
        cs.EndDate,
        ROW_NUMBER() OVER (
            PARTITION BY cs.UserID 
            ORDER BY ISNULL(cs.EndDate,'19000101') DESC, cs.CourseStudentID DESC
        ) AS rn
    FROM CourseStudents cs
    WHERE cs.CourseID=@CourseID
),
Susp AS (
    SELECT
        lf.UserID,
        lf.CourseStudentID AS SuspendedCourseStudentID,
        lf.EndDate AS SuspendedEndDate,
        CASE 
            WHEN lf.EndDate IS NOT NULL 
             AND CAST(lf.EndDate AS date) < CAST(GETDATE() AS date)
             AND lf.CourseStatus = N'Askıda'
            THEN 1 ELSE 0
        END AS IsSuspended
    FROM LastForCourse lf
    WHERE lf.rn = 1
)
SELECT 
    u.UserID, u.FirstName, u.Surname, u.Email, u.Phone, u.ProfilePic,
    ISNULL(s.IsSuspended,0) AS IsSuspended,
    s.SuspendedCourseStudentID,
    s.SuspendedEndDate,
    (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS SuspendedRemainingDebt,
    CASE WHEN ISNULL(s.IsSuspended,0)=1 AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0 THEN 1 ELSE 0 END AS ShowCompletePayment
FROM Users u
LEFT JOIN Susp s ON s.UserID = u.UserID
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = s.SuspendedCourseStudentID
WHERE u.Roles='Student' AND u.Status='Active'
AND u.UserID NOT IN (
    SELECT UserID
    FROM CourseStudents
    WHERE CourseID=@CourseID AND CourseStatus = N'Aktif'
)";

                if (!string.IsNullOrEmpty(searchTerm))
                    query += " AND (u.FirstName + ' ' + u.Surname LIKE @Search OR u.Surname + ' ' + u.FirstName LIKE @Search)";

                query += @"
ORDER BY ISNULL(s.IsSuspended,0) DESC,
         ISNULL(s.SuspendedEndDate,'19000101') DESC,
         u.FirstName;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                    if (!string.IsNullOrEmpty(searchTerm))
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = "%" + searchTerm + "%";

                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    rptAllStudents.DataSource = dt;
                    rptAllStudents.DataBind();
                    lblNoAvailableStudents.Visible = dt.Rows.Count == 0;
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.edit"))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noPermEdit",
                    "Swal.fire('Yetkisiz İşlem','Bu işlem için yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;
            if (!Page.IsValid) return;

            CourseLogModel oldCourse = GetCourseLogModel(courseId);

            string selectedDays = "";
            if (chkMonday.Checked) selectedDays += "Monday,";
            if (chkTuesday.Checked) selectedDays += "Tuesday,";
            if (chkWednesday.Checked) selectedDays += "Wednesday,";
            if (chkThursday.Checked) selectedDays += "Thursday,";
            if (chkFriday.Checked) selectedDays += "Friday,";
            if (chkSaturday.Checked) selectedDays += "Saturday,";
            if (chkSunday.Checked) selectedDays += "Sunday,";
            if (selectedDays.EndsWith(",")) selectedDays = selectedDays.Substring(0, selectedDays.Length - 1);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE Courses SET
    CourseName=@CourseName,
    StartDate=@StartDate,
    EndDate=@EndDate,
    CourseDays=@CourseDays,
    UserID=@UserID,
    Description=@Description,
    StudentLimit=@StudentLimit,
    CourseGoal=@CourseGoal,
    Fee=@Fee,
    Duration=@Duration,
    Level=@Level
WHERE CourseID=@CourseID;", conn))
                {
                    cmd.Parameters.Add("@CourseName", SqlDbType.NVarChar, 200).Value = txtCourseName.Text.Trim();
                    cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(txtStartDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtStartDate.Text).Date;
                    cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(txtEndDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtEndDate.Text).Date;
                    cmd.Parameters.Add("@CourseDays", SqlDbType.NVarChar, 200).Value = selectedDays;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = string.IsNullOrWhiteSpace(ddlInstructor.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddlInstructor.SelectedValue);
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object)(txtDescription.Text.Trim() ?? "") ?? DBNull.Value;
                    cmd.Parameters.Add("@StudentLimit", SqlDbType.Int).Value = int.Parse(txtStudentLimit.Text);
                    cmd.Parameters.Add("@CourseGoal", SqlDbType.NVarChar).Value = (object)(txtCourseGoal.Text.Trim() ?? "") ?? DBNull.Value;
                    cmd.Parameters.Add("@Fee", SqlDbType.Decimal).Value = decimal.Parse(txtFee.Text, CultureInfo.InvariantCulture);
                    cmd.Parameters.Add("@Duration", SqlDbType.NVarChar, 100).Value = txtDuration.Text.Trim();
                    cmd.Parameters.Add("@Level", SqlDbType.NVarChar, 50).Value = ddlLevel.SelectedValue;
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                CourseLogModel newCourse = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Update",
                    title: "Kurs güncellendi",
                    description:
                        "Kurs: " + SafeText(newCourse != null ? newCourse.CourseName : (oldCourse != null ? oldCourse.CourseName : "")) +
                        " | Eski Eğitmen: " + SafeText(oldCourse != null ? oldCourse.InstructorName : "") +
                        " | Yeni Eğitmen: " + SafeText(newCourse != null ? newCourse.InstructorName : "") +
                        " | Eski Günler: " + SafeText(oldCourse != null ? oldCourse.Days : "") +
                        " | Yeni Günler: " + SafeText(newCourse != null ? newCourse.Days : "") +
                        " | Eski Seviye: " + SafeText(oldCourse != null ? oldCourse.Level : "") +
                        " | Yeni Seviye: " + SafeText(newCourse != null ? newCourse.Level : "") +
                        " | Eski Ücret: " + SafeText(oldCourse != null ? oldCourse.Fee : "") +
                        " | Yeni Ücret: " + SafeText(newCourse != null ? newCourse.Fee : "") +
                        " | Eski Limit: " + SafeText(oldCourse != null ? oldCourse.StudentLimit : "") +
                        " | Yeni Limit: " + SafeText(newCourse != null ? newCourse.StudentLimit : ""),
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: true
                );

                string script = "alert('Kurs başarıyla güncellendi!'); window.location='course-list.aspx';";
                ClientScript.RegisterStartupScript(this.GetType(), "UpdateAlert", script, true);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Kurs güncellenemedi",
                    description:
                        "CourseId: " + courseId +
                        " | Hata: " + ex.Message,
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: false
                );

                string msg = HttpUtility.JavaScriptStringEncode(ex.Message ?? "İşlem başarısız.");
                ClientScript.RegisterStartupScript(this.GetType(), "UpdateErr",
                    $"Swal.fire('Hata','{msg}','error');", true);
            }
        }

        protected void rptEnrolledStudents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "extendStudent" && !PermissionHelper.Has("action.course.extend"))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noPermExtendStudent",
                    "Swal.fire('Yetkisiz İşlem','Kurs uzatma yetkiniz yok.','error');", true);
                return;
            }

            if (e.CommandName == "paymentDetails" && !PermissionHelper.Has("action.course.payment_details"))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noPermPaymentDetails",
                    "Swal.fire('Yetkisiz İşlem','Ödeme detayını görüntüleme yetkiniz yok.','error');", true);
                return;
            }

            if (e.CommandName == "removeStudent" && !PermissionHelper.Has("action.course.student_remove"))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noPermRemoveStudent",
                    "Swal.fire('Yetkisiz İşlem','Öğrenciyi kurstan çıkarma yetkiniz yok.','error');", true);
                return;
            }

            if (e.CommandName == "studentProgress" && !PermissionHelper.Has("action.course.student_progress"))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noPermStudentProgress",
                    "Swal.fire('Yetkisiz İşlem','Öğrenci gelişimini görüntüleme yetkiniz yok.','error');", true);
                return;
            }

            if (e.CommandName == "extendStudent")
            {
                int courseStudentID = Convert.ToInt32(e.CommandArgument);
                Response.Redirect(ResolveUrl("~/member/payment-details.aspx?coursestudentid=" + courseStudentID));
                return;
            }

            if (e.CommandName == "removeStudent")
            {
                int courseStudentID = Convert.ToInt32(e.CommandArgument);
                CourseStudentLogModel removedInfoBefore = GetCourseStudentLogModel(courseStudentID);

                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        decimal remainingDebt = 0m;
                        using (SqlCommand cmdDebt = new SqlCommand(@"
SELECT ISNULL(cp.CourseFee, 0) - ISNULL(cp.PaidAmount, 0) AS RemainingDebt
FROM CourseStudents cs
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStudentID = @ID;", conn))
                        {
                            cmdDebt.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                            object debtObj = cmdDebt.ExecuteScalar();
                            remainingDebt = (debtObj == null || debtObj == DBNull.Value) ? 0m : Convert.ToDecimal(debtObj);
                        }

                        if (remainingDebt > 0)
                        {
                            string warn = @"
Swal.fire({
  title: 'Ödeme Tamamlanmamış!',
  text: 'Öğrenciyi kurstan çıkarmak için ödemesi tamamlanmış olması gerekmektedir, lütfen ödeme işlemini sonuçlandırın.',
  icon: 'warning',
  confirmButtonText: 'Tamam'
});";
                            ClientScript.RegisterStartupScript(this.GetType(), "paymentNotFinished", warn, true);
                            return;
                        }

                        using (SqlTransaction tran = conn.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmdS = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Pasif',
    LeftDate = GETDATE(),
    EndReason = N'Mistake',
    Note = CASE
            WHEN Note IS NULL OR LTRIM(RTRIM(Note)) = ''
              THEN N'Kurstan hatalı ekleme sebebi ile çıkartılmıştır'
            ELSE Note + N' | ' + N'Kurstan hatalı ekleme sebebi ile çıkartılmıştır'
          END
WHERE CourseStudentID=@ID;", conn, tran))
                                {
                                    cmdS.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                    int rS = cmdS.ExecuteNonQuery();
                                    if (rS <= 0)
                                        throw new Exception("CourseStudents kaydı bulunamadı.");
                                }

                                using (SqlCommand cmdP = new SqlCommand(@"
UPDATE CoursePayments
SET PaymentStatus = 2
WHERE CourseStudentID=@ID;", conn, tran))
                                {
                                    cmdP.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                    cmdP.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdH = new SqlCommand(@"
UPDATE CoursePaymentHistory
SET PaymentStatus = 2
WHERE CourseStudentID=@ID;", conn, tran))
                                {
                                    cmdH.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                    cmdH.ExecuteNonQuery();
                                }

                                tran.Commit();
                            }
                            catch
                            {
                                tran.Rollback();
                                throw;
                            }
                        }
                    }

                    string courseIdStr = Request.QueryString["courseid"];
                    if (int.TryParse(courseIdStr, out int courseId))
                    {
                        try { SyncExpiredStudentsToSuspended(courseId); } catch { }
                        try { SyncSuspendedPaidToCompleted(courseId); } catch { }

                        LoadEnrolledStudents(courseId);
                        LoadAllStudents(courseId);

                        if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime dtAtt))
                            LoadCourseAttendance(courseId, dtAtt.Date);
                    }

                    try
                    {
                        LogHelper.Log(
                            actionType: "Update",
                            title: "Öğrenci kurstan çıkarıldı",
                            description:
                                "Kurs: " + SafeText(removedInfoBefore != null ? removedInfoBefore.CourseName : "") +
                                " | Öğrenci: " + SafeText(removedInfoBefore != null ? removedInfoBefore.StudentName : "") +
                                " | CourseStudentId: " + courseStudentID +
                                " | İşlem: Aktif -> Pasif",
                            entityType: "CourseStudent",
                            entityId: courseStudentID,
                            isSuccess: true
                        );
                    }
                    catch { }

                    ClientScript.RegisterStartupScript(this.GetType(), "removedOk",
                        "Swal.fire('Başarılı','Öğrenci kurstan çıkarıldı (Pasif) ve not/EndReason işlendi.','success');", true);
                }
                catch (Exception ex)
                {
                    try
                    {
                        LogHelper.Log(
                            actionType: "Update",
                            title: "Öğrenci kurstan çıkarılamadı",
                            description:
                                "CourseStudentId: " + courseStudentID +
                                " | Hata: " + ex.Message,
                            entityType: "CourseStudent",
                            entityId: courseStudentID,
                            isSuccess: false
                        );
                    }
                    catch { }

                    string msg = (ex.Message ?? "").Replace("'", "\\'");
                    ClientScript.RegisterStartupScript(this.GetType(), "removedErr",
                        $"Swal.fire('Hata','İşlem başarısız: {msg}','error');", true);
                }

                return;
            }

            if (e.CommandName == "paymentDetails")
            {
                int courseStudentID = Convert.ToInt32(e.CommandArgument);
                Response.Redirect(ResolveUrl("~/member/payment-details.aspx?coursestudentid=" + courseStudentID));
                return;
            }

            if (e.CommandName == "studentProgress")
            {
                int studentUserId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect(ResolveUrl("~/member/studentprogress.aspx?id=" + studentUserId));
                return;
            }
        }

        protected void btnSearchStudent_Click(object sender, EventArgs e)
        {
            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            string searchTerm = txtSearchStudent.Text.Trim();
            LoadAllStudents(courseId, searchTerm);
        }

        protected void btnLoadAttendance_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("page.member_attendance.view"))
            {
                hfActiveTab.Value = "students-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermAttendanceTab",
                    "Swal.fire('Yetkisiz İşlem','Devamsızlık ekranını görüntüleme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                selectedDate = DateTime.Now.Date;

            LoadCourseAttendance(courseId, selectedDate.Date);
            hfActiveTab.Value = "attendance-tab";
        }

        private List<DayOfWeek> GetCourseDays(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT CourseDays FROM Courses WHERE CourseID=@ID;", conn))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseId;
                conn.Open();
                object o = cmd.ExecuteScalar();
                string days = (o == null || o == DBNull.Value) ? "" : o.ToString();
                return ParseCourseDaysToDayOfWeekList(days);
            }
        }

        private bool IsNormalCourseDay(int courseId, DateTime date, List<DayOfWeek> cachedCourseDays = null)
        {
            var courseDays = cachedCourseDays ?? GetCourseDays(courseId);
            if (courseDays == null || courseDays.Count == 0) return true;
            return courseDays.Contains(date.DayOfWeek);
        }

        private Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> GetCourseSessionOverrides(int courseId, DateTime start, DateTime end)
        {
            var dict = new Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)>();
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
                        bool isMakeup = (stype == 1);
                        dict[d] = (isCancelled, isMakeup);
                    }
                }
            }

            return dict;
        }

        private (bool IsCancelled, bool IsMakeup, bool HasRow) GetCourseSessionOverride(int courseId, DateTime date)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 IsCancelled, SessionType
FROM CourseSessions
WHERE CourseID=@CourseID AND SessionDate=@D;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@D", SqlDbType.Date).Value = date.Date;

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        return (false, false, false);

                    bool isCancelled = rd["IsCancelled"] != DBNull.Value && Convert.ToBoolean(rd["IsCancelled"]);
                    byte stype = rd["SessionType"] != DBNull.Value ? Convert.ToByte(rd["SessionType"]) : (byte)0;
                    bool isMakeup = (stype == 1);

                    return (isCancelled, isMakeup, true);
                }
            }
        }

        private bool IsSessionScheduled(int courseId, DateTime date, List<DayOfWeek> courseDays, Dictionary<DateTime, (bool IsCancelled, bool IsMakeup)> sessionMap)
        {
            bool normal = IsNormalCourseDay(courseId, date, courseDays);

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

        private Dictionary<int, HashSet<DateTime>> GetAbsentDatesForCourseStudents(List<int> courseStudentIds, DateTime start, DateTime end)
        {
            var dict = new Dictionary<int, HashSet<DateTime>>();
            if (courseStudentIds == null || courseStudentIds.Count == 0) return dict;
            if (end < start) return dict;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                var sb = new StringBuilder();
                sb.Append(@"
SELECT CourseStudentID, CAST(AbsentDate AS date) AS AbsentDate
FROM StudentAttendance
WHERE Status = 0
  AND CAST(AbsentDate AS date) BETWEEN @S AND @E
  AND CourseStudentID IN (");

                for (int i = 0; i < courseStudentIds.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append("@cs" + i);
                }
                sb.Append(");");

                using (SqlCommand cmd = new SqlCommand(sb.ToString(), conn))
                {
                    cmd.Parameters.Add("@S", SqlDbType.Date).Value = start.Date;
                    cmd.Parameters.Add("@E", SqlDbType.Date).Value = end.Date;

                    for (int i = 0; i < courseStudentIds.Count; i++)
                        cmd.Parameters.Add("@cs" + i, SqlDbType.Int).Value = courseStudentIds[i];

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            int csid = Convert.ToInt32(rd["CourseStudentID"]);
                            DateTime d = Convert.ToDateTime(rd["AbsentDate"]).Date;

                            if (!dict.TryGetValue(csid, out var set))
                            {
                                set = new HashSet<DateTime>();
                                dict[csid] = set;
                            }
                            set.Add(d);
                        }
                    }
                }
            }

            return dict;
        }

        private void LoadCourseAttendance(int courseId, DateTime date)
        {
            TimeSpan courseStartTime = GetCourseStartTime(courseId);

            DateTime today = DateTime.Now.Date;
            bool isFuture = date.Date > today;
            DateTime countUntil = isFuture ? today : date.Date;

            DateTime sessionStartSelected = date.Date.Add(courseStartTime);

            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string q = @"
SELECT 
    cs.CourseStudentID,
    u.UserID AS StudentUserID,
    u.FirstName,
    u.Surname,
    u.Phone,
    u.ProfilePic,

    cs.EnrollmentDate,
    cs.StartDate AS StudentStartDate,
    cs.EndDate   AS StudentEndDate,
    cs.CourseDurationTime,

    CASE WHEN sa.AttendanceID IS NULL THEN 0 ELSE 1 END AS IsAbsent
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
LEFT JOIN StudentAttendance sa 
    ON sa.CourseStudentID = cs.CourseStudentID
   AND sa.Status = 0
   AND CAST(sa.AbsentDate AS date) = @D
WHERE cs.CourseID = @CourseID
  AND cs.CourseStatus = N'Aktif'
ORDER BY u.FirstName, u.Surname;";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                    cmd.Parameters.Add("@D", SqlDbType.Date).Value = date.Date;

                    DataTable dt = new DataTable();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                        dt.Load(rd);

                    if (!dt.Columns.Contains("CanEdit")) dt.Columns.Add("CanEdit", typeof(int));
                    if (!dt.Columns.Contains("StatusBadgeHtml")) dt.Columns.Add("StatusBadgeHtml", typeof(string));

                    if (!dt.Columns.Contains("EnrollmentDateText")) dt.Columns.Add("EnrollmentDateText", typeof(string));
                    if (!dt.Columns.Contains("AttendedCount")) dt.Columns.Add("AttendedCount", typeof(int));
                    if (!dt.Columns.Contains("AbsentCount")) dt.Columns.Add("AbsentCount", typeof(int));
                    if (!dt.Columns.Contains("AbsentDatesText")) dt.Columns.Add("AbsentDatesText", typeof(string));
                    if (!dt.Columns.Contains("AttendedDatesText")) dt.Columns.Add("AttendedDatesText", typeof(string));
                    if (!dt.Columns.Contains("IsAbsentUi")) dt.Columns.Add("IsAbsentUi", typeof(int));

                    var courseStudentIds = dt.AsEnumerable()
                                            .Select(r => Convert.ToInt32(r["CourseStudentID"]))
                                            .Distinct()
                                            .ToList();

                    DateTime minStart = today;
                    foreach (DataRow r in dt.Rows)
                    {
                        DateTime? enrDT = (r["EnrollmentDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r["EnrollmentDate"]);
                        DateTime? stDT = (r["StudentStartDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r["StudentStartDate"]);

                        DateTime? studentStartDT = ResolveStudentStartDateTime(enrDT, stDT, courseStartTime);

                        if (studentStartDT.HasValue && studentStartDT.Value.Date < minStart)
                            minStart = studentStartDT.Value.Date;
                    }
                    if (minStart > countUntil) minStart = countUntil;

                    DateTime sessionUntil = (date.Date > countUntil.Date) ? date.Date : countUntil.Date;

                    var sessionMap = GetCourseSessionOverrides(courseId, minStart, sessionUntil);
                    var absentMap = GetAbsentDatesForCourseStudents(courseStudentIds, minStart, countUntil);

                    bool selectedCancelled = sessionMap.TryGetValue(date.Date, out var ovSel) ? ovSel.IsCancelled : false;
                    bool selectedMakeup = sessionMap.TryGetValue(date.Date, out ovSel) ? ovSel.IsMakeup : false;

                    bool selectedScheduled = IsSessionScheduled(courseId, date, courseDays, sessionMap);

                    var scheduledDatesAll = BuildScheduledDates(courseId, minStart, countUntil, courseDays, sessionMap);
                    var scheduledSetAll = new HashSet<DateTime>(scheduledDatesAll);

                    foreach (DataRow r in dt.Rows)
                    {
                        int courseStudentId = Convert.ToInt32(r["CourseStudentID"]);
                        int isAbsentFlag = Convert.ToInt32(r["IsAbsent"]);

                        DateTime? enrDT = (r["EnrollmentDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r["EnrollmentDate"]);
                        DateTime? stDT = (r["StudentStartDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r["StudentStartDate"]);
                        DateTime? enDT = (r["StudentEndDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r["StudentEndDate"]);

                        DateTime? studentStartDT = ResolveStudentStartDateTime(enrDT, stDT, courseStartTime);

                        bool beforeStart = studentStartDT.HasValue && sessionStartSelected < studentStartDT.Value;
                        bool afterEnd = enDT.HasValue && date.Date > enDT.Value.Date;

                        int canEdit = (selectedScheduled && !isFuture && !beforeStart && !afterEnd) ? 1 : 0;
                        r["CanEdit"] = canEdit;

                        string badge;

                        if (beforeStart)
                        {
                            badge = "<span class='badge bg-secondary'>HENÜZ BAŞLAMADI</span>";
                            isAbsentFlag = 0;
                        }
                        else if (afterEnd)
                        {
                            badge = "<span class='badge bg-secondary'>PAKET BİTTİ</span>";
                            isAbsentFlag = 0;
                        }
                        else if (selectedCancelled)
                        {
                            badge = "<span class='badge bg-dark'>DERS İPTAL</span>";
                            isAbsentFlag = 0;
                        }
                        else if (!selectedScheduled)
                        {
                            badge = "<span class='badge bg-secondary'>DERS YOK</span>";
                        }
                        else
                        {
                            if (isAbsentFlag == 1)
                                badge = "<span class='badge bg-danger'>DERSE KATILMADI</span>";
                            else
                                badge = isFuture
                                    ? "<span class='badge bg-light text-dark'>DERS HENÜZ YAPILMADI</span>"
                                    : "<span class='badge bg-success'>DERSE KATILDI</span>";

                            if (selectedMakeup)
                                badge += " <span class='badge bg-info ms-1'>TELAFİ</span>";
                        }

                        r["StatusBadgeHtml"] = badge;

                        int scheduled = 0;
                        int absent = 0;
                        int attended = 0;

                        var absentDates = new List<DateTime>();
                        var attendedDates = new List<DateTime>();

                        if (studentStartDT.HasValue)
                        {
                            DateTime baseStart = studentStartDT.Value.Date;

                            DateTime endLimit = countUntil.Date;
                            if (enDT.HasValue && enDT.Value.Date < endLimit)
                                endLimit = enDT.Value.Date;

                            DateTime countingStartDate = AdjustCountingStartDate(baseStart, studentStartDT, courseStartTime);

                            if (endLimit >= countingStartDate)
                            {
                                scheduled = CountDatesInRange(scheduledDatesAll, countingStartDate, endLimit);

                                absentMap.TryGetValue(courseStudentId, out HashSet<DateTime> absentSet);
                                if (absentSet == null) absentSet = new HashSet<DateTime>();

                                foreach (var ad in absentSet)
                                {
                                    if (ad < countingStartDate || ad > endLimit) continue;
                                    if (!scheduledSetAll.Contains(ad)) continue;
                                    absent++;
                                    absentDates.Add(ad.Date);
                                }
                                absentDates.Sort();

                                int left = LowerBound(scheduledDatesAll, countingStartDate);
                                int right = UpperBound(scheduledDatesAll, endLimit);

                                for (int i = left; i < right; i++)
                                {
                                    DateTime sd = scheduledDatesAll[i].Date;
                                    if (absentSet.Contains(sd)) continue;
                                    attendedDates.Add(sd);
                                }

                                attended = scheduled - absent;
                                if (attended < 0) attended = 0;
                            }
                        }

                        r["EnrollmentDateText"] = enrDT.HasValue ? enrDT.Value.ToString("dd.MM.yyyy HH:mm") : "-";
                        r["AttendedCount"] = attended;
                        r["AbsentCount"] = absent;

                        r["AbsentDatesText"] = (absentDates.Count > 0)
                            ? string.Join(", ", absentDates.Select(x => x.ToString("dd.MM.yyyy")))
                            : "-";

                        r["AttendedDatesText"] = (attendedDates.Count > 0)
                            ? string.Join(", ", attendedDates.Select(x => x.ToString("dd.MM.yyyy")))
                            : "-";

                        r["IsAbsentUi"] = (beforeStart || afterEnd || selectedCancelled || !selectedScheduled) ? 0 : Convert.ToInt32(r["IsAbsent"]);
                    }

                    rptAttendanceStudents.DataSource = dt;
                    rptAttendanceStudents.DataBind();

                    lblNoAttendanceStudents.Visible = dt.Rows.Count == 0;

                    int absentCount = dt.AsEnumerable().Count(x =>
                    {
                        bool isAbs = Convert.ToInt32(x["IsAbsent"]) == 1;
                        if (!isAbs) return false;

                        DateTime? enrDT = (x["EnrollmentDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(x["EnrollmentDate"]);
                        DateTime? stDT = (x["StudentStartDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(x["StudentStartDate"]);
                        DateTime? enDT = (x["StudentEndDate"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(x["StudentEndDate"]);

                        DateTime? studentStartDT = ResolveStudentStartDateTime(enrDT, stDT, courseStartTime);

                        bool beforeStart = studentStartDT.HasValue && sessionStartSelected < studentStartDT.Value;
                        bool afterEnd = enDT.HasValue && date.Date > enDT.Value.Date;

                        if (beforeStart || afterEnd) return false;
                        if (selectedCancelled) return false;
                        if (!selectedScheduled) return false;

                        return true;
                    });

                    lblAbsentCount.Text = absentCount.ToString();
                }
            }
        }

        protected void rptAttendanceStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var chk = e.Item.FindControl("chkAbsent") as CheckBox;
            var hfCanEdit = e.Item.FindControl("hfCanEdit") as HiddenField;

            if (chk == null || hfCanEdit == null) return;

            chk.Enabled = (hfCanEdit.Value == "1");

            if (!chk.Enabled)
                chk.InputAttributes["style"] = "opacity:.6; cursor:not-allowed;";
        }

        protected void btnSaveCourseAttendance_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.attendance_save"))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermAttendanceSave",
                    "Swal.fire('Yetkisiz İşlem','Devamsızlık kaydetme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                selectedDate = DateTime.Now.Date;

            DateTime today = DateTime.Now.Date;

            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();
            var sessionMap = GetCourseSessionOverrides(courseId, selectedDate.Date, selectedDate.Date);

            bool selectedScheduled = IsSessionScheduled(courseId, selectedDate.Date, courseDays, sessionMap);
            bool selectedCancelled = sessionMap.TryGetValue(selectedDate.Date, out var ov) ? ov.IsCancelled : false;

            if (selectedCancelled)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "attCancelled",
                    "Swal.fire('Uyarı','Bu ders iptal edilmiş. Yoklama işlenemez.','warning');", true);
                LoadCourseAttendance(courseId, selectedDate.Date);
                return;
            }

            if (!selectedScheduled)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "attNoSession",
                    "Swal.fire('Uyarı','Seçilen tarihte ders yok. (Telafi eklemek istersen Telafi butonunu kullan)','warning');", true);
                LoadCourseAttendance(courseId, selectedDate.Date);
                return;
            }

            if (selectedDate.Date > today)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "attFuture",
                    "Swal.fire('Uyarı','Gelecek tarih için devamsızlık işaretlenemez.','warning');", true);
                LoadCourseAttendance(courseId, selectedDate.Date);
                return;
            }

            int actorUserId = CurrentUserId;
            string createdByText = actorUserId > 0 ? ("UserID:" + actorUserId) : "System Admin";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (RepeaterItem item in rptAttendanceStudents.Items)
                        {
                            HiddenField hfStudent = item.FindControl("hfStudentUserID") as HiddenField;
                            HiddenField hfCourseStudent = item.FindControl("hfCourseStudentID") as HiddenField;
                            HiddenField hfCanEdit = item.FindControl("hfCanEdit") as HiddenField;
                            CheckBox chk = item.FindControl("chkAbsent") as CheckBox;

                            if (hfStudent == null || hfCourseStudent == null || hfCanEdit == null || chk == null) continue;
                            if (hfCanEdit.Value != "1") continue;

                            if (!int.TryParse(hfStudent.Value, out int studentUserId)) continue;
                            if (!int.TryParse(hfCourseStudent.Value, out int courseStudentId)) continue;

                            int existingId = 0;
                            using (SqlCommand cmdExists = new SqlCommand(@"
SELECT TOP 1 AttendanceID
FROM StudentAttendance
WHERE CourseStudentID=@CourseStudentID
  AND Status=0
  AND CAST(AbsentDate AS date)=@D;", conn, tran))
                            {
                                cmdExists.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                                cmdExists.Parameters.Add("@D", SqlDbType.Date).Value = selectedDate.Date;
                                object o2 = cmdExists.ExecuteScalar();
                                existingId = (o2 == null || o2 == DBNull.Value) ? 0 : Convert.ToInt32(o2);
                            }

                            if (chk.Checked)
                            {
                                if (existingId == 0)
                                {
                                    using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO StudentAttendance (UserID, CourseStudentID, AbsentDate, CreatedAt, CreatedBy, Status)
VALUES (@UserID, @CourseStudentID, @AbsentDate, GETDATE(), @CreatedBy, 0);", conn, tran))
                                    {
                                        cmdIns.Parameters.Add("@UserID", SqlDbType.Int).Value = studentUserId;
                                        cmdIns.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                                        cmdIns.Parameters.Add("@AbsentDate", SqlDbType.Date).Value = selectedDate.Date;
                                        cmdIns.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 200).Value = createdByText;
                                        cmdIns.ExecuteNonQuery();
                                    }
                                }
                            }
                            else
                            {
                                if (existingId > 0)
                                {
                                    using (SqlCommand cmdDel = new SqlCommand(@"
DELETE FROM StudentAttendance
WHERE AttendanceID=@ID;", conn, tran))
                                    {
                                        cmdDel.Parameters.Add("@ID", SqlDbType.Int).Value = existingId;
                                        cmdDel.ExecuteNonQuery();
                                    }
                                }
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
            }

            try
            {
                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Update",
                    title: "Kurs yoklaması kaydedildi",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Tarih: " + selectedDate.ToString("yyyy-MM-dd") +
                        " | İşlem: Devamsızlık kaydı güncellendi",
                    entityType: "Attendance",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            LoadCourseAttendance(courseId, selectedDate.Date);
            hfActiveTab.Value = "attendance-tab";

            ClientScript.RegisterStartupScript(this.GetType(), "attOk",
                "Swal.fire('Başarılı','Devamsızlık kaydedildi.','success');", true);
        }

        private void UpsertCourseSession(int courseId, DateTime date, byte sessionType, bool isCancelled, string note, string createdBy)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM CourseSessions WHERE CourseID=@CourseID AND SessionDate=@D)
BEGIN
    UPDATE CourseSessions
    SET SessionType=@T,
        IsCancelled=@C,
        Note=@N,
        CreatedAt=GETDATE(),
        CreatedBy=@By
    WHERE CourseID=@CourseID AND SessionDate=@D;
END
ELSE
BEGIN
    INSERT INTO CourseSessions (CourseID, SessionDate, SessionType, IsCancelled, Note, CreatedAt, CreatedBy)
    VALUES (@CourseID, @D, @T, @C, @N, GETDATE(), @By);
END", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@D", SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@T", SqlDbType.TinyInt).Value = sessionType;
                cmd.Parameters.Add("@C", SqlDbType.Bit).Value = isCancelled ? 1 : 0;
                cmd.Parameters.Add("@N", SqlDbType.NVarChar).Value = (object)(note ?? "") ?? DBNull.Value;
                cmd.Parameters.Add("@By", SqlDbType.NVarChar, 200).Value = (object)(createdBy ?? "") ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void DeleteCourseSession(int courseId, DateTime date)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
DELETE FROM CourseSessions
WHERE CourseID=@CourseID AND SessionDate=@D;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@D", SqlDbType.Date).Value = date.Date;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Dictionary<DateTime, (byte SessionType, bool IsCancelled, string Note)> GetCourseSessionsRaw(int courseId, DateTime start, DateTime end)
        {
            var dict = new Dictionary<DateTime, (byte SessionType, bool IsCancelled, string Note)>();
            if (end < start) return dict;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT SessionDate, SessionType, IsCancelled, Note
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
                        byte stype = rd["SessionType"] != DBNull.Value ? Convert.ToByte(rd["SessionType"]) : (byte)0;
                        bool isCancelled = rd["IsCancelled"] != DBNull.Value && Convert.ToBoolean(rd["IsCancelled"]);
                        string note = rd["Note"] == DBNull.Value ? "" : (rd["Note"].ToString() ?? "");
                        dict[d] = (stype, isCancelled, note);
                    }
                }
            }

            return dict;
        }

        private string GetDayShortTR(DayOfWeek dow)
        {
            switch (dow)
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

        private string BuildSessionDisplayText(DateTime d, TimeSpan courseStartTime, bool isMakeup, bool isCancelled, string note)
        {
            string day = GetDayShortTR(d.DayOfWeek);
            string dateText = d.ToString("dd.MM.yyyy") + " (" + day + ")";

            string timeText = "";
            if (!string.IsNullOrWhiteSpace(note))
            {
                timeText = note.Trim();
            }
            else
            {
                if (courseStartTime != TimeSpan.Zero)
                    timeText = courseStartTime.ToString(@"hh\:mm");
            }

            string tag = isMakeup ? "TELAFİ" : "NORMAL";
            if (isCancelled) tag = "İPTAL";

            if (!string.IsNullOrWhiteSpace(timeText))
                return $"{dateText} - {timeText} [{tag}]";

            return $"{dateText} [{tag}]";
        }

        private void BindCancelSessionCandidates(int courseId, DateTime from, DateTime to)
        {
            TimeSpan courseStartTime = GetCourseStartTime(courseId);
            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();

            var raw = GetCourseSessionsRaw(courseId, from, to);

            var items = new List<(DateTime Date, string Text)>();

            for (DateTime d = from.Date; d <= to.Date; d = d.AddDays(1))
            {
                bool normalDay = IsNormalCourseDay(courseId, d, courseDays);
                bool isMakeup = raw.TryGetValue(d, out var row) && row.SessionType == 1;

                if (!normalDay && !isMakeup) continue;

                bool isCancelled = raw.TryGetValue(d, out row) && row.IsCancelled;
                string note = raw.TryGetValue(d, out row) ? (row.Note ?? "") : "";

                string text = BuildSessionDisplayText(d, courseStartTime, isMakeup, isCancelled, note);
                items.Add((d, text));
            }

            cblCancelSessions.Items.Clear();
            foreach (var it in items)
            {
                var li = new ListItem(it.Text, it.Date.ToString("yyyy-MM-dd"));
                cblCancelSessions.Items.Add(li);
            }

            lblCancelInfo.Text = items.Count == 0
                ? "<span class='text-muted'>Seçilen aralıkta iptal/telafi yönetilecek ders bulunamadı.</span>"
                : $"<span class='text-muted'>Toplam {items.Count} ders bulundu. İptal veya geri alma için seçim yap.</span>";
        }

        private void BindMakeupSessionsDropdown(int courseId, DateTime from, DateTime to)
        {
            TimeSpan courseStartTime = GetCourseStartTime(courseId);
            var raw = GetCourseSessionsRaw(courseId, from, to);

            ddlMakeupSessions.Items.Clear();
            ddlMakeupSessions.Items.Add(new ListItem("Telafi dersi seçin", ""));

            var list = raw
                .Where(x => x.Value.SessionType == 1)
                .OrderBy(x => x.Key.Date)
                .ToList();

            foreach (var kv in list)
            {
                DateTime d = kv.Key.Date;
                string txt = BuildSessionDisplayText(d, courseStartTime, true, kv.Value.IsCancelled, kv.Value.Note);
                ddlMakeupSessions.Items.Add(new ListItem(txt, d.ToString("yyyy-MM-dd")));
            }
        }

        protected void btnLoadCancelSessions_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("page.member_attendance.view"))
            {
                hfActiveTab.Value = "students-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermLoadCancel",
                    "Swal.fire('Yetkisiz İşlem','Bu alanı görüntüleme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            DateTime from = DateTime.Now.Date;
            DateTime to = DateTime.Now.Date.AddDays(30);

            if (DateTime.TryParse(txtCancelFrom.Text, out DateTime f)) from = f.Date;
            if (DateTime.TryParse(txtCancelTo.Text, out DateTime t)) to = t.Date;

            if (to < from)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "badRange",
                    "Swal.fire('Uyarı','Bitiş tarihi başlangıçtan küçük olamaz.','warning');", true);
                return;
            }

            BindCancelSessionCandidates(courseId, from, to);
            BindMakeupSessionsDropdown(courseId, from, to);

            hfActiveTab.Value = "attendance-tab";
        }

        protected void btnApplyCancelSelected_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.session_cancel"))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermApplyCancel",
                    "Swal.fire('Yetkisiz İşlem','Ders iptal etme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            var selected = cblCancelSessions.Items.Cast<ListItem>().Where(x => x.Selected).ToList();
            if (selected.Count == 0)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noSelCancel",
                    "Swal.fire('Uyarı','İptal edilecek ders seçmedin.','warning');", true);
                return;
            }

            DateTime from = DateTime.Now.Date;
            DateTime to = DateTime.Now.Date.AddDays(30);
            if (DateTime.TryParse(txtCancelFrom.Text, out DateTime f)) from = f.Date;
            if (DateTime.TryParse(txtCancelTo.Text, out DateTime t)) to = t.Date;

            var raw = GetCourseSessionsRaw(courseId, from, to);
            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();

            string createdByText = CurrentUserId > 0 ? ("UserID:" + CurrentUserId) : "System Admin";

            foreach (var li in selected)
            {
                if (!DateTime.TryParse(li.Value, out DateTime d)) continue;
                d = d.Date;

                bool normalDay = IsNormalCourseDay(courseId, d, courseDays);
                byte stype = 0;
                string note = "Ders iptal edildi";

                if (raw.TryGetValue(d, out var row))
                {
                    stype = row.SessionType;
                    note = string.IsNullOrWhiteSpace(row.Note) ? note : row.Note;
                }
                else
                {
                    if (!normalDay)
                        continue;
                }

                UpsertCourseSession(courseId, d, stype, true, note, createdByText);
            }

            BindCancelSessionCandidates(courseId, from, to);
            BindMakeupSessionsDropdown(courseId, from, to);

            if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                LoadCourseAttendance(courseId, selectedDate.Date);

            try
            {
                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Update",
                    title: "Ders iptali uygulandı",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Seçili ders sayısı: " + selected.Count +
                        " | Aralık: " + from.ToString("yyyy-MM-dd") + " - " + to.ToString("yyyy-MM-dd"),
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            hfActiveTab.Value = "attendance-tab";
            ClientScript.RegisterStartupScript(this.GetType(), "cancelApplied",
                "Swal.fire('Başarılı','Seçilen dersler iptal edildi.','success');", true);
        }

        protected void btnRevertCancelSelected_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.session_cancel"))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermRevertCancel",
                    "Swal.fire('Yetkisiz İşlem','Ders iptalini geri alma yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            var selected = cblCancelSessions.Items.Cast<ListItem>().Where(x => x.Selected).ToList();
            if (selected.Count == 0)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noSelRevert",
                    "Swal.fire('Uyarı','Geri alınacak ders seçmedin.','warning');", true);
                return;
            }

            DateTime from = DateTime.Now.Date;
            DateTime to = DateTime.Now.Date.AddDays(30);
            if (DateTime.TryParse(txtCancelFrom.Text, out DateTime f)) from = f.Date;
            if (DateTime.TryParse(txtCancelTo.Text, out DateTime t)) to = t.Date;

            var raw = GetCourseSessionsRaw(courseId, from, to);
            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();
            string createdByText = CurrentUserId > 0 ? ("UserID:" + CurrentUserId) : "System Admin";

            foreach (var li in selected)
            {
                if (!DateTime.TryParse(li.Value, out DateTime d)) continue;
                d = d.Date;

                if (!raw.TryGetValue(d, out var row))
                    continue;

                bool isMakeup = row.SessionType == 1;

                if (isMakeup)
                {
                    UpsertCourseSession(courseId, d, 1, false, row.Note ?? "Telafi dersi", createdByText);
                }
                else
                {
                    DeleteCourseSession(courseId, d);
                }
            }

            BindCancelSessionCandidates(courseId, from, to);
            BindMakeupSessionsDropdown(courseId, from, to);

            if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                LoadCourseAttendance(courseId, selectedDate.Date);

            try
            {
                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Update",
                    title: "Ders iptali geri alındı",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Seçili ders sayısı: " + selected.Count +
                        " | Aralık: " + from.ToString("yyyy-MM-dd") + " - " + to.ToString("yyyy-MM-dd"),
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            hfActiveTab.Value = "attendance-tab";
            ClientScript.RegisterStartupScript(this.GetType(), "cancelReverted",
                "Swal.fire('Başarılı','Seçilen derslerin iptali geri alındı.','success');", true);
        }

        protected void btnAddMakeupSession_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.makeup_manage"))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermAddMakeup",
                    "Swal.fire('Yetkisiz İşlem','Telafi dersi ekleme yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            if (!DateTime.TryParse(txtMakeupDate.Text, out DateTime md))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "mkBadDate",
                    "Swal.fire('Uyarı','Telafi tarihi geçersiz.','warning');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMakeupStartTime.Text) || string.IsNullOrWhiteSpace(txtMakeupEndTime.Text))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "mkNeedTime",
                    "Swal.fire('Uyarı','Telafi için başlangıç ve bitiş saati gir.','warning');", true);
                return;
            }

            var courseDays = GetCourseDays(courseId) ?? new List<DayOfWeek>();
            bool normalDay = IsNormalCourseDay(courseId, md.Date, courseDays);
            if (normalDay)
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "mkNormalDay",
                    "Swal.fire('Uyarı','Bu tarih normal ders günü. Telafi dersi genelde ders olmayan güne eklenir.','warning');", true);
                return;
            }

            string note = (txtMakeupStartTime.Text.Trim() + "-" + txtMakeupEndTime.Text.Trim());
            string createdByText = CurrentUserId > 0 ? ("UserID:" + CurrentUserId) : "System Admin";

            UpsertCourseSession(courseId, md.Date, 1, false, note, createdByText);

            DateTime from = DateTime.Now.Date.AddDays(-7);
            DateTime to = DateTime.Now.Date.AddDays(90);
            BindMakeupSessionsDropdown(courseId, from, to);

            if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                LoadCourseAttendance(courseId, selectedDate.Date);

            try
            {
                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Create",
                    title: "Telafi dersi eklendi",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Tarih: " + md.Date.ToString("yyyy-MM-dd") +
                        " | Saat: " + txtMakeupStartTime.Text.Trim() + "-" + txtMakeupEndTime.Text.Trim(),
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            hfActiveTab.Value = "attendance-tab";
            ClientScript.RegisterStartupScript(this.GetType(), "mkAdded",
                "Swal.fire('Başarılı','Telafi dersi eklendi.','success');", true);
        }

        protected void btnRemoveMakeupSession_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.makeup_manage"))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "noPermRemoveMakeup",
                    "Swal.fire('Yetkisiz İşlem','Telafi dersi kaldırma yetkiniz yok.','error');", true);
                return;
            }

            string courseIdStr = Request.QueryString["courseid"];
            if (string.IsNullOrEmpty(courseIdStr) || !int.TryParse(courseIdStr, out int courseId)) return;

            if (string.IsNullOrWhiteSpace(ddlMakeupSessions.SelectedValue))
            {
                hfActiveTab.Value = "attendance-tab";
                ClientScript.RegisterStartupScript(this.GetType(), "mkNoSel",
                    "Swal.fire('Uyarı','Kaldırmak için bir telafi dersi seç.','warning');", true);
                return;
            }

            if (!DateTime.TryParse(ddlMakeupSessions.SelectedValue, out DateTime d))
                d = DateTime.Now.Date;

            DeleteCourseSession(courseId, d.Date);

            DateTime from = DateTime.Now.Date.AddDays(-7);
            DateTime to = DateTime.Now.Date.AddDays(90);
            BindMakeupSessionsDropdown(courseId, from, to);

            if (DateTime.TryParse(txtAttendanceDate.Text, out DateTime selectedDate))
                LoadCourseAttendance(courseId, selectedDate.Date);

            try
            {
                CourseLogModel courseInfo = GetCourseLogModel(courseId);

                LogHelper.Log(
                    actionType: "Delete",
                    title: "Telafi dersi kaldırıldı",
                    description:
                        "Kurs: " + SafeText(courseInfo != null ? courseInfo.CourseName : "") +
                        " | Tarih: " + d.Date.ToString("yyyy-MM-dd"),
                    entityType: "Course",
                    entityId: courseId,
                    isSuccess: true
                );
            }
            catch { }

            hfActiveTab.Value = "attendance-tab";
            ClientScript.RegisterStartupScript(this.GetType(), "mkRemoved",
                "Swal.fire('Başarılı','Telafi dersi kaldırıldı.','success');", true);
        }

        private CourseLogModel GetCourseLogModel(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    c.CourseID,
    ISNULL(c.CourseName,'') AS CourseName,
    ISNULL(c.CourseDays,'') AS CourseDays,
    ISNULL(c.[Level],'') AS [Level],
    ISNULL(CONVERT(nvarchar(50), c.Fee), '') AS Fee,
    ISNULL(CONVERT(nvarchar(50), c.StudentLimit), '') AS StudentLimit,
    c.UserID,
    ISNULL(u.FirstName + ' ' + u.Surname, '') AS InstructorName
FROM Courses c
LEFT JOIN Users u ON u.UserID = c.UserID
WHERE c.CourseID = @CourseID;", conn))
            {
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new CourseLogModel
                    {
                        CourseId = Convert.ToInt32(dr["CourseID"]),
                        CourseName = dr["CourseName"].ToString().Trim(),
                        InstructorName = dr["InstructorName"].ToString().Trim(),
                        InstructorId = dr["UserID"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["UserID"]),
                        Days = dr["CourseDays"].ToString().Trim(),
                        Level = dr["Level"].ToString().Trim(),
                        Fee = dr["Fee"].ToString().Trim(),
                        StudentLimit = dr["StudentLimit"].ToString().Trim()
                    };
                }
            }
        }

        private CourseStudentLogModel GetCourseStudentLogModel(int courseStudentId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    cs.CourseStudentID,
    cs.UserID,
    cs.CourseID,
    ISNULL(u.FirstName + ' ' + u.Surname, '') AS StudentName,
    ISNULL(c.CourseName, '') AS CourseName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStudentID = @CourseStudentID;", conn))
            {
                cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId;
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new CourseStudentLogModel
                    {
                        CourseStudentId = Convert.ToInt32(dr["CourseStudentID"]),
                        StudentUserId = Convert.ToInt32(dr["UserID"]),
                        CourseId = Convert.ToInt32(dr["CourseID"]),
                        StudentName = dr["StudentName"].ToString().Trim(),
                        CourseName = dr["CourseName"].ToString().Trim()
                    };
                }
            }
        }

        private string SafeText(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "-" : text.Trim();
        }
    }
}