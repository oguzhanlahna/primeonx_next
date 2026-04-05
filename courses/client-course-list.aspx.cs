using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class client_course_edit : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private int PageSize = 10;

        private bool CanAssignCourse
        {
            get { return PermissionHelper.Has("action.course.student_add"); }
        }

        private bool CanRemoveCourse
        {
            get { return PermissionHelper.Has("action.course.student_remove"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.course_student_assign.view");

            if (!IsPostBack)
            {
                ViewState["PageIndex"] = 0;
                hfActiveTab.Value = "enrolled";

                ApplyPagePermissions();
                BindEnrolledStudents();
                BindStudents();
            }
        }

        private void ApplyPagePermissions()
        {
            liEnrolledTab.Visible = true;
            enrolled.Visible = true;

            liAssignTab.Visible = CanAssignCourse;
            assign.Visible = CanAssignCourse;

            if (!CanAssignCourse && hfActiveTab.Value == "assign")
                hfActiveTab.Value = "enrolled";
        }

        private void BindEnrolledStudents()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT DISTINCT u.*
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
WHERE u.Roles='Student'
  AND cs.CourseStatus = N'Aktif'
ORDER BY u.CreatedDate DESC";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }

            rptEnrolledStudents.DataSource = dt;
            rptEnrolledStudents.DataBind();

            ltEnrolledEmpty.Text = dt.Rows.Count == 0
                ? "<div class='alert alert-info mb-0'>Aktif kursa kayıtlı öğrenci bulunamadı.</div>"
                : "";
        }

        protected void rptEnrolledStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            int userId = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "UserID"));
            Repeater rpt = (Repeater)e.Item.FindControl("rptEnrolledCourses");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT cs.CourseStudentID, c.CourseName
FROM CourseStudents cs
INNER JOIN Courses c ON cs.CourseID = c.CourseID
WHERE cs.UserID = @uid
  AND cs.CourseStatus = N'Aktif'
ORDER BY c.CourseName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dtCourses = new DataTable();
                da.Fill(dtCourses);

                rpt.DataSource = dtCourses;
                rpt.DataBind();
            }
        }

        private void BindStudents()
        {
            int pageIndex = (int)ViewState["PageIndex"];
            string search = txtSearch.Text.Trim();

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT * FROM 
(
    SELECT ROW_NUMBER() OVER (ORDER BY CreatedDate DESC) AS RowNum, *
    FROM Users
    WHERE Roles='Student'
    AND (@Search IS NULL OR FirstName LIKE '%' + @Search + '%' OR Surname LIKE '%' + @Search + '%')
) AS t
WHERE t.RowNum > @StartRow AND t.RowNum <= @EndRow";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StartRow", pageIndex * PageSize);
                cmd.Parameters.AddWithValue("@EndRow", (pageIndex + 1) * PageSize);
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : search);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            rptStudents.DataSource = dt;
            rptStudents.DataBind();

            btnPrev.Enabled = pageIndex > 0;
            btnNext.Enabled = dt.Rows.Count == PageSize;
        }

        protected void rptStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            int userId = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "UserID"));

            DropDownList ddl = (DropDownList)e.Item.FindControl("ddlCourses");
            Repeater rptCourses = (Repeater)e.Item.FindControl("rptCourses");
            LinkButton btnAssignCourse = (LinkButton)e.Item.FindControl("btnAssignCourse");
            TextBox txtDurationDays = (TextBox)e.Item.FindControl("txtDurationDays");
            TextBox txtDurationTime = (TextBox)e.Item.FindControl("txtDurationTime");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CourseID, CourseName FROM Courses WHERE Status = 'Active' ORDER BY CourseName", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddl.DataSource = dt;
                ddl.DataTextField = "CourseName";
                ddl.DataValueField = "CourseID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("Kurs Seç", ""));

                string sql = @"
SELECT cs.CourseStudentID, c.CourseName
FROM CourseStudents cs
INNER JOIN Courses c ON cs.CourseID = c.CourseID
WHERE cs.UserID = @uid
  AND cs.CourseStatus = N'Aktif'
