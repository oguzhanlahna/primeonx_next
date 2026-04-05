using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class course_add : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.course_add.view");

            if (!IsPostBack)
            {
                LoadInstructors();
            }
        }

        private void LoadInstructors()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT UserID, FirstName + ' ' + Surname AS FullName
                    FROM Users
                    WHERE Roles = 'instructor' AND Status = 'Active'
                    ORDER BY FirstName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        ddlInstructor.Items.Clear();
                        ddlInstructor.Items.Add(new ListItem("Eğitmen Seçin", ""));

                        while (reader.Read())
                        {
                            ddlInstructor.Items.Add(
                                new ListItem(reader["FullName"].ToString(), reader["UserID"].ToString())
                            );
                        }
                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text) ||
                string.IsNullOrWhiteSpace(ddlLevel.SelectedValue) ||
                string.IsNullOrWhiteSpace(txtStudentLimit.Text) ||
                string.IsNullOrWhiteSpace(ddlInstructor.SelectedValue) ||
                string.IsNullOrWhiteSpace(txtFee.Text) ||
                string.IsNullOrWhiteSpace(txtLessonStartTime.Text) ||
                string.IsNullOrWhiteSpace(txtLessonEndTime.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Lütfen tüm zorunlu alanları doldurun!', 'error');", true);
                return;
            }

            DateTime startDate, endDate;

            if (!DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out startDate))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Başlangıç tarihi geçerli formatta olmalıdır.', 'error');", true);
                return;
            }

            if (!DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out endDate))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Bitiş tarihi geçerli formatta olmalıdır.', 'error');", true);
                return;
            }

            TimeSpan lessonStart, lessonEnd;

            if (!TimeSpan.TryParse(txtLessonStartTime.Text.Trim(), out lessonStart))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Başlama saati geçerli değil.', 'error');", true);
                return;
            }

            if (!TimeSpan.TryParse(txtLessonEndTime.Text.Trim(), out lessonEnd))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Bitiş saati geçerli değil.', 'error');", true);
                return;
            }

            if (lessonEnd <= lessonStart)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Bitiş saati, başlama saatinden büyük olmalıdır.', 'error');", true);
                return;
            }

            int durationMinutes = (int)(lessonEnd - lessonStart).TotalMinutes;

            string selectedDays = "";
            if (chkMonday.Checked) selectedDays += "Pazartesi,";
            if (chkTuesday.Checked) selectedDays += "Salı,";
            if (chkWednesday.Checked) selectedDays += "Çarşamba,";
            if (chkThursday.Checked) selectedDays += "Perşembe,";
            if (chkFriday.Checked) selectedDays += "Cuma,";
            if (chkSaturday.Checked) selectedDays += "Cumartesi,";
            if (chkSunday.Checked) selectedDays += "Pazar,";
            if (selectedDays.EndsWith(",")) selectedDays = selectedDays.TrimEnd(',');

            if (string.IsNullOrWhiteSpace(selectedDays))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Lütfen en az 1 kurs günü seçin.', 'error');", true);
                return;
            }

            decimal fee;
            if (!decimal.TryParse(txtFee.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out fee))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Ücret geçerli formatta olmalıdır (örn: 1500.00).', 'error');", true);
                return;
            }

            int studentLimit;
            if (!int.TryParse(txtStudentLimit.Text.Trim(), out studentLimit))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Öğrenci limiti sadece sayı olmalıdır.', 'error');", true);
                return;
            }

            int instructorId;
            if (!int.TryParse(ddlInstructor.SelectedValue, out instructorId))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "Swal.fire('Hata', 'Eğitmen seçimi geçersiz.', 'error');", true);
                return;
            }

            int createdCourseId = 0;
            string courseName = txtCourseName.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string insertQuery = @"
