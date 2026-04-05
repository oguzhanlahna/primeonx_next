using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace primeonx_next
{
    public partial class create_ticket : System.Web.UI.Page
    {
        string conStr = "Data Source=.;Initial Catalog=primeonxDB;Integrated Security=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Eğer dropdownları veritabanından doldurmak istersek burada yapabiliriz
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // Önce ticket kodu üret
                string ticketCode = "TCK-" + DateTime.Now.Ticks.ToString().Substring(10);

                string insertTicket = @"
                    INSERT INTO Tickets (TicketCode, CreatedBy, Subject, Category, Priority, Status, CreatedAt)
                    VALUES (@TicketCode, @CreatedBy, @Subject, @Category, @Priority, 1, GETDATE());
                    SELECT CAST(scope_identity() AS int);
                ";

                SqlCommand cmd = new SqlCommand(insertTicket, con);
                cmd.Parameters.AddWithValue("@TicketCode", ticketCode);
                cmd.Parameters.AddWithValue("@CreatedBy", 1); // Müşteri ID: daha sonra session ile değiştirebilirsin
                cmd.Parameters.AddWithValue("@Subject", txtSubject.Text);
                cmd.Parameters.AddWithValue("@Category", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);

                int newTicketID = (int)cmd.ExecuteScalar();

                // TicketMessage ekle
                string insertMessage = @"
                    INSERT INTO TicketMessages (TicketID, SenderID, Message, CreatedAt)
                    VALUES (@TicketID, @SenderID, @Message, GETDATE())
                ";

                SqlCommand msgCmd = new SqlCommand(insertMessage, con);
                msgCmd.Parameters.AddWithValue("@TicketID", newTicketID);
                msgCmd.Parameters.AddWithValue("@SenderID", 1); // Müşteri ID
                msgCmd.Parameters.AddWithValue("@Message", txtMessage.Text);

                msgCmd.ExecuteNonQuery();

                Response.Redirect("help-desk-tickets.aspx");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("help-desk-tickets.aspx");
        }
    }
}
