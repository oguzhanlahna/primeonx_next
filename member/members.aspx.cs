using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class members : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.members.view");

            if (!IsPostBack)
                BindMembers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindMembers();

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            txtSearchUserID.Text = "";
            txtSearchDocNum.Text = "";
            txtSearchCourse.Text = "";
            ddlStatus.SelectedIndex = 0;
            BindMembers();

        }

        private void BindMembers()
        {
            DataTable dt = GetMembers();

            rptMembers.DataSource = dt;
            rptMembers.DataBind();

            pnlList.Visible = true;
            pnlEmpty.Visible = dt.Rows.Count == 0;

            litTotalCount.Text = dt.Rows.Count.ToString("N0");
            litActiveCount.Text = dt.Select("CourseStatus = 'Aktif'").Length.ToString("N0");
            litSuspendedCount.Text = dt.Select("CourseStatus = 'Askıda'").Length.ToString("N0");
            litDebtCount.Text = dt.Select("RemainingAmount > 0").Length.ToString("N0");
        }

        private DataTable GetMembers()
        {
            DataTable dt = new DataTable();

            string sql = @"
;WITH LastCourse AS
(
    SELECT
        cs.UserID,
        cs.CourseStudentID,
        cs.CourseID,
        cs.CourseStatus,
        cs.EndDate,
        ROW_NUMBER() OVER
        (
            PARTITION BY cs.UserID
            ORDER BY
                CASE cs.CourseStatus
                    WHEN N'Aktif' THEN 1
                    WHEN N'Askıda' THEN 2
                    WHEN N'Tamamlandı' THEN 3
                    WHEN N'Pasif' THEN 4
                    ELSE 5
                END,
                ISNULL(cs.EnrollmentDate, cs.Created_Date) DESC,
                cs.CourseStudentID DESC
        ) AS rn
    FROM CourseStudents cs
),
AbsentAgg AS
(
    SELECT sa.UserID, COUNT(1) AS AbsentCount
    FROM StudentAttendance sa
    GROUP BY sa.UserID
)
SELECT
    u.UserID,
    u.FirstName,
    u.Surname,
    u.DocNumber,
    u.Phone,
    c.CourseName,
    ISNULL(ins.FirstName + ' ' + ins.Surname, '-') AS InstructorName,
    lc.CourseStatus,
    CASE
        WHEN lc.EndDate IS NULL THEN NULL
        ELSE DATEDIFF(DAY, CAST(GETDATE() AS date), CAST(lc.EndDate AS date))
    END AS RemainingDays,
    ISNULL(cp.RemainingAmount, ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS RemainingAmount,
    ISNULL(a.AbsentCount, 0) AS AbsentCount
FROM Users u
LEFT JOIN LastCourse lc ON lc.UserID = u.UserID AND lc.rn = 1
LEFT JOIN Courses c ON c.CourseID = lc.CourseID
LEFT JOIN Users ins ON ins.UserID = c.UserID
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = lc.CourseStudentID
LEFT JOIN AbsentAgg a ON a.UserID = u.UserID
WHERE u.Roles = 'Student'
  AND (@Name = '' OR (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) LIKE '%' + @Name + '%' OR (ISNULL(u.Surname,'') + ' ' + ISNULL(u.FirstName,'')) LIKE '%' + @Name + '%')
  AND (@UserID = 0 OR u.UserID = @UserID)
  AND (@DocNumber = '' OR ISNULL(u.DocNumber,'') LIKE '%' + @DocNumber + '%')
  AND (@Course = '' OR ISNULL(c.CourseName,'') LIKE '%' + @Course + '%')
  AND (@CourseStatus = '' OR ISNULL(lc.CourseStatus,'') = @CourseStatus)
ORDER BY
    CASE ISNULL(lc.CourseStatus,'')
        WHEN N'Aktif' THEN 1
        WHEN N'Askıda' THEN 2
        WHEN N'Tamamlandı' THEN 3
        WHEN N'Pasif' THEN 4
        ELSE 5
    END,
    u.FirstName,
    u.Surname;";

            int userId = 0;
            int.TryParse(txtSearchUserID.Text.Trim(), out userId);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = txtSearchName.Text.Trim();
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@DocNumber", SqlDbType.NVarChar, 30).Value = txtSearchDocNum.Text.Trim();
                cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 200).Value = txtSearchCourse.Text.Trim();
                cmd.Parameters.Add("@CourseStatus", SqlDbType.NVarChar, 50).Value = ddlStatus.SelectedValue.Trim();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            return dt;
        }

        protected void rptMembers_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            HiddenField hfUserId = e.Item.FindControl("hfUserId") as HiddenField;
            HtmlAnchor lnkViewDetails = e.Item.FindControl("lnkViewDetails") as HtmlAnchor;

            if (hfUserId == null || lnkViewDetails == null)
                return;

            bool canView = PermissionHelper.Has("page.member_details.view");

            lnkViewDetails.Visible = canView;
            lnkViewDetails.HRef = canView
                ? ResolveUrl("~/member/member-details.aspx?id=" + hfUserId.Value)
                : "javascript:void(0);";
        }

        protected string GetInitials(object firstNameObj, object surnameObj)
        {
            string first = firstNameObj == null || firstNameObj == DBNull.Value ? "" : firstNameObj.ToString().Trim();
            string sur = surnameObj == null || surnameObj == DBNull.Value ? "" : surnameObj.ToString().Trim();

            string a = string.IsNullOrWhiteSpace(first) ? "?" : first.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));
            string b = string.IsNullOrWhiteSpace(sur) ? "" : sur.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));
            return a + b;
        }

        protected string ToText(object value)
        {
            return (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString())) ? "-" : value.ToString();
        }

        protected string FormatMoney(object value)
        {
            decimal amount = 0m;
            if (value != null && value != DBNull.Value)
                decimal.TryParse(value.ToString(), out amount);

            return amount.ToString("N2") + " ₺";
        }

        protected string GetStatusText(object value)
        {
            string text = ToText(value);
            return text == "-" ? "Kayıt Yok" : text;
        }

        protected string GetStatusCss(object value)
        {
            string text = value == null || value == DBNull.Value ? "" : value.ToString().Trim().ToLowerInvariant();

            if (text == "aktif") return "pill pill-active";
            if (text == "askıda" || text == "askida") return "pill pill-suspended";
            if (text == "tamamlandı" || text == "tamamlandi") return "pill pill-completed";
            if (text == "pasif") return "pill pill-passive";
            return "pill pill-light";
        }

        protected string GetDebtCss(object value)
        {
            decimal amount = 0m;
            if (value != null && value != DBNull.Value)
                decimal.TryParse(value.ToString(), out amount);

            return amount > 0 ? "pill pill-debt" : "pill pill-clear";
        }

        protected string GetAttendanceCss(object value)
        {
            int count = 0;
            if (value != null && value != DBNull.Value)
                int.TryParse(value.ToString(), out count);

            return count > 0 ? "pill pill-suspended" : "pill pill-light";
        }

        protected string GetRemainingDaysText(object value, object statusObj)
        {
            string status = statusObj == null || statusObj == DBNull.Value ? "" : statusObj.ToString().Trim().ToLowerInvariant();

            if (value == null || value == DBNull.Value)
                return status == "" ? "-" : "Belirsiz";

            int days;
            if (!int.TryParse(value.ToString(), out days))
                return "-";

            if (days < 0) return "Süresi doldu";
            if (days == 0) return "Bugün";
            return days + " gün";
        }

        protected string GetDetailsUrl(object userIdObj)
        {
            string id = userIdObj == null || userIdObj == DBNull.Value ? "0" : userIdObj.ToString();
            return ResolveUrl("~/member/member-details.aspx?id=" + id);
        }
    }
}