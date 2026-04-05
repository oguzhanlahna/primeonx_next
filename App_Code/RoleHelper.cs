using System;
using System.Linq;
using System.Web;

namespace primeonx_next
{
    public static class RoleHelper
    {
        public static bool IsLoggedIn()
        {
            return HttpContext.Current.Session["UserId"] != null
                && HttpContext.Current.Session["UserRole"] != null;
        }

        public static string GetCurrentRole()
        {
            if (HttpContext.Current.Session["UserRole"] == null)
                return "";

            return HttpContext.Current.Session["UserRole"].ToString().Trim().ToLower();
        }

        public static bool HasAnyRole(params string[] roles)
        {
            string currentRole = GetCurrentRole();

            if (string.IsNullOrWhiteSpace(currentRole))
                return false;

            return roles.Any(r => r.Trim().ToLower() == currentRole);
        }
    }
}