ORDER BY c.CourseName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);

                SqlDataAdapter da2 = new SqlDataAdapter(cmd);
                DataTable dtCourses = new DataTable();
                da2.Fill(dtCourses);

                rptCourses.DataSource = dtCourses;
                rptCourses.DataBind();
            }

            ddl.Enabled = CanAssignCourse;
            txtDurationDays.Enabled = CanAssignCourse;
            txtDurationTime.Enabled = CanAssignCourse;
            btnAssignCourse.Visible = CanAssignCourse;
        }

        protected void rptCourses_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            LinkButton btnRemove = e.Item.FindControl("btnRemove") as LinkButton;
            if (btnRemove != null)
                btnRemove.Visible = CanRemoveCourse;
        }

        protected void rptStudents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "assignCourse")
            {
                if (!CanAssignCourse)
                {
                    ShowAlert("Bu işlem için yetkiniz yok.");
                    return;
                }

                hfActiveTab.Value = "assign";

                int userId = Convert.ToInt32(e.CommandArgument);

                DropDownList ddl = (DropDownList)e.Item.FindControl("ddlCourses");
                TextBox txtDays = (TextBox)e.Item.FindControl("txtDurationDays");
                TextBox txtTime = (TextBox)e.Item.FindControl("txtDurationTime");

                if (ddl == null || string.IsNullOrWhiteSpace(ddl.SelectedValue))
                {
                    ShowAlert("Lütfen kurs seçin.");
                    return;
                }

                int courseId = Convert.ToInt32(ddl.SelectedValue);

                int durationDays = 30;
                int durationTime = 1;

                if (txtDays != null) int.TryParse(txtDays.Text.Trim(), out durationDays);
                if (txtTime != null) int.TryParse(txtTime.Text.Trim(), out durationTime);

                if (durationDays <= 0) durationDays = 30;
                if (durationTime <= 0) durationTime = 1;

                decimal courseFee = 0m;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmdFee = new SqlCommand("SELECT Fee FROM Courses WHERE CourseID=@cid", conn))
                    {
                        cmdFee.Parameters.AddWithValue("@cid", courseId);
                        object feeObj = cmdFee.ExecuteScalar();
                        if (feeObj != null && feeObj != DBNull.Value)
                            courseFee = Convert.ToDecimal(feeObj);
                    }

                    int existingCourseStudentId = 0;
                    using (SqlCommand checkCmd = new SqlCommand(@"
SELECT TOP 1 CourseStudentID
FROM CourseStudents
WHERE CourseID=@cid AND UserID=@uid", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@cid", courseId);
                        checkCmd.Parameters.AddWithValue("@uid", userId);

                        object exObj = checkCmd.ExecuteScalar();
                        if (exObj != null && exObj != DBNull.Value)
                            existingCourseStudentId = Convert.ToInt32(exObj);
                    }

                    if (existingCourseStudentId > 0)
                    {
                        string currentStatus = "";
                        using (SqlCommand stCmd = new SqlCommand(
                            "SELECT CourseStatus FROM CourseStudents WHERE CourseStudentID=@id", conn))
                        {
                            stCmd.Parameters.AddWithValue("@id", existingCourseStudentId);
                            currentStatus = (stCmd.ExecuteScalar() ?? "").ToString();
                        }

                        if (string.Equals(currentStatus, "Aktif", StringComparison.OrdinalIgnoreCase))
                        {
                            ShowAlert("Bu öğrenci zaten bu kursa atanmış!");
                            return;
                        }

                        using (SqlCommand cmdReactivate = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Aktif',
    EnrollmentDate = GETDATE(),
    CourseDurationDays = @days,
    CourseDurationTime = @time
WHERE CourseStudentID = @csid", conn))
                        {
                            cmdReactivate.Parameters.AddWithValue("@days", durationDays);
                            cmdReactivate.Parameters.AddWithValue("@time", durationTime);
                            cmdReactivate.Parameters.AddWithValue("@csid", existingCourseStudentId);
                            cmdReactivate.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdPay = new SqlCommand(@"
IF EXISTS(SELECT 1 FROM CoursePayments WHERE CourseStudentID=@csid)
BEGIN
    UPDATE CoursePayments
    SET CourseFee=@fee, PaidAmount=0, PaymentStatus=1
    WHERE CourseStudentID=@csid
END
ELSE
BEGIN
    INSERT INTO CoursePayments (CourseStudentID, CourseFee, PaidAmount, PaymentStatus, PaymentDate, Created_By, Created_Date)
    VALUES (@csid, @fee, 0, 1, NULL, @uid, GETDATE())
END", conn))
                        {
                            cmdPay.Parameters.AddWithValue("@csid", existingCourseStudentId);
                            cmdPay.Parameters.AddWithValue("@fee", courseFee);
                            cmdPay.Parameters.AddWithValue("@uid", userId);
                            cmdPay.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        int newCourseStudentId;
                        using (SqlCommand cmdIns = new SqlCommand(@"
INSERT INTO CourseStudents (CourseID, UserID, EnrollmentDate, CourseDurationDays, CourseDurationTime, CourseStatus)
OUTPUT INSERTED.CourseStudentID
VALUES (@cid, @uid, GETDATE(), @days, @time, N'Aktif')", conn))
                        {
                            cmdIns.Parameters.AddWithValue("@cid", courseId);
                            cmdIns.Parameters.AddWithValue("@uid", userId);
                            cmdIns.Parameters.AddWithValue("@days", durationDays);
                            cmdIns.Parameters.AddWithValue("@time", durationTime);

                            newCourseStudentId = Convert.ToInt32(cmdIns.ExecuteScalar());
                        }

                        using (SqlCommand cmdPay = new SqlCommand(@"
INSERT INTO CoursePayments (CourseStudentID, CourseFee, PaidAmount, PaymentStatus, PaymentDate, Created_By, Created_Date)
VALUES (@csid, @fee, 0, 1, NULL, @uid, GETDATE())", conn))
                        {
                            cmdPay.Parameters.AddWithValue("@csid", newCourseStudentId);
                            cmdPay.Parameters.AddWithValue("@fee", courseFee);
                            cmdPay.Parameters.AddWithValue("@uid", userId);
                            cmdPay.ExecuteNonQuery();
                        }
                    }
                }

                BindStudents();
                BindEnrolledStudents();
            }
        }

        private void ShowAlert(string message)
        {
            ltAlert.Text = $@"
<div class='alert alert-danger'>
    {message}
</div>";
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "removeCourse")
                return;

            if (!CanRemoveCourse)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_remove_course",
                    "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                return;
            }

            hfActiveTab.Value = "enrolled";

            int courseStudentID = Convert.ToInt32(e.CommandArgument);

            decimal remainingDebt = 0m;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT 
    ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0) AS RemainingDebt
FROM CourseStudents cs
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStudentID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", courseStudentID);
                    object obj = cmd.ExecuteScalar();
                    remainingDebt = (obj == null || obj == DBNull.Value) ? 0m : Convert.ToDecimal(obj);
                }
            }

            if (remainingDebt > 0)
            {
                string blockedScript = @"
Swal.fire({
  title: 'İşlem Engellendi',
  html: 'Bu öğrencinin <b>kalan borcu</b> olduğu için kurstan çıkarılamaz.',
  icon: 'warning',
  confirmButtonText: 'Tamam'
});";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "blockedDebt_" + courseStudentID, blockedScript, true);
                return;
            }

            hfRemoveCourseStudentID.Value = courseStudentID.ToString();

            string hfId = hfRemoveCourseStudentID.ClientID;
            string postTarget = btnForceRemoveCourse.UniqueID;

            string script = $@"
Swal.fire({{
  title: 'Emin misin?',
  text: 'Öğrenci kurstan çıkarılacak (Pasif yapılacak).',
  icon: 'question',
  showCancelButton: true,
  confirmButtonText: 'Evet, çıkar',
  cancelButtonText: 'Vazgeç',
  reverseButtons: true
}}).then((result) => {{
  if (result.isConfirmed) {{
    document.getElementById('{hfId}').value = '{courseStudentID}';
    __doPostBack('{postTarget}', '');
  }}
}});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "confirmRemoveOk_" + courseStudentID, script, true);
        }

        protected void btnForceRemoveCourse_Click(object sender, EventArgs e)
        {
            if (!CanRemoveCourse)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "perm_remove_force_course",
                    "Swal.fire('Yetki Yok','Bu işlem için yetkiniz yok.','warning');", true);
                return;
            }

            hfActiveTab.Value = "enrolled";

            if (!int.TryParse(hfRemoveCourseStudentID.Value, out int courseStudentID))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmdS = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Pasif'
