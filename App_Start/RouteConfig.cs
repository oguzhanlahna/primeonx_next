using System.Web.Routing;

namespace primeonx_next
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.Ignore("{resource}.axd/{*pathInfo}");

            // AUTH
            routes.MapPageRoute("UserLogin", "auth/user-login", "~/auth/user-login.aspx");
            routes.MapPageRoute("Logout", "auth/logout", "~/auth/logout.aspx");
            routes.MapPageRoute("ResetPassword", "auth/reset-password", "~/auth/reset-password.aspx");

            // DEFAULT / SYSTEM
            routes.MapPageRoute("DefaultRoute", "", "~/Default.aspx");

            // DASHBOARD
            routes.MapPageRoute("Dashboard", "dashboard/dashboard", "~/dashboard/dashboard.aspx");
            routes.MapPageRoute("DashboardFinance", "dashboard/dashboard-finance", "~/dashboard/dashboard-finance.aspx");
            routes.MapPageRoute("DashboardAttendance", "dashboard/dashboard-attendance", "~/dashboard/dashboard-attendance.aspx");
            routes.MapPageRoute("AccountingReport", "dashboard/accounting-report", "~/dashboard/accounting-report.aspx");
            routes.MapPageRoute("NotificationCenter", "dashboard/notification-center", "~/dashboard/notification-center.aspx");
            routes.MapPageRoute("PaymentDetails", "dashboard/payment-details", "~/dashboard/payment-details.aspx");
            routes.MapPageRoute("Invoice", "dashboard/invoice", "~/dashboard/invoice.aspx");

            // MEMBER
            routes.MapPageRoute("Members", "members", "~/member/members.aspx");
            routes.MapPageRoute("MemberAdd", "members/member-add", "~/member/member-add.aspx");
            routes.MapPageRoute("MemberDetails", "members/member-details", "~/member/member-details.aspx");
            routes.MapPageRoute("MemberAttendance", "members/member-attendance", "~/member/member-attendance.aspx");
            routes.MapPageRoute("MemberExpiring", "members/member-expring", "~/member/member-expring.aspx");
            routes.MapPageRoute("MemberUnpaid", "members/member-unpaid", "~/member/member-unpaid.aspx");
            routes.MapPageRoute("StudentProgress", "members/studentProgress", "~/member/studentProgress.aspx");

            // COURSES
            routes.MapPageRoute("CourseAdd", "courses/course-add", "~/courses/course-add.aspx");
            routes.MapPageRoute("CourseEdit", "courses/course-edit", "~/courses/course-edit.aspx");
            routes.MapPageRoute("CourseList", "courses/course-list", "~/courses/course-list.aspx");
            routes.MapPageRoute("CourseSchedule", "courses/course-schedule", "~/courses/course-schedule.aspx");
            routes.MapPageRoute("ClientCourseList", "courses/client-course-list", "~/courses/client-course-list.aspx");

            // INSTRUCTOR
            routes.MapPageRoute("Instructors", "instructors", "~/instructor/instructors.aspx");
            routes.MapPageRoute("InstructorAdd", "instructors/instructor-add", "~/instructor/instructor-add.aspx");

            // ADMIN
            routes.MapPageRoute("AdminUsers", "admin/admin-users", "~/admin/admin-users.aspx");
            routes.MapPageRoute("AdminNewUser", "admin/admin-new-user", "~/admin/admin-new-user.aspx");
            routes.MapPageRoute("AdminUserEdit", "admin/admin-user-edit", "~/admin/admin-user-edit.aspx");
        }
    }
}