using System;
using System.Web.UI;

namespace primeonx_next
{
    public class BasePage : Page
    {
        protected virtual string[] AllowedRoles
        {
            get { return null; }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (Session["UserId"] == null || Session["UserRole"] == null)
            {
                Response.Redirect("~/auth/user-login.aspx");
                return;
            }

            if (AllowedRoles != null && AllowedRoles.Length > 0)
            {
                string currentRole = Session["UserRole"].ToString().Trim().ToLower();
                bool hasAccess = false;

                foreach (string role in AllowedRoles)
                {
                    if (currentRole == role.Trim().ToLower())
                    {
                        hasAccess = true;
                        break;
                    }
                }

                if (!hasAccess)
                {
                    Response.Redirect("~/dashboard");
                    return;
                }
            }

            base.OnLoad(e);
        }
    }
}