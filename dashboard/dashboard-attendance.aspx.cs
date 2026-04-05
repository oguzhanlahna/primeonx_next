using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class dashboard_attendance : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.dashboard_attendance.view");

            if (!IsPostBack)
            {
                try
                {
                    LoadAttendanceWidgets();
                    LoadTodayAbsents();
                    LoadTopAbsentees30Days();

                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        private void LoadAttendanceWidgets()
        {
            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);
            DateTime last7 = today.AddDays(-6); // today dahil 7 gün

            int todayAbsent = 0;
            int last7AbsentDistinct = 0;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT COUNT(DISTINCT sa.UserID)
FROM StudentAttendance sa
INNER JOIN Users u ON u.UserID = sa.UserID
WHERE LOWER(u.Roles)='student'
  AND u.Status='Active'
  AND sa.AbsentDate >= @Today AND sa.AbsentDate < @Tomorrow;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;
                    object o = cmd.ExecuteScalar();
                    todayAbsent = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                using (var cmd = new SqlCommand(@"
SELECT COUNT(DISTINCT sa.UserID)
FROM StudentAttendance sa
INNER JOIN Users u ON u.UserID = sa.UserID
WHERE LOWER(u.Roles)='student'
  AND u.Status='Active'
  AND sa.AbsentDate >= @Start AND sa.AbsentDate < @Tomorrow;", conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = last7;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;
                    object o = cmd.ExecuteScalar();
                    last7AbsentDistinct = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                }

                conn.Close();
            }

            lblTodayAbsentCount.Text = todayAbsent.ToString();
            lblLast7AbsentDistinct.Text = last7AbsentDistinct.ToString();
        }

        private void LoadTodayAbsents()
        {
            DateTime today = DateTime.Now.Date;
            DateTime tomorrow = today.AddDays(1);

            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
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
)
SELECT TOP 10
    AttendanceID,
    UserID,
    FirstName,
    Surname,
    AbsentDate,
    Notification
FROM latestPerUser
WHERE rnUser = 1
ORDER BY AbsentDate DESC, AttendanceID DESC;", conn))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.DateTime).Value = today;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptTodayAbsents.DataSource = null;
                rptTodayAbsents.DataBind();
                pnlTodayAbsentsEmpty.Visible = true;
                return;
            }

            pnlTodayAbsentsEmpty.Visible = false;

            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("AbsentDateText", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));
            dt.Columns.Add("HasNotification", typeof(bool));

            foreach (DataRow row in dt.Rows)
            {
                row["FullName"] = ((row["FirstName"]?.ToString() ?? "") + " " + (row["Surname"]?.ToString() ?? "")).Trim();
                DateTime d = Convert.ToDateTime(row["AbsentDate"]);
                row["AbsentDateText"] = d.ToString("dd.MM.yyyy");
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();

                string notif = row["Notification"] == DBNull.Value ? "" : row["Notification"].ToString().Trim();
                row["HasNotification"] = !string.IsNullOrWhiteSpace(notif);
            }

            rptTodayAbsents.DataSource = dt;
            rptTodayAbsents.DataBind();
        }

        private void LoadTopAbsentees30Days()
        {
            DateTime today = DateTime.Now.Date;
            DateTime start = today.AddDays(-29);
            DateTime tomorrow = today.AddDays(1);

            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT TOP 10
    u.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName,
    COUNT(1) AS AbsentCount
FROM StudentAttendance sa
INNER JOIN Users u ON u.UserID = sa.UserID
WHERE LOWER(u.Roles)='student'
  AND u.Status='Active'
  AND sa.AbsentDate >= @Start AND sa.AbsentDate < @Tomorrow
GROUP BY u.UserID, u.FirstName, u.Surname
ORDER BY COUNT(1) DESC, u.UserID DESC;", conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = start;
                    cmd.Parameters.Add("@Tomorrow", SqlDbType.DateTime).Value = tomorrow;

                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptTopAbsentees.DataSource = null;
                rptTopAbsentees.DataBind();
                pnlTopAbsenteesEmpty.Visible = true;
                return;
            }

            pnlTopAbsenteesEmpty.Visible = false;

            dt.Columns.Add("BadgeCss", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                int c = row["AbsentCount"] == DBNull.Value ? 0 : Convert.ToInt32(row["AbsentCount"]);
                // 2+ -> warning, 3+ -> danger
                row["BadgeCss"] = c >= 3 ? "badge badge-soft-danger" : (c >= 2 ? "badge badge-soft-warning" : "badge badge-soft-secondary");
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();
            }

            rptTopAbsentees.DataSource = dt;
            rptTopAbsentees.DataBind();
        }
    }
}