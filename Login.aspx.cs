using System;
using System.Data.SqlClient;
using System.Configuration;

namespace tiffinv2
{
    public partial class Login : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // If already logged in, redirect to home page
            if (!IsPostBack && Session["AdminUser"] != null)
            {
                Response.Redirect("DailyOrder.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT FullName FROM AdminUsers WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    // Authentication Successful -> Store session data
                    Session["AdminUser"] = username;
                    Session["AdminName"] = result.ToString();

                    // Redirect to default feature page
                    Response.Redirect("DailyOrder.aspx");
                }
                else
                {
                    lblError.Text = "Invalid Username or Password!";
                }
            }
        }
    }
}