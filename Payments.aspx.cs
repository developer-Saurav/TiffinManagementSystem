using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace tiffinv2
{
    public partial class Payments : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtPaymentDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                LoadCustomers();
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT CustomerId, Name + ' (' + Phone + ')' AS DisplayName FROM Customer ORDER BY Name", con);
                con.Open();
                ddlCustomer.DataSource = cmd.ExecuteReader();
                ddlCustomer.DataTextField = "DisplayName";
                ddlCustomer.DataValueField = "CustomerId";
                ddlCustomer.DataBind();
                ddlCustomer.Items.Insert(0, new ListItem("-- Select Customer --", "0"));
            }
        }

        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCustomer.SelectedValue != "0")
            {
                int customerId = Convert.ToInt32(ddlCustomer.SelectedValue);
                LoadCustomerSummary(customerId);
                LoadPaymentHistory(customerId);
                pnlSummary.Visible = true;
            }
            else
            {
                pnlSummary.Visible = false;
                gvPaymentHistory.DataSource = null;
                gvPaymentHistory.DataBind();
            }
        }

        private void LoadCustomerSummary(int customerId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // Calculates total billed from DailyOrder vs total paid from Payment table
                string query = @"
                    SELECT 
                        ISNULL((SELECT SUM(GrandTotal) FROM DailyOrder WHERE CustomerId = @CustomerId), 0) AS TotalBilled,
                        ISNULL((SELECT SUM(AmountPaid) FROM Payment WHERE CustomerId = @CustomerId), 0) AS TotalPaid";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        decimal totalBilled = Convert.ToDecimal(rdr["TotalBilled"]);
                        decimal totalPaid = Convert.ToDecimal(rdr["TotalPaid"]);
                        decimal pending = totalBilled - totalPaid;

                        lblTotalBilled.Text = totalBilled.ToString("F2");
                        lblTotalPaid.Text = totalPaid.ToString("F2");
                        lblPendingBalance.Text = pending.ToString("F2");
                    }
                }
            }
        }

        private void LoadPaymentHistory(int customerId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT PaymentDate, AmountPaid, PaymentMode, TransactionNo, Notes FROM Payment WHERE CustomerId = @CustomerId ORDER BY PaymentDate DESC, PaymentId DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPaymentHistory.DataSource = dt;
                gvPaymentHistory.DataBind();
            }
        }

        protected void btnSavePayment_Click(object sender, EventArgs e)
        {
            if (ddlCustomer.SelectedValue == "0")
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Please select a customer!";
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Please enter a valid payment amount!";
                return;
            }

            int customerId = Convert.ToInt32(ddlCustomer.SelectedValue);
            DateTime paymentDate = Convert.ToDateTime(txtPaymentDate.Text);
            string mode = ddlPaymentMode.SelectedValue;
            string txNo = txtTransactionNo.Text.Trim();
            string notes = txtNotes.Text.Trim();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string insertQuery = @"INSERT INTO Payment (CustomerId, PaymentDate, AmountPaid, PaymentMode, TransactionNo, Notes) 
                                       VALUES (@CustomerId, @PaymentDate, @AmountPaid, @PaymentMode, @TransactionNo, @Notes)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);
                cmd.Parameters.AddWithValue("@AmountPaid", amount);
                cmd.Parameters.AddWithValue("@PaymentMode", mode);
                cmd.Parameters.AddWithValue("@TransactionNo", string.IsNullOrEmpty(txNo) ? (object)DBNull.Value : txNo);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblStatus.ForeColor = System.Drawing.Color.Green;
            lblStatus.Text = "Payment recorded successfully!";

            // Reset Input Fields
            txtAmount.Text = "";
            txtTransactionNo.Text = "";
            txtNotes.Text = "";

            // Refresh UI
            LoadCustomerSummary(customerId);
            LoadPaymentHistory(customerId);
        }
    }
}