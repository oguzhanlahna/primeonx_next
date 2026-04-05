using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace primeonx_next
{
    public partial class admin_users : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "superuser", "employee" }; }
        }

        private string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private const int PageSize = 10;

        private int CurrentPage
        {
            get { return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1; }
            set { ViewState["CurrentPage"] = value; }
        }

        private string CurrentFilter
        {
            get { return ViewState["CurrentFilter"] != null ? ViewState["CurrentFilter"].ToString() : ""; }
            set { ViewState["CurrentFilter"] = value; }
        }

        private string CurrentStatus
        {
            get { return ViewState["CurrentStatus"] != null ? ViewState["CurrentStatus"].ToString() : "Active"; }
            set { ViewState["CurrentStatus"] = value; }
        }

        private string CurrentRole
        {
            get { return ViewState["CurrentRole"] != null ? ViewState["CurrentRole"].ToString() : ""; }
            set { ViewState["CurrentRole"] = value; }
        }

        private DataTable allUsers;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_users.view");

            if (!IsPostBack)
            {
                CurrentStatus = "Active";
                SetActiveTab();
                LoadUsers();
            }
            else
            {
                string eventTarget = Request["__EVENTTARGET"];
                string eventArgument = Request["__EVENTARGUMENT"];

                if (eventTarget == "StatusFilter")
                {
                    CurrentStatus = eventArgument;
                    CurrentPage = 1;
                    SetActiveTab();
                    LoadUsers();
                }
            }
        }

        public int GetRoleCount(string role)
        {
            if (allUsers == null) return 0;
            return allUsers.AsEnumerable().Count(r =>
                string.Equals(Convert.ToString(r["Roles"]), role, StringComparison.OrdinalIgnoreCase));
        }

        public int GetStatusCount(string status)
        {
            if (allUsers == null) return 0;
            return allUsers.AsEnumerable().Count(r =>
                string.Equals(Convert.ToString(r["Status"]), status, StringComparison.OrdinalIgnoreCase));
        }

        private void SetActiveTab()
        {
            tabActive.Attributes["class"] = CurrentStatus == "Active" ? "nav-link active" : "nav-link";
            tabPassive.Attributes["class"] = CurrentStatus == "Passive" ? "nav-link active" : "nav-link";
            tabAll.Attributes["class"] = CurrentStatus == "All" ? "nav-link active" : "nav-link";
        }

        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT * FROM users WHERE (ISNULL(FirstName,'') + ' ' + ISNULL(Surname,'') LIKE @filter)";
                if (CurrentStatus != "All") sql += " AND Status=@status";
                if (!string.IsNullOrEmpty(CurrentRole)) sql += " AND Roles=@role";
                sql += " ORDER BY CreatedDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@filter", "%" + CurrentFilter + "%");

                if (CurrentStatus != "All")
                    da.SelectCommand.Parameters.AddWithValue("@status", CurrentStatus);

                if (!string.IsNullOrEmpty(CurrentRole))
                    da.SelectCommand.Parameters.AddWithValue("@role", CurrentRole);

                DataTable dt = new DataTable();
                da.Fill(dt);
                allUsers = dt;

                if (dt.Rows.Count > 0)
                {
                    var pagedRows = dt.AsEnumerable()
                        .Skip((CurrentPage - 1) * PageSize)
                        .Take(PageSize);

                    if (pagedRows.Any())
                    {
                        rptUsers.DataSource = pagedRows.CopyToDataTable();
                        rptUsers.DataBind();
                        pnlEmpty.Visible = false;
                    }
                    else
                    {
                        rptUsers.DataSource = null;
                        rptUsers.DataBind();
                        pnlEmpty.Visible = true;
                    }
                }
                else
                {
                    rptUsers.DataSource = null;
                    rptUsers.DataBind();
                    pnlEmpty.Visible = true;
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            CurrentFilter = txtSearch.Text.Trim();
            CurrentPage = 1;
            LoadUsers();
        }

        protected void ddlRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentRole = ddlRoleFilter.SelectedValue;
            CurrentPage = 1;
            LoadUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentFilter = txtSearch.Text.Trim();
            CurrentRole = ddlRoleFilter.SelectedValue;
            CurrentPage = 1;
            LoadUsers();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlRoleFilter.SelectedIndex = 0;

            CurrentFilter = "";
            CurrentRole = "";
            CurrentPage = 1;

            LoadUsers();
        }

        protected void rptUsers_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            LinkButton btnToggleStatus = e.Item.FindControl("btnToggleStatus") as LinkButton;
            if (btnToggleStatus == null)
                return;

            string currentStatus = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "Status"));
            string actionText = string.Equals(currentStatus, "Active", StringComparison.OrdinalIgnoreCase)
                ? "pasife alınacak"
                : "aktife alınacak";

            string titleText = string.Equals(currentStatus, "Active", StringComparison.OrdinalIgnoreCase)
                ? "Kullanıcı pasife alınsın mı?"
                : "Kullanıcı aktife alınsın mı?";

            string iconType = string.Equals(currentStatus, "Active", StringComparison.OrdinalIgnoreCase)
                ? "warning"
                : "question";

            string uniqueId = btnToggleStatus.UniqueID;

            btnToggleStatus.OnClientClick = $@"
