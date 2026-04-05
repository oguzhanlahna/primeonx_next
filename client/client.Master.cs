// client.master.cs 
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace primeonx_next.client
{
    public partial class client : System.Web.UI.MasterPage
    {
        public string UserId { get; set; } = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CheckClientSession();
                EnforceClientAuthorization();
                LoadClientInfo();
            }
        }

        private void EnforceClientAuthorization()
        {
            if (Session["UserId"] == null) return;

            string sessionUserId = Session["UserId"].ToString();
            string requestedId = HttpContext.Current.Request.QueryString["id"];
            string currentPath = HttpContext.Current.Request.Url.AbsolutePath.ToLower();

            // client-profile.aspx açıldıysa ve id yoksa otomatik kendi id'sine yönlendir
            if (currentPath.EndsWith("/client/client-profile.aspx") && string.IsNullOrWhiteSpace(requestedId))
            {
                Response.Redirect($"~/client/client-profile.aspx?id={sessionUserId}");
                return;
            }

            if (string.IsNullOrWhiteSpace(requestedId))
                return;

            if (!requestedId.All(char.IsDigit))
            {
                Response.Redirect($"~/client/client-profile.aspx?id={sessionUserId}");
                return;
            }

            if (requestedId != sessionUserId)
            {
                Response.Redirect($"~/client/client-profile.aspx?id={sessionUserId}");
            }
        }

        private void CheckClientSession()
        {
            if (Session["UserId"] == null || Session["UserRole"] == null ||
                !string.Equals(Session["UserRole"].ToString().Trim(), "student", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/auth/user-login.aspx");
            }
        }

        private void LoadClientInfo()
        {
            if (Session["UserId"] == null) return;

            UserId = Session["UserId"].ToString();

            string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT FirstName, Surname, ProfilePic 
                               FROM Users 
                               WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string firstName = dr["FirstName"].ToString();
                            string surname = dr["Surname"].ToString();

                            lblUserFullName.InnerText = $"{firstName} {surname}";

                            string profileLink = $"~/client/client-profile.aspx?id={UserId}";

                            aLogoTop.HRef = ResolveUrl(profileLink);
                            aLogoSide.HRef = ResolveUrl(profileLink);
                            aTopbarProfile.HRef = ResolveUrl(profileLink);
                            aProfilim.HRef = ResolveUrl(profileLink);

                            string profilePic =
                                dr["ProfilePic"] != DBNull.Value &&
                                !string.IsNullOrWhiteSpace(dr["ProfilePic"].ToString())
                                    ? dr["ProfilePic"].ToString()
                                    : null;

                            if (!string.IsNullOrEmpty(profilePic))
                            {
                                imgUserPhoto.ImageUrl = profilePic;
                                imgUserPhoto.Visible = true;
                                spnDefaultUserPhoto.Visible = false;
                            }
                            else
                            {
                                imgUserPhoto.Visible = false;
                                spnDefaultUserPhoto.Visible = true;

                                string initials =
                                    $"{(firstName.Length > 0 ? firstName[0].ToString().ToUpper() : "")}" +
                                    $"{(surname.Length > 0 ? surname[0].ToString().ToUpper() : "")}";

                                spnDefaultUserPhoto.InnerText = initials;
                            }
                        }
                        else
                        {
                            Session.Clear();
                            Response.Redirect("~/auth/user-login.aspx");
                        }
                    }
                }
            }
        }
    }
}