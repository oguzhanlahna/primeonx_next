using System;
using System.Collections.Generic;
using System.Web.UI;

namespace primeonx_next
{
    public partial class ticket_details : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMessages();
            }
        }

        private void BindMessages()
        {
            // Örnek veri, normalde DB'den çekersin
            string currentUser = Session["UserName"] != null ? Session["UserName"].ToString() : "Admin";

            List<Message> messages = new List<Message>
            {
                new Message { UserName = "Admin", UserAvatar = "~/assets/images/users/user-1.jpg", MessageText = "Hello, how can I help you?", SentTime = "10:00 AM", IsCurrentUser = currentUser == "Admin" },
                new Message { UserName = "Customer", UserAvatar = "~/assets/images/users/user-2.jpg", MessageText = "I have an issue with my order.", SentTime = "10:05 AM", IsCurrentUser = currentUser == "Customer" },
                new Message { UserName = "Admin", UserAvatar = "~/assets/images/users/user-1.jpg", MessageText = "Can you provide your order number?", SentTime = "10:07 AM", IsCurrentUser = currentUser == "Admin" }
            };

            rptMessages.DataSource = messages;
            rptMessages.DataBind();
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtReply.Text.Trim()))
            {
                // Yeni mesajı DB'ye kaydetme işlemi burada yapılacak
                // Örnek olarak session'daki kullanıcıyı alıyoruz
                string currentUser = Session["UserName"] != null ? Session["UserName"].ToString() : "Admin";

                // Mesajı ekle
                List<Message> messages = new List<Message>
                {
                    new Message { UserName = currentUser, UserAvatar = "~/assets/images/users/user-1.jpg", MessageText = txtReply.Text.Trim(), SentTime = DateTime.Now.ToShortTimeString(), IsCurrentUser = true }
                };

                // Tekrar bind
                rptMessages.DataSource = messages;
                rptMessages.DataBind();

                // Textbox temizle
                txtReply.Text = "";
            }
        }
    }

    public class Message
    {
        public string UserName { get; set; }
        public string UserAvatar { get; set; }
        public string MessageText { get; set; }
        public string SentTime { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}