Swal.fire({{
    title: '{HttpUtility.JavaScriptStringEncode(titleText)}',
    text: 'Bu kullanıcının durumu {HttpUtility.JavaScriptStringEncode(actionText)}.',
    icon: '{iconType}',
    showCancelButton: true,
    confirmButtonText: 'Evet',
    cancelButtonText: 'Hayır',
    reverseButtons: true
}}).then((result) => {{
    if (result.isConfirmed) {{
        __doPostBack('{uniqueId}', '');
    }}
}});
return false;";
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "toggleStatus")
            {
                string oldStatus = null;
                string newStatus = null;
                string role = null;
                string firstName = null;
                string surname = null;
                string email = null;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand getCmd = new SqlCommand("SELECT Status, Roles, FirstName, Surname, Email FROM users WHERE UserID=@UserID", conn))
                    {
                        getCmd.Parameters.AddWithValue("@UserID", userId);
                        using (var rd = getCmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                oldStatus = Convert.ToString(rd["Status"]);
                                role = Convert.ToString(rd["Roles"]);
                                firstName = rd["FirstName"] != DBNull.Value ? rd["FirstName"].ToString() : "";
                                surname = rd["Surname"] != DBNull.Value ? rd["Surname"].ToString() : "";
                                email = rd["Email"] != DBNull.Value ? rd["Email"].ToString() : "";
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(oldStatus))
                    {
                        ShowSwal("Hata", "Kullanıcı bulunamadı.", "error");
                        return;
                    }

                    newStatus = oldStatus == "Active" ? "Passive" : "Active";

                    if (newStatus == "Passive" && string.Equals(role, "student", StringComparison.OrdinalIgnoreCase))
                    {
                        decimal remainingDebt = GetStudentRemainingDebt(conn, userId);
                        if (remainingDebt > 0)
                        {
                            ShowSwal(
                                "İşlem Engellendi",
                                string.Format("Bu öğrencinin {0:N2} ₺ kalan borcu var. Önce ödeme tamamlanmalı.", remainingDebt),
                                "warning"
                            );
                            return;
                        }

                        bool hasActiveCourse = HasStudentCourseRecord(conn, userId);
                        if (hasActiveCourse)
                        {
                            ShowSwal(
                                "İşlem Engellendi",
                                "Bu öğrenci şu anda aktif bir kursun içinde. Önce kurstan çıkarılmalı.",
                                "warning"
                            );
                            return;
                        }
                    }

                    using (SqlCommand updCmd = new SqlCommand("UPDATE users SET Status=@Status WHERE UserID=@UserID", conn))
                    {
                        updCmd.Parameters.AddWithValue("@Status", newStatus);
                        updCmd.Parameters.AddWithValue("@UserID", userId);
                        updCmd.ExecuteNonQuery();
                    }
                }

                try
                {
                    string fullName = (firstName + " " + surname).Trim();
                    if (string.IsNullOrWhiteSpace(fullName))
                        fullName = "UserID: " + userId;

                    string actionTitle = newStatus == "Passive"
                        ? "Kullanıcı pasife alındı"
                        : "Kullanıcı aktife alındı";

                    string description =
                        "Kullanıcı: " + fullName +
                        (!string.IsNullOrWhiteSpace(email) ? " | Email: " + email : "") +
                        " | Rol: " + (string.IsNullOrWhiteSpace(role) ? "-" : role) +
                        " | Eski Durum: " + (string.IsNullOrWhiteSpace(oldStatus) ? "-" : oldStatus) +
                        " | Yeni Durum: " + (string.IsNullOrWhiteSpace(newStatus) ? "-" : newStatus);

                    LogHelper.Log(
                        actionType: "Update",
                        title: actionTitle,
                        description: description,
                        entityType: "User",
                        entityId: userId,
                        isSuccess: true
                    );
                }
                catch
                {
                }

                LoadUsers();

                if (newStatus == "Passive")
                    ShowSwal("Başarılı", "Bu kullanıcı pasife alındı.", "warning");
                else
                    ShowSwal("Başarılı", "Bu kullanıcı aktife alındı.", "success");
            }
        }

        private decimal GetStudentRemainingDebt(SqlConnection openConn, int userId)
        {
            string sql = @"
SELECT ISNULL(SUM(ISNULL(cp.RemainingAmount, 0)), 0)
FROM CoursePayments cp
INNER JOIN CourseStudents cs ON cs.CourseStudentID = cp.CourseStudentID
WHERE cs.UserID = @UserID";

            using (SqlCommand cmd = new SqlCommand(sql, openConn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                object obj = cmd.ExecuteScalar();
                if (obj == null || obj == DBNull.Value) return 0;
                return Convert.ToDecimal(obj);
            }
        }

        private bool HasStudentCourseRecord(SqlConnection openConn, int userId)
        {
            string sql = @"SELECT COUNT(*) FROM CourseStudents WHERE UserID=@UserID AND CourseStatus=N'Aktif'";
            using (SqlCommand cmd = new SqlCommand(sql, openConn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
                CurrentPage--;

            LoadUsers();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            int totalRecords;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM users WHERE (ISNULL(FirstName,'') + ' ' + ISNULL(Surname,'') LIKE @filter)" +
                    (CurrentStatus != "All" ? " AND Status=@status" : "") +
                    (!string.IsNullOrEmpty(CurrentRole) ? " AND Roles=@role" : ""), conn);

                cmd.Parameters.AddWithValue("@filter", "%" + CurrentFilter + "%");

                if (CurrentStatus != "All")
                    cmd.Parameters.AddWithValue("@status", CurrentStatus);

                if (!string.IsNullOrEmpty(CurrentRole))
                    cmd.Parameters.AddWithValue("@role", CurrentRole);

                conn.Open();
                totalRecords = (int)cmd.ExecuteScalar();
            }

            int totalPages = (int)Math.Ceiling((double)totalRecords / PageSize);

            if (CurrentPage < totalPages)
                CurrentPage++;

            LoadUsers();
        }

        private void ShowSwal(string title, string text, string icon)
        {
            var safeTitle = HttpUtility.JavaScriptStringEncode(title);
            var safeText = HttpUtility.JavaScriptStringEncode(text);
            var safeIcon = HttpUtility.JavaScriptStringEncode(icon);
            var key = Guid.NewGuid().ToString("N");
            var js = $"Swal.fire('{safeTitle}','{safeText}','{safeIcon}');";
            ScriptManager.RegisterStartupScript(this, GetType(), key, js, true);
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

            return string.IsNullOrWhiteSpace(result) ? "U" : result;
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
                default:
                    return "pill pill-light";
            }
        }

        public string GetStatusText(object statusObj)
        {
            string status = statusObj == null || statusObj == DBNull.Value ? "" : statusObj.ToString().Trim();

            if (string.IsNullOrWhiteSpace(status)) return "-";
            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase)) return "Aktif";
            if (status.Equals("Passive", StringComparison.OrdinalIgnoreCase)) return "Pasif";

            return Server.HtmlEncode(status);
        }

        public string GetRoleCss(object roleObj)
        {
            string role = roleObj == null || roleObj == DBNull.Value ? "" : roleObj.ToString().Trim().ToLowerInvariant();

            switch (role)
            {
                case "superuser": return "pill pill-superuser";
                case "employee": return "pill pill-employee";
                case "instructor": return "pill pill-instructor";
                case "student": return "pill pill-student";
                case "marketing": return "pill pill-marketing";
                default: return "pill pill-light";
            }
        }

        public string GetRoleText(object roleObj)
        {
            string role = roleObj == null || roleObj == DBNull.Value ? "" : roleObj.ToString().Trim().ToLowerInvariant();

            switch (role)
            {
                case "superuser": return "Yönetici";
                case "employee": return "Personel";
                case "instructor": return "Eğitmen";
                case "student": return "Müşteri";
                case "marketing": return "Pazarlama";
                default: return "-";
            }
        }

        public string GetToggleButtonCss(object statusObj)
        {
            string status = statusObj == null || statusObj == DBNull.Value ? "" : statusObj.ToString().Trim();

            return status.Equals("Active", StringComparison.OrdinalIgnoreCase)
                ? "toggle-btn pause"
                : "toggle-btn play";
        }
    }
}