WHERE CourseStudentID=@id", conn, tran))
                            {
                                cmdS.Parameters.AddWithValue("@id", courseStudentID);
                                int r = cmdS.ExecuteNonQuery();
                                if (r <= 0)
                                    throw new Exception("CourseStudents kaydı bulunamadı.");
                            }

                            using (SqlCommand cmdP = new SqlCommand(@"
UPDATE CoursePayments
SET PaymentStatus = 2
WHERE CourseStudentID=@id", conn, tran))
                            {
                                cmdP.Parameters.AddWithValue("@id", courseStudentID);
                                cmdP.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdH = new SqlCommand(@"
UPDATE CoursePaymentHistory
SET PaymentStatus = 2
WHERE CourseStudentID=@id", conn, tran))
                            {
                                cmdH.Parameters.AddWithValue("@id", courseStudentID);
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

                BindStudents();
                BindEnrolledStudents();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "removedOk",
                    "Swal.fire('Başarılı','Öğrenci kurstan çıkarıldı (Pasif).','success');", true);
            }
            catch (Exception ex)
            {
                string msg = (ex.Message ?? "").Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "removedErr",
                    $"Swal.fire('Hata','İşlem başarısız: {msg}','error');", true);
            }
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = CanAssignCourse ? "assign" : "enrolled";

            int i = (int)ViewState["PageIndex"];
            if (i > 0)
            {
                ViewState["PageIndex"] = i - 1;
                BindStudents();
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = CanAssignCourse ? "assign" : "enrolled";

            int i = (int)ViewState["PageIndex"];
            ViewState["PageIndex"] = i + 1;
            BindStudents();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            hfActiveTab.Value = CanAssignCourse ? "assign" : "enrolled";
            ViewState["PageIndex"] = 0;
            BindStudents();
        }
    }
}
