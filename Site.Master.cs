using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class SiteMaster : MasterPage
    {
        public string UserId { get; set; } = "";

        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            EnsureLoggedIn();

            if (!IsPostBack)
            {
                LoadUserInfo();
                LoadAdminNotifications();
            }

            BuildPermissionBasedMenu();
        }

        private void EnsureLoggedIn()
        {
            if (Session["UserId"] == null || Session["UserRole"] == null)
            {
                Response.Redirect("~/auth/user-login.aspx", true);
            }
        }

        private int CurrentUserId
        {
            get
            {
                object o = Session["UserId"];
                if (o == null) return 0;

                int id;
                return int.TryParse(o.ToString(), out id) ? id : 0;
            }
        }

        private string CurrentUserRole
        {
            get
            {
                object o = Session["UserRole"];
                return o == null ? "" : o.ToString().Trim();
            }
        }

        private bool IsSuperUser
        {
            get
            {
                return CurrentUserRole.Equals("superuser", StringComparison.OrdinalIgnoreCase);
            }
        }

        private void BuildPermissionBasedMenu()
        {
            bool canDashboard = PermissionHelper.Has("page.dashboard.view");
            bool canDashboardFinance = PermissionHelper.Has("page.dashboard_finance.view");
            bool canDashboardAttendance = PermissionHelper.Has("page.dashboard_attendance.view");
            bool canAccountingReport = PermissionHelper.Has("page.accounting_report.view");

            bool canMemberAttendance = PermissionHelper.Has("page.member_attendance.view");
            bool canMemberExpiring = PermissionHelper.Has("page.member_expiring.view");
            bool canMemberUnpaid = PermissionHelper.Has("page.member_unpaid.view");

            menuDashDashboard.Visible = canDashboard;
            menuDashFinance.Visible = canDashboardFinance;
            menuDashAttendanceSummary.Visible = canDashboardAttendance;
            menuDashAccountingReport.Visible = canAccountingReport;

            bool showDashboard =
                canDashboard ||
                canDashboardFinance ||
                canDashboardAttendance ||
                canAccountingReport;

            tabDashboard.Visible = showDashboard;
            MetricaDashboard.Visible = showDashboard;

            bool canCourseSchedule = PermissionHelper.Has("page.course_schedule.view");
            bool canCourseList = PermissionHelper.Has("page.course_list.view");
            bool canCourseAdd = PermissionHelper.Has("page.course_add.view");

            menuCourseSchedule.Visible = canCourseSchedule;
            menuCourseList.Visible = canCourseList;
            menuCourseAdd.Visible = canCourseAdd;

            bool showCoursesMenu =
                canCourseSchedule ||
                canCourseList ||
                canCourseAdd;

            tabInstructor.Visible = showCoursesMenu;
            MetricaInstructor.Visible = showCoursesMenu;

            bool canMembers = PermissionHelper.Has("page.members.view");
            bool canMemberAdd = PermissionHelper.Has("page.member_add.view");
            bool canEduMemberAttendance = PermissionHelper.Has("page.member_attendance.view");
            bool canEduMemberExpiring = PermissionHelper.Has("page.member_expiring.view");
            bool canEduMemberUnpaid = PermissionHelper.Has("page.member_unpaid.view");
            bool canInstructors = PermissionHelper.Has("page.instructors.view");
            bool canInstructorAdd = PermissionHelper.Has("page.instructor_add.view");

            menuEduMembers.Visible = canMembers;
            menuEduMemberAdd.Visible = canMemberAdd;
            menuEduMemberAttendance.Visible = canEduMemberAttendance;
            menuEduMemberExpiring.Visible = canEduMemberExpiring;
            menuEduMemberUnpaid.Visible = canEduMemberUnpaid;
            menuEduInstructors.Visible = canInstructors;
            menuEduInstructorAdd.Visible = canInstructorAdd;

            bool showStudentMenu =
                canMembers ||
                canMemberAdd ||
                canEduMemberAttendance ||
                canEduMemberExpiring ||
                canEduMemberUnpaid ||
                canInstructors ||
                canInstructorAdd;

            tabStudentCourse.Visible = showStudentMenu;
            MetricaStudentCourse.Visible = showStudentMenu;

            bool canUsers = PermissionHelper.Has("page.admin_users.view");
            bool canNewUser = PermissionHelper.Has("page.admin_user_add.view");
            bool canRolePermissions = PermissionHelper.Has("page.admin_role_permissions.view");
            bool canSystemLogs = PermissionHelper.Has("page.admin_system_logs.view");

            menuUsersAdminUsers.Visible = canUsers;
            menuUsersAdminNewUser.Visible = canNewUser;
            menuUsersRolePermissions.Visible = canRolePermissions;
            menuUsersSystemLogs.Visible = canSystemLogs;

            bool showUsers =
                canUsers ||
                canNewUser ||
                canRolePermissions ||
                canSystemLogs;

            tabUsers.Visible = showUsers;
            MetricaUsers.Visible = showUsers;

            bool canNotificationCenter = PermissionHelper.Has("page.notification_center.view");
            bool canAdminNotificationBroadcast = PermissionHelper.Has("page.admin_notification_broadcast.view");

            menuNotificationsCenter.Visible = canNotificationCenter;
            menuNotificationsBroadcast.Visible = canAdminNotificationBroadcast;

            bool showNotifications =
                canNotificationCenter ||
                canAdminNotificationBroadcast;

            tabNotifications.Visible = showNotifications;
            MetricaNotifications.Visible = showNotifications;

            bool canCmsWebsite = IsSuperUser;
            bool canCmsBlogs = IsSuperUser;
            bool canCmsCreateBlog = IsSuperUser;

            menuCmsWebsite.Visible = canCmsWebsite;
            menuCmsBlogs.Visible = canCmsBlogs;
            menuCmsCreateBlog.Visible = canCmsCreateBlog;

            bool showCms =
                canCmsWebsite ||
                canCmsBlogs ||
                canCmsCreateBlog;

            tabPages.Visible = showCms;
            MetricaPages.Visible = showCms;

            bool canQuickCourseSchedule = PermissionHelper.Has("page.course_schedule.view");
            bool canQuickDashboard = PermissionHelper.Has("page.dashboard.view");
            bool canQuickMembers = PermissionHelper.Has("page.members.view");
            bool canQuickCourseList = PermissionHelper.Has("page.course_list.view");
            bool canQuickMemberExpiring = PermissionHelper.Has("page.member_expiring.view");
            bool canQuickMemberUnpaid = PermissionHelper.Has("page.member_unpaid.view");

            menuQuickCourseSchedule.Visible = canQuickCourseSchedule;
            menuQuickDashboard.Visible = canQuickDashboard;
            menuQuickMembers.Visible = canQuickMembers;
            menuQuickCourseList.Visible = canQuickCourseList;
            menuQuickMemberExpiring.Visible = canQuickMemberExpiring;
            menuQuickMemberUnpaid.Visible = canQuickMemberUnpaid;

            bool showQuickMenu =
                canQuickCourseSchedule ||
                canQuickDashboard ||
                canQuickMembers ||
                canQuickCourseList ||
                canQuickMemberExpiring ||
                canQuickMemberUnpaid;

            tabQuickMenu.Visible = showQuickMenu;
            MetricaQuickMenu.Visible = showQuickMenu;
        }

        private void LoadUserInfo()
        {
            if (Session["UserId"] == null)
                return;

            UserId = Session["UserId"].ToString();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT FirstName, Surname, ProfilePic
                    FROM Users
                    WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string firstName = dr["FirstName"] != DBNull.Value ? dr["FirstName"].ToString() : "";
                            string surname = dr["Surname"] != DBNull.Value ? dr["Surname"].ToString() : "";
                            string profilePic = dr["ProfilePic"] != DBNull.Value ? dr["ProfilePic"].ToString() : "";

                            Session["FirstName"] = firstName;
                            Session["Surname"] = surname;

                            lblUserFullName.InnerText = (firstName + " " + surname).Trim();
                            aTopbarProfile.HRef = ResolveUrl("~/admin/admin-user-edit.aspx?id=" + UserId);

                            if (!string.IsNullOrWhiteSpace(profilePic))
                            {
                                imgUserPhoto.ImageUrl = ResolveProfileImage(profilePic);
                                imgUserPhoto.Visible = true;
                                spnDefaultUserPhoto.Visible = false;
                            }
                            else
                            {
                                imgUserPhoto.Visible = false;
                                spnDefaultUserPhoto.Visible = true;

                                string initials = "";
                                if (!string.IsNullOrWhiteSpace(firstName)) initials += firstName.Substring(0, 1).ToUpperInvariant();
                                if (!string.IsNullOrWhiteSpace(surname)) initials += surname.Substring(0, 1).ToUpperInvariant();
                                if (string.IsNullOrWhiteSpace(initials)) initials = "U";

                                spnDefaultUserPhoto.InnerText = initials;
                            }
                        }
                    }
                }
            }
        }

        private string ResolveProfileImage(string profilePic)
        {
            if (string.IsNullOrWhiteSpace(profilePic))
                return ResolveUrl("~/assets/images/users/user-default.png");

            if (profilePic.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                profilePic.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return profilePic;

            return ResolveUrl("~/" + profilePic.TrimStart('/'));
        }

        private void LoadAdminNotifications()
        {
            pnlAdminNotificationsEmpty.Visible = false;
            pnlNotificationBadge.Visible = false;
            litUnreadNotificationCount.Text = "";
            litNotificationHeaderInfo.Text = "";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
SELECT TOP 10
    an.AdminNotificationID,
    an.Title,
    an.Message,
    an.NotificationType,
    an.Severity,
    an.AudienceType,
    an.AudienceValue,
    an.LinkUrl,
    an.CreatedAt,
    CASE WHEN anr.AdminNotificationReadID IS NULL THEN 0 ELSE 1 END AS IsRead
FROM dbo.AdminNotifications an
LEFT JOIN dbo.AdminNotificationReads anr
    ON anr.AdminNotificationID = an.AdminNotificationID
   AND anr.UserID = @UserID
WHERE an.IsActive = 1
  AND (an.ExpireAt IS NULL OR an.ExpireAt >= GETDATE())
  AND
  (
      @IsSuperUser = 1
      OR ISNULL(an.AudienceType, 'all') = 'all'
      OR (an.AudienceType = 'user' AND TRY_CAST(an.AudienceValue AS INT) = @UserID)
      OR (an.AudienceType = 'role' AND LOWER(ISNULL(an.AudienceValue,'')) = LOWER(@UserRole))
      OR (an.AudienceType = 'permission' AND ISNULL(an.AudienceValue,'') <> '')
  )
ORDER BY
    CASE WHEN anr.AdminNotificationReadID IS NULL THEN 0 ELSE 1 END ASC,
    an.CreatedAt DESC,
    an.AdminNotificationID DESC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUserId;
                    cmd.Parameters.Add("@UserRole", SqlDbType.NVarChar, 100).Value = CurrentUserRole;
                    cmd.Parameters.Add("@IsSuperUser", SqlDbType.Bit).Value = IsSuperUser;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        dt.Load(r);
                    }
                }

                conn.Close();
            }

            if (!dt.Columns.Contains("CreatedAtText")) dt.Columns.Add("CreatedAtText", typeof(string));
            if (!dt.Columns.Contains("SeverityClass")) dt.Columns.Add("SeverityClass", typeof(string));
            if (!dt.Columns.Contains("MessageShort")) dt.Columns.Add("MessageShort", typeof(string));
            if (!dt.Columns.Contains("LinkUrlSafe")) dt.Columns.Add("LinkUrlSafe", typeof(string));

            int unreadCount = 0;

            foreach (DataRow row in dt.Rows)
            {
                string audienceType = row["AudienceType"] == DBNull.Value ? "all" : row["AudienceType"].ToString().Trim();
                string audienceValue = row["AudienceValue"] == DBNull.Value ? "" : row["AudienceValue"].ToString().Trim();

                if (!CanCurrentUserSeeNotification(audienceType, audienceValue))
                {
                    row.Delete();
                    continue;
                }

                bool isRead = row["IsRead"] != DBNull.Value && Convert.ToInt32(row["IsRead"]) == 1;
                if (!isRead) unreadCount++;

                string severity = row["Severity"] == DBNull.Value ? "info" : row["Severity"].ToString().Trim().ToLowerInvariant();
                row["SeverityClass"] = GetSeverityCss(severity);

                string message = row["Message"] == DBNull.Value ? "" : row["Message"].ToString();
                if (message.Length > 120)
                    message = message.Substring(0, 120) + "...";
                row["MessageShort"] = HttpUtility.HtmlEncode(message);

                DateTime createdAt = row["CreatedAt"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["CreatedAt"]);
                row["CreatedAtText"] = createdAt.ToString("dd.MM.yyyy HH:mm", new CultureInfo("tr-TR"));

                string linkUrl = row["LinkUrl"] == DBNull.Value ? "" : row["LinkUrl"].ToString().Trim();
                if (string.IsNullOrWhiteSpace(linkUrl))
                {
                    linkUrl = ResolveUrl("~/admin/admin-system-logs.aspx");
                }
                else if (linkUrl.StartsWith("~/"))
                {
                    linkUrl = ResolveUrl(linkUrl);
                }

                row["LinkUrlSafe"] = linkUrl;
            }

            dt.AcceptChanges();

            if (dt.Rows.Count == 0)
            {
                rptAdminNotifications.DataSource = null;
                rptAdminNotifications.DataBind();
                pnlAdminNotificationsEmpty.Visible = true;
                return;
            }

            rptAdminNotifications.DataSource = dt;
            rptAdminNotifications.DataBind();

            if (unreadCount > 0)
            {
                pnlNotificationBadge.Visible = true;
                litUnreadNotificationCount.Text = unreadCount > 99 ? "99+" : unreadCount.ToString();
                litNotificationHeaderInfo.Text = "<span class='badge badge-soft-danger'>" + (unreadCount > 99 ? "99+" : unreadCount.ToString()) + " yeni</span>";
            }
        }

        private bool CanCurrentUserSeeNotification(string audienceType, string audienceValue)
        {
            if (IsSuperUser)
                return true;

            audienceType = (audienceType ?? "").Trim().ToLowerInvariant();
            audienceValue = (audienceValue ?? "").Trim();

            if (string.IsNullOrWhiteSpace(audienceType) || audienceType == "all")
                return true;

            if (audienceType == "role")
                return CurrentUserRole.Equals(audienceValue, StringComparison.OrdinalIgnoreCase);

            if (audienceType == "user")
            {
                int userId;
                return int.TryParse(audienceValue, out userId) && userId == CurrentUserId;
            }

            if (audienceType == "permission")
                return !string.IsNullOrWhiteSpace(audienceValue) && PermissionHelper.Has(audienceValue);

            return false;
        }

        private string GetSeverityCss(string severity)
        {
            switch (severity)
            {
                case "success": return "notif-sev-success";
                case "warning": return "notif-sev-warning";
                case "danger":
                case "error": return "notif-sev-danger";
                default: return "notif-sev-info";
            }
        }

        protected void rptAdminNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "openNotification")
                return;

            int adminNotificationId;
            if (e.CommandArgument == null || !int.TryParse(e.CommandArgument.ToString(), out adminNotificationId) || adminNotificationId <= 0)
                return;

            string linkUrl = ResolveUrl("~/admin/admin-system-logs.aspx");

            HiddenField hfNotificationLinkUrl = e.Item.FindControl("hfNotificationLinkUrl") as HiddenField;
            if (hfNotificationLinkUrl != null && !string.IsNullOrWhiteSpace(hfNotificationLinkUrl.Value))
                linkUrl = hfNotificationLinkUrl.Value;

            MarkAdminNotificationAsRead(adminNotificationId, CurrentUserId);

            Response.Redirect(linkUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void MarkAdminNotificationAsRead(int adminNotificationId, int userId)
        {
            if (adminNotificationId <= 0 || userId <= 0)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
IF NOT EXISTS
(
    SELECT 1
    FROM dbo.AdminNotificationReads
    WHERE AdminNotificationID = @AdminNotificationID
      AND UserID = @UserID
)
BEGIN
    INSERT INTO dbo.AdminNotificationReads
    (
        AdminNotificationID,
        UserID,
        ReadAt
    )
    VALUES
    (
        @AdminNotificationID,
        @UserID,
        GETDATE()
    );
END";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@AdminNotificationID", SqlDbType.Int).Value = adminNotificationId;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }
    }
}