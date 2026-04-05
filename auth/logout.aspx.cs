using System;
using System.Web;
using System.Web.Security;

namespace primeonx_next
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int parsedUserId;
                int? entityUserId = null;

                if (Session["UserId"] != null && int.TryParse(Session["UserId"].ToString(), out parsedUserId))
                    entityUserId = parsedUserId;

                LogHelper.Log(
                    actionType: "Logout",
                    title: "Kullanıcı çıkış yaptı",
                    description: "Session kapatıldı.",
                    entityType: "User",
                    entityId: entityUserId,
                    isSuccess: true
                );
            }
            catch
            {
            }

            FormsAuthentication.SignOut();

            Session.Clear();
            Session.Abandon();

            if (Request.Cookies[".ASPXAUTH"] != null)
            {
                HttpCookie cookie = new HttpCookie(".ASPXAUTH");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            Response.Redirect("~/auth/user-login.aspx");
        }
    }
}