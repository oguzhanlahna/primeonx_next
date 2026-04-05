using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class studentProgress : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected int studentID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.student_progress.view");

            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out studentID);

            if (studentID <= 0)
            {
                Response.Redirect("members.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadStudentProfile();
                LoadStudentPerformance();
                LoadStudentHealth();
                LoadStudentAttendance();
                ApplyStudentProgressPermissions();
                SyncRangeBadges();
                SyncAttendanceHiddenFieldFromList();
            }
        }

        private void ApplyStudentProgressPermissions()
        {
            bool canViewProgress = PermissionHelper.Has("page.student_progress.view");
            bool canSaveProgress = PermissionHelper.Has("action.course.student_progress");
            bool canViewAttendance = PermissionHelper.Has("page.member_attendance.view") || PermissionHelper.Has("action.member.attendance_edit");
            bool canSaveAttendance = PermissionHelper.Has("action.member.attendance_edit");

            liPerformanceTab.Visible = canViewProgress;
            liHealthTab.Visible = canViewProgress;
            liAttendanceTab.Visible = canViewAttendance;

            performance.Visible = canViewProgress;
            health.Visible = canViewProgress;
            attendance.Visible = canViewAttendance;

            btnSavePerformance.Visible = canSaveProgress;
            btnSaveHealth.Visible = canSaveProgress;
            btnSaveAttendance.Visible = canSaveAttendance;

            rangeFreestyle.Disabled = !canSaveProgress;
            rangeBackstroke.Disabled = !canSaveProgress;
            rangeBreaststroke.Disabled = !canSaveProgress;
            rangeButterfly.Disabled = !canSaveProgress;
            rangeSpeed.Disabled = !canSaveProgress;
            rangeTechnique.Disabled = !canSaveProgress;
            rangeSprint.Disabled = !canSaveProgress;
            rangeEndurance.Disabled = !canSaveProgress;
            rangeBreathControl.Disabled = !canSaveProgress;
            rangeTurns.Disabled = !canSaveProgress;
            txtMaxDistance.Disabled = !canSaveProgress;
            txtAvgDistance.Disabled = !canSaveProgress;
            ddlHealthStatus.Disabled = !canSaveProgress;
            ddlAllergy.Disabled = !canSaveProgress;
            txtHealthNotes.Disabled = !canSaveProgress;

            lstAbsentDates.Disabled = !canSaveAttendance;

            pnlReadOnlyInfo.Visible = !canSaveProgress && !canSaveAttendance;
        }

        private void SyncRangeBadges()
        {
            RegisterRangeScript(rangeFreestyle.Value, rangeBackstroke.Value, rangeBreaststroke.Value, rangeButterfly.Value,
                rangeSpeed.Value, rangeTechnique.Value, rangeSprint.Value, rangeEndurance.Value, rangeBreathControl.Value, rangeTurns.Value);
        }

        private void RegisterRangeScript(params string[] values)
        {
            string script = @"
(function () {
    var ranges = document.querySelectorAll('.student-progress-page input[type=""range""]');
    for (var i = 0; i < ranges.length; i++) {
        var badge = ranges[i].parentElement.querySelector('.range-value');
        if (badge) {
            badge.innerText = ranges[i].value;
        }
    }
})();";
            ScriptManager.RegisterStartupScript(this, GetType(), "syncRangeBadges", script, true);
        }

        private void SyncAttendanceHiddenFieldFromList()
        {
            List<string> items = new List<string>();
            foreach (ListItem item in lstAbsentDates.Items)
            {
                items.Add(item.Value);
            }

            hfAbsentDates.Value = JsonConvert.SerializeObject(items);
        }

        private void LoadStudentProfile()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT FirstName, Surname, ProfilePic FROM Users WHERE UserID=@UserID AND Roles='Student'", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", studentID);
                    SqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        lblFullName.Text = rd["FirstName"] + " " + rd["Surname"];
                        string pic = rd["ProfilePic"] != DBNull.Value ? rd["ProfilePic"].ToString() : "";

                        if (!string.IsNullOrEmpty(pic))
                        {
                            imgAvatar.Visible = true;
                            spnDefaultAvatar.Visible = false;
                            imgAvatar.ImageUrl = pic;
                        }
                    }

                    rd.Close();
                }

                using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 c.CourseName
