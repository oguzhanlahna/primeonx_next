using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace primeonx_next
{
    public partial class instructors : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private const string InstructorRole = "Instructor";

        protected void Page_Load(object sender, EventArgs e)
        {

            PermissionHelper.Authorize("page.instructor_add.view");
            if (!IsPostBack)
            {
                BindPage();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindPage();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            txtSearchUserID.Text = "";
            txtSearchEmail.Text = "";
            txtSearchPhone.Text = "";
            ddlStatus.SelectedIndex = 0;

            BindPage();
        }

        private void BindPage()
        {
            LoadStats();
            LoadInstructors();
        }

        private void LoadStats()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        COUNT(*) AS TotalCount,
                        SUM(CASE WHEN ISNULL(status,'') = 'Active' THEN 1 ELSE 0 END) AS ActiveCount,
                        SUM(CASE WHEN ISNULL(status,'') = 'Passive' THEN 1 ELSE 0 END) AS PassiveCount
                    FROM users
                    WHERE roles = @Role", conn))
                {
                    cmd.Parameters.AddWithValue("@Role", InstructorRole);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            litTotalCount.Text = dr["TotalCount"] == DBNull.Value ? "0" : dr["TotalCount"].ToString();
                            litActiveCount.Text = dr["ActiveCount"] == DBNull.Value ? "0" : dr["ActiveCount"].ToString();
                            litPassiveCount.Text = dr["PassiveCount"] == DBNull.Value ? "0" : dr["PassiveCount"].ToString();
                        }
                        else
                        {
                            litTotalCount.Text = "0";
                            litActiveCount.Text = "0";
                            litPassiveCount.Text = "0";
                        }
                    }
                }

                using (SqlCommand cmdFiltered = new SqlCommand(BuildListQuery(true), conn))
                {
                    AddFilterParameters(cmdFiltered);

                    object result = cmdFiltered.ExecuteScalar();
                    litFilteredCount.Text = result == null || result == DBNull.Value ? "0" : result.ToString();
                }
            }
        }

        private void LoadInstructors()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(BuildListQuery(false), conn))
            {
                AddFilterParameters(cmd);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptInstructors.DataSource = dt;
            rptInstructors.DataBind();

            pnlEmpty.Visible = dt.Rows.Count == 0;
        }

        private string BuildListQuery(bool countOnly)
        {
            string selectPart = countOnly
                ? "SELECT COUNT(*)"
                : @"SELECT 
                        UserID,
                        firstname,
                        surname,
                        email,
                        phone,
                        username,
                        roles,
                        status,
                        CreatedDate";

            string sql = selectPart + @"
                FROM users
                WHERE roles = @Role";

            if (!string.IsNullOrWhiteSpace(txtSearchName.Text))
            {
                sql += @" AND (
                            ISNULL(firstname,'') + ' ' + ISNULL(surname,'') LIKE @SearchName
                            OR ISNULL(surname,'') + ' ' + ISNULL(firstname,'') LIKE @SearchName
                         )";
            }

            if (!string.IsNullOrWhiteSpace(txtSearchUserID.Text))
            {
                sql += " AND CAST(UserID AS NVARCHAR(50)) LIKE @SearchUserID";
            }

            if (!string.IsNullOrWhiteSpace(txtSearchEmail.Text))
            {
                sql += " AND ISNULL(email,'') LIKE @SearchEmail";
            }

            if (!string.IsNullOrWhiteSpace(txtSearchPhone.Text))
            {
                sql += " AND ISNULL(phone,'') LIKE @SearchPhone";
            }

            if (!string.IsNullOrWhiteSpace(ddlStatus.SelectedValue))
            {
                sql += " AND ISNULL(status,'') = @Status";
            }

            if (!countOnly)
            {
                sql += " ORDER BY UserID DESC";
            }

            return sql;
        }

        private void AddFilterParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@Role", InstructorRole);

            if (!string.IsNullOrWhiteSpace(txtSearchName.Text))
                cmd.Parameters.AddWithValue("@SearchName", "%" + txtSearchName.Text.Trim() + "%");

            if (!string.IsNullOrWhiteSpace(txtSearchUserID.Text))
                cmd.Parameters.AddWithValue("@SearchUserID", "%" + txtSearchUserID.Text.Trim() + "%");

            if (!string.IsNullOrWhiteSpace(txtSearchEmail.Text))
                cmd.Parameters.AddWithValue("@SearchEmail", "%" + txtSearchEmail.Text.Trim() + "%");

            if (!string.IsNullOrWhiteSpace(txtSearchPhone.Text))
                cmd.Parameters.AddWithValue("@SearchPhone", "%" + txtSearchPhone.Text.Trim() + "%");

            if (!string.IsNullOrWhiteSpace(ddlStatus.SelectedValue))
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
        }

        public string ToText(object value)
        {
            if (value == null || value == DBNull.Value) return "-";

            string text = value.ToString().Trim();
            return string.IsNullOrWhiteSpace(text) ? "-" : Server.HtmlEncode(text);
        }

        public string GetInitials(object firstName, object surname)
        {
            string f = firstName == null || firstName == DBNull.Value ? "" : firstName.ToString().Trim();
            string s = surname == null || surname == DBNull.Value ? "" : surname.ToString().Trim();

            string result = "";
            if (!string.IsNullOrWhiteSpace(f)) result += f.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));
            if (!string.IsNullOrWhiteSpace(s)) result += s.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));

            return string.IsNullOrWhiteSpace(result) ? "IN" : result;
        }

        public string GetStatusCss(object statusObj)
        {
            string status = statusObj == null || statusObj == DBNull.Value ? "" : statusObj.ToString().Trim().ToLowerInvariant();

            switch (status)
            {
                case "active":
                case "aktif":
                    return "pill pill-active";

                case "passive":
                case "pasif":
                    return "pill pill-passive";

                case "suspended":
                case "askıda":
                case "askida":
                    return "pill pill-suspended";

                case "completed":
                case "tamamlandı":
                case "tamamlandi":
                    return "pill pill-completed";

                default:
                    return "pill pill-light";
            }
        }

        public string GetStatusText(object statusObj)
        {
            string status = statusObj == null || statusObj == DBNull.Value ? "" : statusObj.ToString().Trim();

            if (string.IsNullOrWhiteSpace(status))
                return "-";

            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase)) return "Aktif";
            if (status.Equals("Passive", StringComparison.OrdinalIgnoreCase)) return "Pasif";
            if (status.Equals("Suspended", StringComparison.OrdinalIgnoreCase)) return "Askıda";
            if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase)) return "Tamamlandı";

            return Server.HtmlEncode(status);
        }

        public string FormatDate(object dateObj)
        {
            if (dateObj == null || dateObj == DBNull.Value) return "-";

            DateTime dt;
            if (DateTime.TryParse(dateObj.ToString(), out dt))
            {
                return dt.ToString("dd.MM.yyyy");
            }

            return "-";
        }

        public string GetDetailsUrl(object userIdObj)
        {
            string id = userIdObj == null || userIdObj == DBNull.Value ? "0" : userIdObj.ToString();
            return "instructor-details.aspx?id=" + id;
        }
    }
}