INSERT INTO Courses
(
    CourseName, StartDate, EndDate, CourseDays, UserID, Description,
    StudentLimit, CourseGoal, Fee, [Level],
    LessonStartTime, LessonEndTime, Duration,
    Created_By, Created_Date, Status
)
OUTPUT INSERTED.CourseID
VALUES
(
    @CourseName, @StartDate, @EndDate, @CourseDays, @UserID, @Description,
    @StudentLimit, @CourseGoal, @Fee, @Level,
    @LessonStartTime, @LessonEndTime, @Duration,
    @Created_By, @Created_Date, @Status
)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CourseName", courseName);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);
                        cmd.Parameters.AddWithValue("@CourseDays", selectedDays);
                        cmd.Parameters.AddWithValue("@UserID", instructorId);
                        cmd.Parameters.AddWithValue("@Description", (txtDescription.Text ?? "").Trim());
                        cmd.Parameters.AddWithValue("@StudentLimit", studentLimit);
                        cmd.Parameters.AddWithValue("@CourseGoal", (txtCourseGoal.Text ?? "").Trim());
                        cmd.Parameters.AddWithValue("@Fee", fee);
                        cmd.Parameters.AddWithValue("@Level", ddlLevel.SelectedValue);
                        cmd.Parameters.AddWithValue("@LessonStartTime", lessonStart);
                        cmd.Parameters.AddWithValue("@LessonEndTime", lessonEnd);
                        cmd.Parameters.AddWithValue("@Duration", durationMinutes.ToString(CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@Created_By", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Created_Date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Status", "Active");

                        conn.Open();
                        object courseIdObj = cmd.ExecuteScalar();
                        createdCourseId = courseIdObj == null || courseIdObj == DBNull.Value ? 0 : Convert.ToInt32(courseIdObj);
                    }
                }

                LogHelper.Log(
                    actionType: "Create",
                    title: "Kurs oluşturuldu",
                    description:
                        "Kurs Adı: " + courseName +
                        " | EğitmenId: " + instructorId +
                        " | Başlangıç: " + startDate.ToString("yyyy-MM-dd") +
                        " | Bitiş: " + endDate.ToString("yyyy-MM-dd") +
                        " | Günler: " + selectedDays +
                        " | Seviye: " + ddlLevel.SelectedValue +
                        " | Öğrenci Limiti: " + studentLimit +
                        " | Ücret: " + fee.ToString("0.##", CultureInfo.InvariantCulture) +
                        " | Saat: " + lessonStart.ToString(@"hh\:mm") + "-" + lessonEnd.ToString(@"hh\:mm"),
                    entityType: "Course",
                    entityId: createdCourseId,
                    isSuccess: true
                );

                ClientScript.RegisterStartupScript(this.GetType(), "success",
                    @"Swal.fire({
                        icon: 'success',
                        title: 'Başarılı!',
                        text: 'Kurs başarıyla kaydedildi!',
                        showConfirmButton: false,
                        timer: 2000,
                        toast: true,
                        position: 'top-end'
                    }).then(() => {
                        window.location.href = 'course-list.aspx';
                    });", true);

                ClearForm();
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Create",
                    title: "Kurs oluşturulamadı",
                    description:
                        "Kurs Adı: " + courseName +
                        " | Hata: " + ex.Message,
                    entityType: "Course",
                    entityId: 0,
                    isSuccess: false
                );

                ClientScript.RegisterStartupScript(this.GetType(), "saveError",
                    "Swal.fire('Hata', 'Kurs kaydedilirken hata oluştu: " + HttpUtility.JavaScriptStringEncode(ex.Message) + "', 'error');", true);
            }
        }

        private void ClearForm()
        {
            txtCourseName.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";

            chkMonday.Checked = chkTuesday.Checked = chkWednesday.Checked = chkThursday.Checked =
                chkFriday.Checked = chkSaturday.Checked = chkSunday.Checked = false;

            ddlInstructor.SelectedIndex = 0;

            txtDescription.Text = "";
            txtStudentLimit.Text = "";
            txtCourseGoal.Text = "";
            txtFee.Text = "";

            txtLessonStartTime.Text = "";
            txtLessonEndTime.Text = "";

            ddlLevel.SelectedIndex = 0;
        }
    }
}