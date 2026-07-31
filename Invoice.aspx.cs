using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace tiffinv2
{
    public partial class Invoice : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Default range: First day of current month to today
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
                pnlInvoice.Visible = false;
                return;
            }

            lblStatus.Text = "";
            int customerId = Convert.ToInt32(ddlCustomer.SelectedValue);
            DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
            DateTime toDate = Convert.ToDateTime(txtToDate.Text);

            // Load Customer Info
            LoadCustomerInfo(customerId);

            // Load Aggregated Tiffin Orders Total
            decimal totalBilled = GetInvoiceItemsTotal(customerId, fromDate, toDate);

            // Load Customer Payments Received Total
            decimal totalPaid = GetCustomerPaymentsTotal(customerId, fromDate, toDate);

            // Calculate Final Balance Due
            decimal balanceDue = totalBilled - totalPaid;

            // Bind Summary Labels
            lblSubTotal.Text = totalBilled.ToString("F2");
            lblTotalPaid.Text = totalPaid.ToString("F2");
            lblGrandTotal.Text = balanceDue.ToString("F2");

            // Header Meta Info
            lblInvoiceNo.Text = "INV-" + DateTime.Now.ToString("yyyyMM") + "-" + customerId;
            lblInvoiceDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            lblBillingPeriod.Text = fromDate.ToString("dd MMM yyyy") + " to " + toDate.ToString("dd MMM yyyy");

            pnlInvoice.Visible = true;
        }

        private decimal GetInvoiceItemsTotal(int customerId, DateTime fromDate, DateTime toDate)
        {
            decimal total = 0;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                d.MealType,
                t.Name AS ItemName,
                SUM(d.Quantity) AS TotalQty,
                d.UnitPrice,
                SUM(d.Quantity * d.UnitPrice) AS LineTotal
            FROM DailyOrder m
            INNER JOIN DailyOrderDetail d ON m.DailyOrderId = d.DailyOrderId
            INNER JOIN TiffinType t ON d.TiffinID = t.TiffinID
            WHERE m.CustomerId = @CustomerId 
              AND m.OrderDate BETWEEN @FromDate AND @ToDate
            GROUP BY d.MealType, t.Name, d.UnitPrice
            ORDER BY d.MealType, t.Name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvInvoiceItems.DataSource = dt;
                gvInvoiceItems.DataBind();

                foreach (DataRow r in dt.Rows)
                {
                    total += Convert.ToDecimal(r["LineTotal"]);
                }
            }
            return total;
        }

        private decimal GetCustomerPaymentsTotal(int customerId, DateTime fromDate, DateTime toDate)
        {
            decimal totalPaid = 0;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // Fetches sum of payments recorded for this customer in the date range
                string query = @"
            SELECT ISNULL(SUM(AmountPaid), 0) 
            FROM Payment 
            WHERE CustomerId = @CustomerId 
              AND PaymentDate BETWEEN @FromDate AND @ToDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                con.Open();
                totalPaid = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            return totalPaid;
        }

        private void LoadCustomerInfo(int customerId)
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
                        lblCustPhone.Text = "Phone: " + rdr["Phone"].ToString();
                        lblCustAddress.Text = rdr["Address"].ToString();
                    }
                }
            }
        }

        private void LoadInvoiceItems(int customerId, DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // Summarizes total consumed items grouped by meal type and tiffin type
                string query = @"
                    SELECT 
                        d.MealType,
                        t.Name AS ItemName,
                        SUM(d.Quantity) AS TotalQty,
                        d.UnitPrice,
                        SUM(d.Quantity * d.UnitPrice) AS LineTotal
                    FROM DailyOrder m
                    INNER JOIN DailyOrderDetail d ON m.DailyOrderId = d.DailyOrderId
                    INNER JOIN TiffinType t ON d.TiffinID = t.TiffinID
                    WHERE m.CustomerId = @CustomerId 
                      AND m.OrderDate BETWEEN @FromDate AND @ToDate
                    GROUP BY d.MealType, t.Name, d.UnitPrice
                    ORDER BY d.MealType, t.Name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvInvoiceItems.DataSource = dt;
                gvInvoiceItems.DataBind();

                // Calculate Grand Total
                decimal grandTotal = 0;
                foreach (DataRow r in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(r["LineTotal"]);
                }

                lblSubTotal.Text = grandTotal.ToString("F2");
                lblGrandTotal.Text = grandTotal.ToString("F2");
            }
        }
    }
}