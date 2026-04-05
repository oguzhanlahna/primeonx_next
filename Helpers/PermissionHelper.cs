using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace primeonx_next
{
    public static class PermissionHelper
    {
        private const string SessionPermissionCacheKey = "PermissionCache";

        public static bool Has(string permissionKey)
        {
            if (string.IsNullOrWhiteSpace(permissionKey))
                return false;

            HttpContext context = HttpContext.Current;
            if (context == null || context.Session == null)
                return false;

            object userIdObj = context.Session["UserId"];
            object roleObj = context.Session["UserRole"];

            if (userIdObj == null || roleObj == null)
                return false;

            int userId;
            if (!int.TryParse(userIdObj.ToString(), out userId))
                return false;

            string roleName = roleObj.ToString().Trim().ToLowerInvariant();
            string normalizedPermissionKey = permissionKey.Trim().ToLowerInvariant();

            if (roleName == "superuser")
                return true;

            HashSet<string> permissionCache = GetPermissionCache(userId, roleName);
            return permissionCache.Contains(normalizedPermissionKey);
        }

        public static void Authorize(string permissionKey)
        {
            if (!Has(permissionKey))
            {
                try
                {
                    LogHelper.Log(
                        actionType: "Unauthorized",
                        title: "Yetkisiz erişim denemesi",
                        description: "Permission: " + permissionKey,
                        entityType: "Security",
                        entityId: null,
                        isSuccess: false
                    );
                }
                catch
                {
                }

                string redirectUrl = GetDefaultPage();
                HttpContext.Current.Response.Redirect(redirectUrl, true);
            }
        }

        public static string GetDefaultPage()
        {
            if (Has("page.dashboard.view"))
                return "~/dashboard/dashboard.aspx";

            if (Has("page.course_schedule.view"))
                return "~/courses/course-schedule.aspx";

            if (Has("page.members.view"))
                return "~/members/members.aspx";

            if (Has("page.course_list.view"))
                return "~/courses/course-list.aspx";

            return "~/auth/user-login.aspx";
        }

        public static void ClearCache()
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.Session == null)
                return;

            context.Session.Remove(SessionPermissionCacheKey);
        }

        private static HashSet<string> GetPermissionCache(int userId, string roleName)
        {
            HttpContext context = HttpContext.Current;

            var cached = context.Session[SessionPermissionCacheKey] as HashSet<string>;
            if (cached != null)
                return cached;

            HashSet<string> permissions = LoadPermissionsFromDatabase(userId, roleName);
            context.Session[SessionPermissionCacheKey] = permissions;

            return permissions;
        }

        private static HashSet<string> LoadPermissionsFromDatabase(int userId, string roleName)
        {
            HashSet<string> permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1) Role permissions
                string rolePermissionSql = @"
                    SELECT DISTINCT LOWER(p.PermissionKey) AS PermissionKey
                    FROM RolePermissions rp
                    INNER JOIN Roles r ON rp.RoleId = r.RoleId
                    INNER JOIN Permissions p ON rp.PermissionId = p.PermissionId
                    WHERE r.IsActive = 1
                      AND p.IsActive = 1
                      AND LOWER(r.RoleName) = @RoleName";

                using (SqlCommand cmd = new SqlCommand(rolePermissionSql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleName", roleName);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string key = dr["PermissionKey"] != DBNull.Value
                                ? dr["PermissionKey"].ToString().Trim().ToLowerInvariant()
                                : "";

                            if (!string.IsNullOrWhiteSpace(key))
                                permissions.Add(key);
                        }
                    }
                }

                // 2) User overrides
                string userPermissionSql = @"
                    SELECT LOWER(p.PermissionKey) AS PermissionKey, up.IsAllowed
                    FROM UserPermissions up
                    INNER JOIN Permissions p ON up.PermissionId = p.PermissionId
                    WHERE up.UserId = @UserId
                      AND p.IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(userPermissionSql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string key = dr["PermissionKey"] != DBNull.Value
                                ? dr["PermissionKey"].ToString().Trim().ToLowerInvariant()
                                : "";

                            bool isAllowed = dr["IsAllowed"] != DBNull.Value && Convert.ToBoolean(dr["IsAllowed"]);

                            if (string.IsNullOrWhiteSpace(key))
                                continue;

                            if (isAllowed)
                                permissions.Add(key);
                            else
                                permissions.Remove(key);
                        }
                    }
                }
            }

            return permissions;
        }
    }
}