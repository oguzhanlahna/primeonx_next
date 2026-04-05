using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next.admin
{
    public partial class admin_system_logs : System.Web.UI.Page
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.admin_system_logs.view");

            if (!IsPostBack)
            {
                LoadActionTypeDropdown();
                LoadEntityTypeDropdown();
                BindStats();
                BindLogs();
            }
        }

        private void LoadActionTypeDropdown()
        {
            ddlActionType.Items.Clear();
            ddlActionType.Items.Add(new ListItem("Tümü", ""));

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT DISTINCT ActionType
FROM SystemLogs
WHERE ActionType IS NOT NULL
  AND LTRIM(RTRIM(ActionType)) <> ''
  AND CreatedAt >= DATEADD(DAY, -30, GETDATE())
ORDER BY ActionType", conn))
            {
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string text = dr["ActionType"].ToString();
                        ddlActionType.Items.Add(new ListItem(text, text));
                    }
                }
            }
        }

        private void LoadEntityTypeDropdown()
        {
            ddlEntityType.Items.Clear();
            ddlEntityType.Items.Add(new ListItem("Tümü", ""));

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT DISTINCT EntityType
FROM SystemLogs
WHERE EntityType IS NOT NULL
  AND LTRIM(RTRIM(EntityType)) <> ''
  AND CreatedAt >= DATEADD(DAY, -30, GETDATE())
ORDER BY EntityType", conn))
            {
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string text = dr["EntityType"].ToString();
                        ddlEntityType.Items.Add(new ListItem(text, text));
                    }
                }
            }
        }

        private void BindStats()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT
    COUNT(*) AS TotalLogs,
    SUM(CASE WHEN CAST(CreatedAt AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TodayLogs,
    SUM(CASE WHEN IsSuccess = 1 THEN 1 ELSE 0 END) AS SuccessLogs,
    SUM(CASE WHEN IsSuccess = 0 THEN 1 ELSE 0 END) AS FailedLogs
FROM SystemLogs
WHERE CreatedAt >= DATEADD(DAY, -30, GETDATE())", conn))
            {
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        litTotalLogs.Text = dr["TotalLogs"] != DBNull.Value ? dr["TotalLogs"].ToString() : "0";
                        litTodayLogs.Text = dr["TodayLogs"] != DBNull.Value ? dr["TodayLogs"].ToString() : "0";
                        litSuccessLogs.Text = dr["SuccessLogs"] != DBNull.Value ? dr["SuccessLogs"].ToString() : "0";
                        litFailedLogs.Text = dr["FailedLogs"] != DBNull.Value ? dr["FailedLogs"].ToString() : "0";
                    }
                }
            }
        }

        private void BindLogs()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 200
    LogId,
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
FROM SystemLogs
WHERE
    CreatedAt >= DATEADD(DAY, -30, GETDATE())
    AND
    (
        @Search = ''
        OR ISNULL(Title,'') LIKE '%' + @Search + '%'
        OR ISNULL(Description,'') LIKE '%' + @Search + '%'
        OR ISNULL(UserName,'') LIKE '%' + @Search + '%'
        OR ISNULL(UserRole,'') LIKE '%' + @Search + '%'
        OR ISNULL(PageUrl,'') LIKE '%' + @Search + '%'
        OR ISNULL(IpAddress,'') LIKE '%' + @Search + '%'
    )
    AND (@ActionType = '' OR ActionType = @ActionType)
    AND (@EntityType = '' OR EntityType = @EntityType)
    AND (@Result = '' OR CAST(IsSuccess AS NVARCHAR(1)) = @Result)
ORDER BY LogId DESC", conn))
            {
                cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());
                cmd.Parameters.AddWithValue("@ActionType", ddlActionType.SelectedValue);
                cmd.Parameters.AddWithValue("@EntityType", ddlEntityType.SelectedValue);
                cmd.Parameters.AddWithValue("@Result", ddlResult.SelectedValue);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            gvLogs.DataSource = dt;
            gvLogs.DataBind();

            pnlEmpty.Visible = dt.Rows.Count == 0;
            gvLogs.Visible = dt.Rows.Count > 0;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvLogs.PageIndex = 0;
            BindStats();
            BindLogs();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlActionType.SelectedIndex = 0;
            ddlEntityType.SelectedIndex = 0;
            ddlResult.SelectedIndex = 0;

            gvLogs.PageIndex = 0;
            BindStats();
            BindLogs();
        }

        protected void gvLogs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLogs.PageIndex = e.NewPageIndex;
            BindLogs();
        }

        public string GetActionCss(object value)
        {
            string action = value == null ? "" : value.ToString().Trim().ToLowerInvariant();

            switch (action)
            {
                case "pageview":
                    return "pill-pageview";
                case "create":
                    return "pill-create";
                case "update":
                    return "pill-update";
                case "delete":
                    return "pill-delete";
                case "login":
                    return "pill-login";
                case "logout":
                    return "pill-logout";
                case "unauthorized":
                    return "pill-unauthorized";
                default:
                    return "pill-default";
            }
        }

        public string GetActionText(object value)
        {
            string action = value == null ? "" : value.ToString().Trim();

            if (string.IsNullOrWhiteSpace(action))
                return "-";

            return HttpUtility.HtmlEncode(action);
        }
    }
}