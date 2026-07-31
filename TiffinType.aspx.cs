using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace tiffinv2
{
    public partial class TiffinType : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"] != null
            ? ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString
            : @"Data Source=.;Initial Catalog=tiffinv2;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTiffinTypesGrid();
            }
        }

        // Binds data to GridView to show existing Tiffin Types
        private void BindTiffinTypesGrid()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string selectQuery = "SELECT TiffinID, Name, Price, Description, CreatedAt FROM [dbo].[TiffinType] ORDER BY TiffinID DESC";
                using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvTiffinTypes.DataSource = dt;
                        gvTiffinTypes.DataBind();
                    }
                    catch (Exception ex)
                    {
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                        lblStatus.Text = "Error loading tiffin types: " + ex.Message;
                    }
                }
            }
        }

        // Saves a new Tiffin Type to the database
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string name = txtName.Text.Trim();
                decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
                string description = txtDescription.Text.Trim();

                string insertQuery = @"INSERT INTO [dbo].[TiffinType] ([Name], [Price], [Description], [CreatedAt]) 
                                      VALUES (@Name, @Price, @Description, GETDATE())";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Price", price);

                        if (string.IsNullOrEmpty(description))
                        {
                            cmd.Parameters.AddWithValue("@Description", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Description", description);
                        }

                        try
                        {
                            con.Open();
                            cmd.ExecuteNonQuery();

                            lblStatus.ForeColor = System.Drawing.Color.Green;
                            lblStatus.Text = "Tiffin type added successfully!";

                            ClearForm();
                            BindTiffinTypesGrid(); // Refresh GridView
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
            txtPrice.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }
    }
}