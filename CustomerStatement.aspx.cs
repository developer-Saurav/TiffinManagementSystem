using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace tiffinv2
{
    public partial class CustomerStatement : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set default date range to current month
                DateTime now = DateTime.Now;
                txtFromDate.Text = new DateTime(now.Year, now.Month, 1).ToString("yyyy-MM-dd");
                txtToDate.Text = now.ToString("yyyy-MM-dd");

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

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (ddlCustomer.SelectedValue == "0")
            {
                lblStatus.Text = "Please select a customer!";
                pnlStatement.Visible = false;
                return;
            }

            lblStatus.Text = "";
            int customerId = Convert.ToInt32(ddlCustomer.SelectedValue);
            DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
            DateTime toDate = Convert.ToDateTime(txtToDate.Text);

            LoadCustomerDetails(customerId);
            LoadDailyOrderDetails(customerId, fromDate, toDate);

            lblGenDate.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
            lblFromDate.Text = fromDate.ToString("dd-MMM-yyyy");
            lblToDate.Text = toDate.ToString("dd-MMM-yyyy");

            pnlStatement.Visible = true;
        }

        private void LoadCustomerDetails(int customerId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT Name, Phone, Address FROM Customer WHERE CustomerId = @CustomerId", con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        lblCustName.Text = rdr["Name"].ToString();
                        lblCustPhone.Text = rdr["Phone"].ToString();
                        lblCustAddress.Text = rdr["Address"].ToString();
                    }
                }
            }
        }

        private void LoadDailyOrderDetails(int customerId, DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // Fetches day-by-day itemized record
                string query = @"
                    SELECT 
                        m.OrderDate,
                        d.MealType,
                        t.Name AS ItemName,
                        d.Quantity,
                        d.UnitPrice,
                        (d.Quantity * d.UnitPrice) AS LineTotal
                    FROM DailyOrder m
                    INNER JOIN DailyOrderDetail d ON m.DailyOrderId = d.DailyOrderId
                    INNER JOIN TiffinType t ON d.TiffinID = t.TiffinID
                    WHERE m.CustomerId = @CustomerId 
                      AND m.OrderDate BETWEEN @FromDate AND @ToDate
                    ORDER BY m.OrderDate ASC, d.MealType DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDailyDetails.DataSource = dt;
                gvDailyDetails.DataBind();

                // Calculate Totals
                decimal grandTotal = 0;
                int totalQty = 0;

                foreach (DataRow r in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(r["LineTotal"]);
                    totalQty += Convert.ToInt32(r["Quantity"]);
                }

                lblTotalMeals.Text = totalQty.ToString();
                lblGrandTotal.Text = grandTotal.ToString("F2");
            }
        }
    }
}