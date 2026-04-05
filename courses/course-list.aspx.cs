using primeonx_next;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_admin
{
    public partial class course_list : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private string CurrentStatus
        {
            get => ViewState["CourseStatus"] as string ?? "Active";
            set => ViewState["CourseStatus"] = value;
        }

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

        private bool CanAddCourse
        {
            get { return PermissionHelper.Has("page.course_add.view"); }
        }

        private bool CanEditCourse
        {
            get { return PermissionHelper.Has("action.course.edit") || PermissionHelper.Has("page.course_edit.view"); }
        }

        private bool CanCancelLesson
        {
            get { return PermissionHelper.Has("action.course.session_cancel"); }
        }

        private bool CanCompleteCourse
        {
            get { return PermissionHelper.Has("action.course.delete"); }
        }

        private bool CanActivateCourse
        {
            get { return PermissionHelper.Has("action.course.edit"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.course_list.view");

            if (!IsPostBack)
            {
                CurrentStatus = "Active";
                SetActiveTabUI();
                ApplyPagePermissions();
                BindInstructors();
                BindCourses();
            }
        }

        private void ApplyPagePermissions()
        {
            btnAddNewCourse.Visible = CanAddCourse;
            pnlReadOnlyInfo.Visible = !(CanAddCourse || CanEditCourse || CanCancelLesson || CanCompleteCourse || CanActivateCourse);
        }

        protected void FilterStatus_Command(object sender, CommandEventArgs e)
        {
            string status = e.CommandArgument?.ToString();
            if (!string.IsNullOrEmpty(status))
            {
                CurrentStatus = status;
                SetActiveTabUI();
                BindInstructors();
                BindCourses();
            }
        }

        private void SetActiveTabUI()
        {
            lnkActive.CssClass = "nav-link" + (CurrentStatus == "Active" ? " active" : "");
            lnkCompleted.CssClass = "nav-link" + (CurrentStatus == "Completed" ? " active" : "");
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindCourses();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtCourseSearch.Text = "";
            txtStudentSearch.Text = "";
            if (ddlInstructor.Items.Count > 0) ddlInstructor.SelectedValue = "0";
            BindCourses();
        }

        private void BindInstructors()
        {
            ddlInstructor.Items.Clear();
            ddlInstructor.Items.Add(new ListItem("Tüm Instructor'lar", "0"));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT DISTINCT
    u.UserID,
    (ISNULL(u.FirstName,'') + CASE WHEN ISNULL(u.Surname,'')='' THEN '' ELSE ' ' + u.Surname END) AS InstructorName
FROM Courses c
INNER JOIN Users u ON c.UserID = u.UserID
WHERE c.Status = @Status
ORDER BY InstructorName;", conn))
                {
                    cmd.Parameters.AddWithValue("@Status", CurrentStatus);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string id = r["UserID"].ToString();
                            string name = (r["InstructorName"]?.ToString() ?? "").Trim();
                            if (string.IsNullOrWhiteSpace(name)) name = "Instructor";
                            ddlInstructor.Items.Add(new ListItem(name, id));
                        }
                    }
                }
            }

            ddlInstructor.SelectedValue = "0";
        }

        private DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                da.Fill(dt);
            }
            return dt;
        }

        private void ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void BindCourses()
        {
            string courseSearch = (txtCourseSearch.Text ?? "").Trim();
            string studentSearch = (txtStudentSearch.Text ?? "").Trim();

            int instructorId = 0;
            int.TryParse(ddlInstructor.SelectedValue, out instructorId);

            string query = @"
SELECT 
    c.CourseID,
    c.CourseName,
    c.StartDate,
    c.EndDate,
    c.CourseDays,
    c.LessonStartTime,
    c.LessonEndTime,
    (u.FirstName + ' ' + u.Surname) AS InstructorName,
    c.Status
FROM Courses c
INNER JOIN Users u ON c.UserID = u.UserID
WHERE c.Status = @Status
  AND (@CourseSearch = '' OR c.CourseName LIKE '%' + @CourseSearch + '%')
  AND (@InstructorId = 0 OR c.UserID = @InstructorId)
  AND (
        @StudentSearch = '' OR EXISTS (
            SELECT 1
            FROM CourseStudents cs
            INNER JOIN Users s ON cs.UserID = s.UserID
            WHERE cs.CourseID = c.CourseID
              AND cs.CourseStatus = N'Aktif'
              AND (ISNULL(s.FirstName,'') + ' ' + ISNULL(s.Surname,'')) LIKE '%' + @StudentSearch + '%'
        )
      )
ORDER BY c.Created_Date DESC;";

            DataTable dtCourses = ExecuteQuery(
                query,
                new SqlParameter("@Status", CurrentStatus),
                new SqlParameter("@CourseSearch", courseSearch),
                new SqlParameter("@InstructorId", instructorId),
                new SqlParameter("@StudentSearch", studentSearch)
            );

            EnsureColumn(dtCourses, "Students", typeof(object));
            EnsureColumn(dtCourses, "StudentNames", typeof(string));
            EnsureColumn(dtCourses, "ParticipantCount", typeof(int));
            EnsureColumn(dtCourses, "NextLessonText", typeof(string));
            EnsureColumn(dtCourses, "TimeToNextText", typeof(string));
            EnsureColumn(dtCourses, "BadgeText", typeof(string));
            EnsureColumn(dtCourses, "BadgeClass", typeof(string));

            CultureInfo tr = new CultureInfo("tr-TR");
            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            TimeSpan nowTime = now.TimeOfDay;

            foreach (DataRow row in dtCourses.Rows)
            {
                int courseId = Convert.ToInt32(row["CourseID"]);

                string studentQuery = @"
SELECT s.FirstName + ' ' + s.Surname AS FullName
FROM CourseStudents cs
INNER JOIN Users s ON cs.UserID = s.UserID
WHERE cs.CourseID = @CourseID
  AND cs.CourseStatus = N'Aktif';";

                DataTable dtStudents = ExecuteQuery(studentQuery, new SqlParameter("@CourseID", courseId));
                row["Students"] = dtStudents;
                row["ParticipantCount"] = dtStudents.Rows.Count;

                StringBuilder names = new StringBuilder();
                foreach (DataRow r in dtStudents.Rows)
                {
                    string fullname = r["FullName"]?.ToString().Trim();
                    if (!string.IsNullOrEmpty(fullname))
                        names.Append(fullname + " ");
                }
                row["StudentNames"] = names.ToString().Trim();

                bool active = row["Status"].ToString() == "Active";
                row["BadgeText"] = active ? "Aktif" : "Pasif";
                row["BadgeClass"] = active ? "pill pill-active" : "pill pill-completed";

                string daysRaw = row["CourseDays"]?.ToString() ?? "";
                TimeSpan? st = row["LessonStartTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)row["LessonStartTime"];
                TimeSpan? en = row["LessonEndTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)row["LessonEndTime"];

                DateTime? nextLesson = FindNextLessonDateTime(daysRaw, st, en, today, nowTime, 30);

                if (nextLesson.HasValue)
                {
                    string dayName = tr.DateTimeFormat.GetDayName(nextLesson.Value.DayOfWeek);
                    dayName = char.ToUpper(dayName[0], tr) + dayName.Substring(1);

                    string timePart = "";
                    if (st.HasValue && en.HasValue)
                        timePart = $"{st.Value:hh\\:mm} - {en.Value:hh\\:mm}";
                    else if (st.HasValue)
                        timePart = $"{st.Value:hh\\:mm}";

                    row["NextLessonText"] = $"{nextLesson.Value:dd.MM.yyyy} ({dayName}) {timePart}".Trim();
                    row["TimeToNextText"] = BuildTimeToNextText(nextLesson.Value, now, st, en);
                }
                else
                {
                    row["NextLessonText"] = "Uygun ders bulunamadı";
                    row["TimeToNextText"] = "";
                }
            }

            rptCourses.DataSource = dtCourses;
            rptCourses.DataBind();

            lblCourseCount.Text = dtCourses.Rows.Count.ToString();
            litStatusText.Text = CurrentStatus == "Active" ? "Aktif" : "Pasif";

            pnlEmpty.Visible = dtCourses.Rows.Count == 0;
            pnlCourses.Visible = dtCourses.Rows.Count > 0;

            ApplyPagePermissions();
        }

        protected void rptCourses_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            Button btnEdit = e.Item.FindControl("btnEdit") as Button;
            Button btnCancelLesson = e.Item.FindControl("btnCancelLesson") as Button;
            Button btnComplete = e.Item.FindControl("btnComplete") as Button;
            Button btnActivate = e.Item.FindControl("btnActivate") as Button;

            if (btnEdit != null)
                btnEdit.Visible = CanEditCourse;

            if (btnCancelLesson != null && btnCancelLesson.Visible)
                btnCancelLesson.Visible = CanCancelLesson;

            if (btnComplete != null && btnComplete.Visible)
                btnComplete.Visible = CanCompleteCourse;

            if (btnActivate != null && btnActivate.Visible)
                btnActivate.Visible = CanActivateCourse;
        }

        private void EnsureColumn(DataTable dt, string colName, Type type)
        {
            if (!dt.Columns.Contains(colName))
                dt.Columns.Add(colName, type);
        }

        private string BuildTimeToNextText(DateTime nextLessonStart, DateTime now, TimeSpan? startTime, TimeSpan? endTime)
        {
            if (startTime.HasValue && endTime.HasValue && nextLessonStart.Date == now.Date)
            {
                TimeSpan nowTime = now.TimeOfDay;
                if (startTime.Value <= nowTime && nowTime <= endTime.Value)
                    return "Şu an ders var";
            }

            TimeSpan diff = nextLessonStart - now;

            if (diff.TotalSeconds >= 0)
            {
                int totalMinutes = (int)Math.Round(diff.TotalMinutes);
                int hours = totalMinutes / 60;
                int mins = totalMinutes % 60;

                if (hours <= 0 && mins <= 0) return "Birazdan başlayacak";
                if (hours <= 0) return $"{mins} dk sonra başlayacak";
                if (mins == 0) return $"{hours} saat sonra başlayacak";
                return $"{hours} saat {mins} dk sonra başlayacak";
            }
            else
            {
                diff = now - nextLessonStart;
                int totalMinutes = (int)Math.Round(diff.TotalMinutes);
                if (totalMinutes < 1) return "Ders başladı";
                if (totalMinutes < 60) return $"Ders başladı ({totalMinutes} dk oldu)";
                int hours = totalMinutes / 60;
                int mins = totalMinutes % 60;
                if (mins == 0) return $"Ders başladı ({hours} saat oldu)";
                return $"Ders başladı ({hours} saat {mins} dk oldu)";
            }
        }

        private DateTime? FindNextLessonDateTime(
            string courseDaysRaw,
            TimeSpan? startTime,
            TimeSpan? endTime,
            DateTime today,
            TimeSpan nowTime,
            int rangeDays)
        {
            if (string.IsNullOrWhiteSpace(courseDaysRaw))
                return null;

            List<string> days = courseDaysRaw
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => x.Length > 0)
                .ToList();

            for (int i = 0; i < rangeDays; i++)
            {
                DateTime d = today.AddDays(i);

                string trName = GetTurkishDayName(d.DayOfWeek);
                string enName = d.DayOfWeek.ToString();

                bool match = days.Any(x =>
                    x.Equals(trName, StringComparison.OrdinalIgnoreCase) ||
                    x.Equals(enName, StringComparison.OrdinalIgnoreCase));

                if (!match) continue;

                if (i == 0 && startTime.HasValue)
                {
                    if (endTime.HasValue && startTime.Value <= nowTime && nowTime <= endTime.Value)
                        return d.Add(startTime.Value);

                    if (startTime.Value >= nowTime)
                        return d.Add(startTime.Value);

                    if (endTime.HasValue && endTime.Value < nowTime)
                        continue;

                    if (!endTime.HasValue)
                        continue;
                }

                if (startTime.HasValue)
                    return d.Add(startTime.Value);

                return d;
            }

            return null;
        }

        private string GetTurkishDayName(DayOfWeek d)
        {
            switch (d)
            {
                case DayOfWeek.Monday: return "Pazartesi";
                case DayOfWeek.Tuesday: return "Salı";
                case DayOfWeek.Wednesday: return "Çarşamba";
                case DayOfWeek.Thursday: return "Perşembe";
                case DayOfWeek.Friday: return "Cuma";
                case DayOfWeek.Saturday: return "Cumartesi";
                case DayOfWeek.Sunday: return "Pazar";
                default: return "Pazartesi";
            }
        }

        protected string RenderStudents(object studentsObj)
        {
            DataTable students = studentsObj as DataTable;
            if (students == null || students.Rows.Count == 0)
                return "<span class='pill pill-light'>Katılımcı yok</span>";

            int total = students.Rows.Count;
            int showCount = Math.Min(8, total);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < showCount; i++)
            {
                string fullname = (students.Rows[i]["FullName"]?.ToString() ?? "").Trim();
                if (string.IsNullOrEmpty(fullname)) continue;

                string[] parts = fullname.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string fname = parts.Length > 0 ? parts[0] : "";
                string lname = parts.Length > 1 ? parts[parts.Length - 1] : "";

                string initials =
                    (fname.Length > 0 ? fname[0].ToString().ToUpper() : "") +
                    (lname.Length > 0 ? lname[0].ToString().ToUpper() : "");

                if (string.IsNullOrWhiteSpace(initials)) initials = "?";

                string safeTitle = Server.HtmlEncode(fullname);

                sb.Append($@"
<span class='thumb-xs rounded-circle d-inline-flex align-items-center justify-content-center me-1 bg-soft-primary text-primary fw-bold'
      style='width:28px;height:28px;cursor:default;'
      data-bs-toggle='tooltip' data-bs-placement='top' title='{safeTitle}'>
    {initials}
</span>");
            }

            if (total > showCount)
            {
                sb.Append($@"
<span class='thumb-xs rounded-circle d-inline-flex align-items-center justify-content-center me-1 bg-soft-secondary text-muted fw-bold'
      style='width:28px;height:28px;cursor:default;'>
    +{total - showCount}
</span>");
            }

            return sb.ToString();
        }

        protected void btnAddNewCourse_Click(object sender, EventArgs e)
        {
            if (!CanAddCourse)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_add_course",
                    "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                return;
            }

            Response.Redirect("course-add.aspx");
        }

        private void UpdateCourseStatus(int courseId, string newStatus)
        {
            string query = "UPDATE Courses SET Status = @Status WHERE CourseID = @CourseID";
            ExecuteNonQuery(query,
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@CourseID", courseId));
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument?.ToString(), out int courseId))
                return;

            switch (e.CommandName)
            {
                case "EditCourse":
                    if (!CanEditCourse)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_edit_course",
                            "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                        return;
                    }
                    Response.Redirect("course-edit.aspx?courseid=" + courseId);
                    break;

                case "CancelCurrentLesson":
                    if (!CanCancelLesson)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_cancel_course",
                            "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                        return;
                    }
                    HandleCancelCurrentLesson(courseId);
                    break;

                case "ActivateCourse":
                    if (!CanActivateCourse)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_activate_course",
                            "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                        return;
                    }
                    HandleActivateCourse(e, courseId);
                    break;

                case "CompleteCourse":
                    if (!CanCompleteCourse)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_complete_course",
                            "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                        return;
                    }
                    HandleCourseCompletion(e, courseId);
                    break;
            }
        }

        private void HandleCancelCurrentLesson(int courseId)
        {
            try
            {
                string q = @"
SELECT CourseDays, LessonStartTime, LessonEndTime
FROM Courses
WHERE CourseID=@CID;";
                DataTable dt = ExecuteQuery(q, new SqlParameter("@CID", courseId));
                if (dt.Rows.Count == 0)
                    throw new Exception("Kurs bulunamadı.");

                string daysRaw = dt.Rows[0]["CourseDays"]?.ToString() ?? "";
                TimeSpan? st = dt.Rows[0]["LessonStartTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dt.Rows[0]["LessonStartTime"];
                TimeSpan? en = dt.Rows[0]["LessonEndTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dt.Rows[0]["LessonEndTime"];

                DateTime now = DateTime.Now;
                DateTime today = now.Date;
                TimeSpan nowTime = now.TimeOfDay;

                if (!IsCourseDay(daysRaw, today.DayOfWeek))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "noLessonDay",
                        "Swal.fire('Uyarı','Bugün bu kursun dersi yok.','warning');", true);
                    return;
                }

                if (!st.HasValue || !en.HasValue)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "noLessonTime",
                        "Swal.fire('Uyarı','Bu kurs için ders saatleri (LessonStartTime/LessonEndTime) tanımlı değil.','warning');", true);
                    return;
                }

                if (!(st.Value <= nowTime && nowTime <= en.Value))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "notNow",
                        "Swal.fire('Uyarı','Şu an aktif bir ders saat aralığında değilsin. (Dersi iptal etmek için ders saatinde olmalısın)','warning');", true);
                    return;
                }

                string createdBy = CurrentUserId > 0 ? ("UserID:" + CurrentUserId) : "System Admin";

                UpsertCourseSession(courseId, today, 0, true, "Ders iptal edildi (course-list)", createdBy);

                Response.Redirect("course-edit.aspx?courseid=" + courseId + "&tab=attendance-tab&att=" + today.ToString("yyyy-MM-dd"));
            }
            catch (Exception ex)
            {
                string msg = (ex.Message ?? "").Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelErr",
                    $"Swal.fire('Hata','İşlem başarısız: {msg}','error');", true);
            }
        }

        private bool IsCourseDay(string courseDaysRaw, DayOfWeek dow)
        {
            if (string.IsNullOrWhiteSpace(courseDaysRaw))
                return true;

            List<string> days = courseDaysRaw
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => x.Length > 0)
                .ToList();

            string trName = GetTurkishDayName(dow);
            string enName = dow.ToString();

            return days.Any(x =>
                x.Equals(trName, StringComparison.OrdinalIgnoreCase) ||
                x.Equals(enName, StringComparison.OrdinalIgnoreCase));
        }

        private void UpsertCourseSession(int courseId, DateTime date, byte sessionType, bool isCancelled, string note, string createdBy)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM CourseSessions WHERE CourseID=@CourseID AND SessionDate=@D)