FROM CourseStudents cs
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.UserID=@UserID
ORDER BY cs.CourseStudentID DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", studentID);
                    object course = cmd.ExecuteScalar();
                    lblCourseName.Text = course != null ? course.ToString() : "Course Not Assigned";
                }
            }
        }

        private void LoadStudentPerformance()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM StudentPerformance WHERE UserID=@UserID", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", studentID);
                    SqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        rangeFreestyle.Value = rd["Freestyle"].ToString();
                        rangeBackstroke.Value = rd["Backstroke"].ToString();
                        rangeBreaststroke.Value = rd["Breaststroke"].ToString();
                        rangeButterfly.Value = rd["Butterfly"].ToString();
                        rangeSpeed.Value = rd["Speed"].ToString();
                        rangeTechnique.Value = rd["Technique"].ToString();
                        rangeSprint.Value = rd["Sprint"].ToString();
                        rangeEndurance.Value = rd["Endurance"].ToString();
                        rangeBreathControl.Value = rd["BreathControl"].ToString();
                        rangeTurns.Value = rd["Turns"].ToString();
                        txtMaxDistance.Value = rd["MaxDistance"].ToString();
                        txtAvgDistance.Value = rd["AvgDistance"].ToString();
                    }

                    rd.Close();
                }
            }
        }

        private void LoadStudentHealth()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM StudentHealth WHERE UserID=@UserID", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", studentID);
                    SqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        ddlHealthStatus.Value = rd["HealthStatus"].ToString();
                        ddlAllergy.Value = rd["Allergy"].ToString();
                        txtHealthNotes.Value = rd["HealthNotes"].ToString();
                    }

                    rd.Close();
                }
            }
        }

        private void LoadStudentAttendance()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT AttendanceID, AbsentDate FROM StudentAttendance WHERE UserID=@UserID ORDER BY AbsentDate", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", studentID);
                    lstAbsentDates.Items.Clear();

                    SqlDataReader rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        string date = Convert.ToDateTime(rd["AbsentDate"]).ToString("yyyy-MM-dd");
                        string id = rd["AttendanceID"].ToString();
                        lstAbsentDates.Items.Add(new ListItem(date, id + "|" + date));
                    }

                    rd.Close();
                }
            }
        }

        protected void btnSavePerformance_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.student_progress"))
            {
                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM StudentPerformance WHERE UserID=@UserID", conn))
                {
                    cmdCheck.Parameters.AddWithValue("@UserID", studentID);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE StudentPerformance
SET Freestyle=@Freestyle,
    Backstroke=@Backstroke,
    Breaststroke=@Breaststroke,
    Butterfly=@Butterfly,
    Speed=@Speed,
    Technique=@Technique,
    Sprint=@Sprint,
    Endurance=@Endurance,
    BreathControl=@BreathControl,
    Turns=@Turns,
    MaxDistance=@MaxDistance,
    AvgDistance=@AvgDistance,
    CreatedBy=@CreatedBy
WHERE UserID=@UserID", conn))
                        {
                            AddPerformanceParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO StudentPerformance
(UserID, Freestyle, Backstroke, Breaststroke, Butterfly, Speed, Technique, Sprint, Endurance, BreathControl, Turns, MaxDistance, AvgDistance, CreatedBy)
VALUES
(@UserID, @Freestyle, @Backstroke, @Breaststroke, @Butterfly, @Speed, @Technique, @Sprint, @Endurance, @BreathControl, @Turns, @MaxDistance, @AvgDistance, @CreatedBy)", conn))
                        {
                            AddPerformanceParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            ShowSuccess("Performans kaydı başarıyla kaydedildi!");
        }

        private void AddPerformanceParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@UserID", studentID);
            cmd.Parameters.AddWithValue("@Freestyle", rangeFreestyle.Value);
            cmd.Parameters.AddWithValue("@Backstroke", rangeBackstroke.Value);
            cmd.Parameters.AddWithValue("@Breaststroke", rangeBreaststroke.Value);
            cmd.Parameters.AddWithValue("@Butterfly", rangeButterfly.Value);
            cmd.Parameters.AddWithValue("@Speed", rangeSpeed.Value);
            cmd.Parameters.AddWithValue("@Technique", rangeTechnique.Value);
            cmd.Parameters.AddWithValue("@Sprint", rangeSprint.Value);
            cmd.Parameters.AddWithValue("@Endurance", rangeEndurance.Value);
            cmd.Parameters.AddWithValue("@BreathControl", rangeBreathControl.Value);
            cmd.Parameters.AddWithValue("@Turns", rangeTurns.Value);
            cmd.Parameters.AddWithValue("@MaxDistance", string.IsNullOrEmpty(txtMaxDistance.Value) ? 0 : Convert.ToInt32(txtMaxDistance.Value));
            cmd.Parameters.AddWithValue("@AvgDistance", string.IsNullOrEmpty(txtAvgDistance.Value) ? 0 : Convert.ToInt32(txtAvgDistance.Value));
            cmd.Parameters.AddWithValue("@CreatedBy", Session["UserId"] != null ? Session["UserId"].ToString() : "System");
        }

        protected void btnSaveHealth_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.student_progress"))
            {
                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM StudentHealth WHERE UserID=@UserID", conn))
                {
                    cmdCheck.Parameters.AddWithValue("@UserID", studentID);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE StudentHealth
SET HealthStatus=@HealthStatus,
    Allergy=@Allergy,
    HealthNotes=@HealthNotes,
    CreatedBy=@CreatedBy
WHERE UserID=@UserID", conn))
                        {
                            AddHealthParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO StudentHealth
(UserID, HealthStatus, Allergy, HealthNotes, CreatedBy)
VALUES
(@UserID, @HealthStatus, @Allergy, @HealthNotes, @CreatedBy)", conn))
                        {
                            AddHealthParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            ShowSuccess("Sağlık kaydı başarıyla kaydedildi!");
        }

        private void AddHealthParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@UserID", studentID);
            cmd.Parameters.AddWithValue("@HealthStatus", ddlHealthStatus.Value);
            cmd.Parameters.AddWithValue("@Allergy", ddlAllergy.Value);
            cmd.Parameters.AddWithValue("@HealthNotes", txtHealthNotes.Value.Trim());
            cmd.Parameters.AddWithValue("@CreatedBy", Session["UserId"] != null ? Session["UserId"].ToString() : "System");
        }

        protected void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.attendance_edit"))
            {
                ShowError("Bu işlem için yetkiniz yok.");
                return;
            }

            List<(int AttendanceID, DateTime Date)> currentList = new List<(int, DateTime)>();

            if (!string.IsNullOrEmpty(hfAbsentDates.Value))
            {
                List<string> arr = JsonConvert.DeserializeObject<List<string>>(hfAbsentDates.Value);
                if (arr != null)
                {
                    foreach (string item in arr)
                    {
                        string[] parts = item.Split('|');
                        if (parts.Length == 2 && int.TryParse(parts[0], out int attID) && DateTime.TryParse(parts[1], out DateTime dt))
                        {
                            currentList.Add((attID, dt.Date));
                        }
                    }
                }
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                List<(int AttendanceID, DateTime Date)> dbList = new List<(int, DateTime)>();

                using (SqlCommand cmdGet = new SqlCommand("SELECT AttendanceID, AbsentDate FROM StudentAttendance WHERE UserID=@UserID", conn))
                {
                    cmdGet.Parameters.AddWithValue("@UserID", studentID);
                    SqlDataReader reader = cmdGet.ExecuteReader();

                    while (reader.Read())
                    {
                        dbList.Add((Convert.ToInt32(reader["AttendanceID"]), Convert.ToDateTime(reader["AbsentDate"]).Date));
                    }

                    reader.Close();
                }

                foreach (var dbItem in dbList)
                {
                    bool exists = currentList.Exists(c => c.AttendanceID == dbItem.AttendanceID && c.Date == dbItem.Date);
                    if (!exists)
                    {
                        using (SqlCommand cmdDel = new SqlCommand(
                            "DELETE FROM StudentAttendance WHERE AttendanceID=@AttendanceID AND UserID=@UserID", conn))
                        {
                            cmdDel.Parameters.AddWithValue("@AttendanceID", dbItem.AttendanceID);
                            cmdDel.Parameters.AddWithValue("@UserID", studentID);
                            cmdDel.ExecuteNonQuery();
                        }
                    }
                }

                foreach (var item in currentList)
                {
                    if (item.AttendanceID == 0)
                    {
                        using (SqlCommand cmdIns = new SqlCommand(
                            "INSERT INTO StudentAttendance (UserID, AbsentDate, CreatedBy) VALUES (@UserID, @AbsentDate, @CreatedBy)", conn))
                        {
                            cmdIns.Parameters.AddWithValue("@UserID", studentID);
                            cmdIns.Parameters.AddWithValue("@AbsentDate", item.Date);
                            cmdIns.Parameters.AddWithValue("@CreatedBy", Session["UserId"] != null ? Session["UserId"].ToString() : "System");
                            cmdIns.ExecuteNonQuery();
                        }
                    }
                }
            }

            LoadStudentAttendance();
            SyncAttendanceHiddenFieldFromList();
            ShowSuccess("Devam durumu başarıyla kaydedildi!");
        }

        private void ShowSuccess(string message)
        {
            string safe = (message ?? "").Replace("\\", "\\\\").Replace("'", "\\'");
            string script = $@"
Swal.fire({{
    icon: 'success',
    title: '{safe}',
    confirmButtonText: 'Tamam'
}});";
            ScriptManager.RegisterStartupScript(this, GetType(), "swalSuccess_" + Guid.NewGuid().ToString("N"), script, true);
        }

        private void ShowError(string message)
        {
            string safe = (message ?? "").Replace("\\", "\\\\").Replace("'", "\\'");
            string script = $@"
Swal.fire({{
    icon: 'error',
    title: '{safe}',
    confirmButtonText: 'Tamam'
}});";
            ScriptManager.RegisterStartupScript(this, GetType(), "swalError_" + Guid.NewGuid().ToString("N"), script, true);
        }
    }
}