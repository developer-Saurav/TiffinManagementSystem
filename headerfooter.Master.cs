using System;

namespace tiffinv2
{
    public partial class headerfooter : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Security Check: Redirect to Login if session does not exist
            if (Session["AdminUser"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        // Add this event handler for the Logout button
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}