BEGIN
    UPDATE CourseSessions
    SET SessionType=@T,
        IsCancelled=@C,
        Note=@N,
        CreatedBy=@By
    WHERE CourseID=@CourseID AND SessionDate=@D;
END
ELSE
BEGIN
    INSERT INTO CourseSessions (CourseID, SessionDate, SessionType, IsCancelled, Note, CreatedBy)
    VALUES (@CourseID, @D, @T, @C, @N, @By);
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

        private void HandleActivateCourse(RepeaterCommandEventArgs e, int courseId)
        {
            string activateArg = Request["__EVENTARGUMENT"];
            if (activateArg == "ActivateConfirmed")
            {
                UpdateCourseStatus(courseId, "Active");
                BindCourses();
                return;
            }

            string studentCountQuery = @"
SELECT COUNT(*)
FROM CourseStudents
WHERE CourseID = @CourseID
  AND CourseStatus = N'Aktif';";

            DataTable dtCount = ExecuteQuery(studentCountQuery, new SqlParameter("@CourseID", courseId));
            int studentCount = dtCount.Rows.Count > 0 ? Convert.ToInt32(dtCount.Rows[0][0]) : 0;

            if (studentCount > 0)
            {
                string actScript = $@"
Swal.fire({{
    title: 'Dikkat!',
    html: 'Bu kursta daha önceden kayıtlı (aktif) öğrenciler bulunuyor.<br><br>Yine de kursu aktif hale getirmek istiyor musunuz?',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Evet, Aktif Et',
    cancelButtonText: 'Hayır, İptal',
    customClass: {{ popup: 'enlarge-menu swal2-shown swal2-height-auto' }}
}}).then((result) => {{
    if(result.isConfirmed){{
        __doPostBack('{((Button)e.CommandSource).UniqueID}', 'ActivateConfirmed');
    }}
}});";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "activateConfirm" + courseId, actScript, true);
                return;
            }

            UpdateCourseStatus(courseId, "Active");
            BindCourses();
        }

        private void HandleCourseCompletion(RepeaterCommandEventArgs e, int courseId)
        {
            string eventArg = Request["__EVENTARGUMENT"];
            if (eventArg == "Confirmed")
            {
                CompleteCourseWithUnpaidLogic(courseId);
                BindCourses();
                return;
            }

            string unpaid = GetUnpaidStudents(courseId);
            string msg = string.IsNullOrEmpty(unpaid) ? "Yok" : unpaid;

            string script = $@"
Swal.fire({{
    title: 'Dikkat!',
    html: 'Bu kursta ödemesi tamamlanmamış (aktif) öğrenciler:<br><strong>{msg}</strong><br>Yine de kursu tamamlamak istiyor musunuz?',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Evet, tamamla',
    cancelButtonText: 'Hayır, iptal et',
    customClass: {{ popup: 'enlarge-menu swal2-shown swal2-height-auto' }}
}}).then((result) => {{
    if(result.isConfirmed){{
        __doPostBack('{((Button)e.CommandSource).UniqueID}', 'Confirmed');
    }}
}});";

            ScriptManager.RegisterStartupScript(this, this.GetType(), "swalConfirm" + courseId, script, true);
        }

        private void CompleteCourseWithUnpaidLogic(int courseId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdCourse = new SqlCommand(
                            "UPDATE Courses SET Status='Completed' WHERE CourseID=@CID;", conn, tran))
                        {
                            cmdCourse.Parameters.Add("@CID", SqlDbType.Int).Value = courseId;
                            cmdCourse.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdCs = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Pasif'
WHERE CourseID=@CID AND CourseStatus = N'Aktif';", conn, tran))
                        {
                            cmdCs.Parameters.Add("@CID", SqlDbType.Int).Value = courseId;
                            cmdCs.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdUnpaid = new SqlCommand(@"
SELECT cs.CourseStudentID
FROM CourseStudents cs
INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseID=@CID
  AND cp.PaymentStatus = 1;", conn, tran))
                        {
                            cmdUnpaid.Parameters.Add("@CID", SqlDbType.Int).Value = courseId;

                            using (SqlDataReader r = cmdUnpaid.ExecuteReader())
                            {
                                List<int> ids = new List<int>();
                                while (r.Read())
                                    ids.Add(Convert.ToInt32(r["CourseStudentID"]));
                                r.Close();

                                foreach (int csid in ids)
                                {
                                    using (SqlCommand cmdInsHist = new SqlCommand(@"
INSERT INTO CoursePaymentHistory
(CourseStudentID, PaidAmount, PaymentDate, PaymentMethod, PaymentNotification, PaymentStatus)
VALUES (@CSID, 0, GETDATE(), N'System', N'Kurs tamamlandığı için ödeme yarıda kaldı', 1);", conn, tran))
                                    {
                                        cmdInsHist.Parameters.Add("@CSID", SqlDbType.Int).Value = csid;
                                        cmdInsHist.ExecuteNonQuery();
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

                conn.Close();
            }
        }

        public string GetUnpaidStudents(int courseId)
        {
            string query = @"
SELECT u.FirstName + ' ' + u.Surname AS FullName
FROM CoursePayments cp
INNER JOIN CourseStudents cs ON cp.CourseStudentID = cs.CourseStudentID
INNER JOIN Users u ON cs.UserID = u.UserID
WHERE cs.CourseID = @COURSEID
  AND cs.CourseStatus = N'Aktif'
  AND cp.PaymentStatus = 1;";

            DataTable dt = ExecuteQuery(query, new SqlParameter("@COURSEID", courseId));
            if (dt.Rows.Count == 0) return string.Empty;

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
                sb.Append(row["FullName"].ToString() + "<br>");

            return sb.ToString();
        }

        public string GetCourseInitials(object courseNameObj)
        {
            string courseName = courseNameObj == null || courseNameObj == DBNull.Value ? "" : courseNameObj.ToString().Trim();
            if (string.IsNullOrWhiteSpace(courseName)) return "KR";

            string[] parts = courseName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Length >= 2 ? parts[0].Substring(0, 2).ToUpper(new CultureInfo("tr-TR")) : parts[0].ToUpper(new CultureInfo("tr-TR"));

            return (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper(new CultureInfo("tr-TR"));
        }

        public string GetDateRangeText(object startObj, object endObj)
        {
            string startText = "-";
            string endText = "-";

            if (startObj != null && startObj != DBNull.Value && DateTime.TryParse(startObj.ToString(), out DateTime sdt))
                startText = sdt.ToString("dd.MM.yyyy");

            if (endObj != null && endObj != DBNull.Value && DateTime.TryParse(endObj.ToString(), out DateTime edt))
                endText = edt.ToString("dd.MM.yyyy");

            return startText + " / " + endText;
        }
    }
}
