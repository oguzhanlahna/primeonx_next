using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace primeonx_next
{
    public static class LogHelper
    {
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        public static void Log(
            string actionType,
            string title,
            string description = null,
            string entityType = null,
            int? entityId = null,
            bool isSuccess = true)
        {
            try
            {
                HttpContext context = HttpContext.Current;

                int? userId = null;
                string userName = null;
                string userRole = null;
                string pageUrl = null;
                string ipAddress = null;
                string httpMethod = null;

                if (context != null)
                {
                    if (context.Session != null)
                    {
                        if (context.Session["UserId"] != null &&
                            int.TryParse(context.Session["UserId"].ToString(), out int parsedUserId))
                        {
                            userId = parsedUserId;
                        }

                        if (context.Session["UserName"] != null)
                            userName = context.Session["UserName"].ToString();

                        if (string.IsNullOrWhiteSpace(userName))
                        {
                            string firstName = context.Session["FirstName"] != null ? context.Session["FirstName"].ToString() : "";
                            string surname = context.Session["Surname"] != null ? context.Session["Surname"].ToString() : "";
                            string fullName = (firstName + " " + surname).Trim();
                            if (!string.IsNullOrWhiteSpace(fullName))
                                userName = fullName;
                        }

                        if (context.Session["UserRole"] != null)
                            userRole = context.Session["UserRole"].ToString();
                    }

                    if (context.Request != null)
                    {
                        pageUrl = context.Request.RawUrl;
                        ipAddress = GetIpAddress(context);
                        httpMethod = context.Request.HttpMethod;
                    }
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO SystemLogs
(
    UserId,
    UserName,
    UserRole,
    ActionType,
    EntityType,
    EntityId,
    Title,
    Description,
    PageUrl,
    IpAddress,
    HttpMethod,
    IsSuccess,
    CreatedAt
)
VALUES
(
    @UserId,
    @UserName,
    @UserRole,
    @ActionType,
    @EntityType,
    @EntityId,
    @Title,
    @Description,
    @PageUrl,
    @IpAddress,
    @HttpMethod,
    @IsSuccess,
    GETDATE()
)", conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 200).Value = string.IsNullOrWhiteSpace(userName) ? (object)DBNull.Value : userName;
                    cmd.Parameters.Add("@UserRole", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(userRole) ? (object)DBNull.Value : userRole;
                    cmd.Parameters.Add("@ActionType", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(actionType) ? "Unknown" : actionType.Trim();
                    cmd.Parameters.Add("@EntityType", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(entityType) ? (object)DBNull.Value : entityType.Trim();
                    cmd.Parameters.Add("@EntityId", SqlDbType.Int).Value = (object)entityId ?? DBNull.Value;
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 250).Value = string.IsNullOrWhiteSpace(title) ? "System Log" : title.Trim();
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim();
                    cmd.Parameters.Add("@PageUrl", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(pageUrl) ? (object)DBNull.Value : pageUrl;
                    cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(ipAddress) ? (object)DBNull.Value : ipAddress;
                    cmd.Parameters.Add("@HttpMethod", SqlDbType.NVarChar, 10).Value = string.IsNullOrWhiteSpace(httpMethod) ? (object)DBNull.Value : httpMethod;
                    cmd.Parameters.Add("@IsSuccess", SqlDbType.Bit).Value = isSuccess;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Log sistemi ana akışı bozmasın.
            }
        }

        public static void LogPageView(string pageTitle = null)
        {
            // PageView logları performans ve tablo şişmesini önlemek için kapatıldı.
        }

        public static void LogUnauthorized(string title, string description = null)
        {
            Log(
                actionType: "Unauthorized",
                title: title,
                description: description,
                entityType: "Security",
                entityId: null,
                isSuccess: false
            );
        }

        private static string GetIpAddress(HttpContext context)
        {
            if (context == null || context.Request == null)
                return null;

            string ip = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrWhiteSpace(ip))
            {
                string[] parts = ip.Split(',');
                if (parts.Length > 0)
                    return parts[0].Trim();
            }

            ip = context.Request.ServerVariables["REMOTE_ADDR"];
            if (!string.IsNullOrWhiteSpace(ip))
                return ip.Trim();

            return context.Request.UserHostAddress;
        }
    }
}