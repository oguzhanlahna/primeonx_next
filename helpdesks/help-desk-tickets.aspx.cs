using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.DataVisualization.Charting;

namespace primeonx_next
{
    public partial class help_desk_tickets : System.Web.UI.Page
    {
        string conStr = "Data Source=.;Initial Catalog=primeonxDB;Integrated Security=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTicketStats();
                LoadTicketsGrid();
                LoadStatusChart();
                LoadCategoryChart();
            }
        }

        void LoadTicketStats()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                lblTicketsWorked.Text = new SqlCommand("SELECT COUNT(*) FROM Tickets", con).ExecuteScalar().ToString();
                lblTicketsCompleted.Text = new SqlCommand("SELECT COUNT(*) FROM Tickets WHERE Status = 3", con).ExecuteScalar().ToString();
                lblHoursWorked.Text = new SqlCommand("SELECT ISNULL(SUM(ResponseTime),0) FROM Tickets", con).ExecuteScalar().ToString();
            }
        }

        void LoadTicketsGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT 
                        t.TicketID,
                        t.TicketCode,
                        u.FirstName + ' ' + u.Surname AS CustomerName,
                        t.Subject,
                        t.Priority,
                        CASE t.Priority 
                            WHEN 1 THEN 'Low'
                            WHEN 2 THEN 'Medium'
                            WHEN 3 THEN 'High'
                            WHEN 4 THEN 'Critical'
                        END AS PriorityText,
                        t.Status,
                        CASE t.Status
                            WHEN 1 THEN 'Open'
                            WHEN 2 THEN 'Waiting'
                            WHEN 3 THEN 'Resolved'
                            WHEN 4 THEN 'Closed'
                        END AS StatusText,
                        t.ResponseTime AS ResponseTimeText
                    FROM Tickets t
                    LEFT JOIN Users u ON u.UserID = t.CreatedBy
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
        }

        void LoadStatusChart()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT 
                        CASE Status
                            WHEN 1 THEN 'Open'
                            WHEN 2 THEN 'Waiting'
                            WHEN 3 THEN 'Resolved'
                            WHEN 4 THEN 'Closed'
                        END AS StatusText,
                        COUNT(*) AS Total
                    FROM Tickets
                    GROUP BY Status
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chartStatus.Series["StatusSeries"].Points.DataBind(dt.DefaultView, "StatusText", "Total", "");
            }
        }

        void LoadCategoryChart()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT 
                        Category, 
                        COUNT(*) AS Total
                    FROM Tickets
                    GROUP BY Category
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chartCategory.Series["CategorySeries"].Points.DataBind(dt.DefaultView, "Category", "Total", "");
            }
        }

        protected void btnCreateTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("ticket-create.aspx");
        }

        // Helper methods for badge CSS
        protected string GetPriorityClass(object priority)
        {
            switch (priority.ToString())
            {
                case "1": return "badge bg-success";   // Low
                case "2": return "badge bg-primary";   // Medium
                case "3": return "badge bg-warning";   // High
                case "4": return "badge bg-danger";    // Critical
                default: return "badge bg-secondary";
            }
        }

        protected string GetStatusClass(object status)
        {
            switch (status.ToString())
            {
                case "1": return "badge bg-primary";    // Open
                case "2": return "badge bg-warning";    // Waiting
                case "3": return "badge bg-success";    // Resolved
                case "4": return "badge bg-secondary";  // Closed
                default: return "badge bg-secondary";
            }
        }
    }
}
