using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace tiffinv2
{
    public partial class CustomerInfo : System.Web.UI.Page
    {
        // Update with your SQL Server connection string (or load from Web.config)
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"] != null
            ? ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString
            : @"Data Source=.;Initial Catalog=your_db_name;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadReferenceCustomers();
            }
        }

        // Populates the dropdown with existing customers for referral selection
        private void LoadReferenceCustomers()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT CustomerId, Name + ' (' + Phone + ')' AS DisplayText FROM Customer";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        ddlReferenceCustomer.DataSource = reader;
                        ddlReferenceCustomer.DataTextField = "DisplayText";
                        ddlReferenceCustomer.DataValueField = "CustomerId";
                        ddlReferenceCustomer.DataBind();

                        // Add default empty choice
                        ddlReferenceCustomer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Reference (Optional) --", "0"));
                    }
                    catch (Exception ex)
                    {
                        // Handle DB read error
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                        lblStatus.Text = "Error loading customer list: " + ex.Message;
                    }
                }
            }
        }

        // Inserts new customer into SQL table
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string name = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string address = txtAddress.Text.Trim();

                int? referenceCustomerId = null;
                if (ddlReferenceCustomer.SelectedValue != "0")
                {
                    referenceCustomerId = Convert.ToInt32(ddlReferenceCustomer.SelectedValue);
                }

                string insertQuery = @"INSERT INTO [dbo].[Customer] ([Name], [Phone], [Address], [ReferenceCustomerId]) 
                                      VALUES (@Name, @Phone, @Address, @ReferenceCustomerId)";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);

                        if (referenceCustomerId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@ReferenceCustomerId", referenceCustomerId.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ReferenceCustomerId", DBNull.Value);
                        }

                        try
                        {
                            con.Open();
                            cmd.ExecuteNonQuery();

                            lblStatus.ForeColor = System.Drawing.Color.Green;
                            lblStatus.Text = "Customer registered successfully!";

                            // Clear input fields
                            ClearForm();

                            // Refresh dropdown so the newly added customer can be a referrer
                            LoadReferenceCustomers();
                        }
                        catch (Exception ex)
                        {
                            lblStatus.ForeColor = System.Drawing.Color.Red;
                            lblStatus.Text = "Database Error: " + ex.Message;
                        }
                    }
                }
            }
        }

        private void ClearForm()
        {
            txtName.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtAddress.Text = string.Empty;
            ddlReferenceCustomer.SelectedIndex = 0;
        }
    }
}