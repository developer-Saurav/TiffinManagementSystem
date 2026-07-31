using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace tiffinv2
{
    public partial class DailyOrder : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["myConnStr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                LoadCustomers();
                InitializeTables();
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT CustomerId, Name + ' (' + Phone + ')' AS DisplayName FROM Customer", con);
                con.Open();
                ddlCustomer.DataSource = cmd.ExecuteReader();
                ddlCustomer.DataTextField = "DisplayName";
                ddlCustomer.DataValueField = "CustomerId";
                ddlCustomer.DataBind();
                ddlCustomer.Items.Insert(0, new ListItem("-- Select Customer --", "0"));
            }
        }

        private void InitializeTables()
        {
            DataTable dtLunch = CreateOrderTable();
            dtLunch.Rows.Add(0, 1, 0, 0); // Default row
            ViewState["LunchTable"] = dtLunch;
            BindGrid(gvLunch, dtLunch);

            DataTable dtDinner = CreateOrderTable();
            dtDinner.Rows.Add(0, 1, 0, 0); // Default row
            ViewState["DinnerTable"] = dtDinner;
            BindGrid(gvDinner, dtDinner);
        }

        private DataTable CreateOrderTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TiffinID", typeof(int));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("UnitPrice", typeof(decimal));
            dt.Columns.Add("SubTotal", typeof(decimal));
            return dt;
        }

        private void BindGrid(GridView gv, DataTable dt)
        {
            gv.DataSource = dt;
            gv.DataBind();
            PopulateDropdowns(gv, dt);
            CalculateGrandTotal();
        }

        private void PopulateDropdowns(GridView gv, DataTable dt)
        {
            DataTable dtTypes = GetTiffinTypes();
            for (int i = 0; i < gv.Rows.Count; i++)
            {
                GridViewRow row = gv.Rows[i];
                DropDownList ddl = (DropDownList)row.FindControl("ddlTiffinType");
                if (ddl != null)
                {
                    ddl.DataSource = dtTypes;
                    ddl.DataTextField = "Name";
                    ddl.DataValueField = "TiffinID";
                    ddl.DataBind();
                    ddl.Items.Insert(0, new ListItem("-- Select Item --", "0"));

                    // Restore selected value
                    if (dt != null && dt.Rows.Count > i && dt.Rows[i]["TiffinID"] != DBNull.Value)
                    {
                        string selectedVal = dt.Rows[i]["TiffinID"].ToString();
                        if (ddl.Items.FindByValue(selectedVal) != null)
                        {
                            ddl.SelectedValue = selectedVal;
                        }
                    }
                }
            }
        }

        private DataTable GetTiffinTypes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT TiffinID, Name, Price FROM TiffinType", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // --- MISSING EVENT HANDLERS ADDED BELOW ---

        // 1. Handles selection change on Lunch Tiffin DropDown
        protected void ddlLunchItem_Changed(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;
            UpdateRowPriceAndTotal(row, ddl, "LunchTable", gvLunch);
        }

        // 2. Handles selection change on Dinner Tiffin DropDown
        protected void ddlDinnerItem_Changed(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;
            UpdateRowPriceAndTotal(row, ddl, "DinnerTable", gvDinner);
        }

        // 3. Triggered when Quantity changes
        protected void RecalculateTotals(object sender, EventArgs e)
        {
            SyncGridToViewState(gvLunch, "LunchTable");
            SyncGridToViewState(gvDinner, "DinnerTable");
            CalculateGrandTotal();
        }

        // 4. Handles Row Deleting for Lunch Grid
        protected void gvLunch_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["LunchTable"];
            if (dt.Rows.Count > 1)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["LunchTable"] = dt;
                BindGrid(gvLunch, dt);
            }
        }

        // 5. Handles Row Deleting for Dinner Grid
        protected void gvDinner_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["DinnerTable"];
            if (dt.Rows.Count > 1)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["DinnerTable"] = dt;
                BindGrid(gvDinner, dt);
            }
        }

        private void UpdateRowPriceAndTotal(GridViewRow row, DropDownList ddl, string viewStateKey, GridView gv)
        {
            DataTable dt = (DataTable)ViewState[viewStateKey];
            int rowIndex = row.RowIndex;

            if (ddl.SelectedValue != "0")
            {
                int tiffinId = Convert.ToInt32(ddl.SelectedValue);
                decimal price = GetTiffinUnitPrice(tiffinId);

                TextBox txtQty = (TextBox)row.FindControl("txtQty");
                int qty = Convert.ToInt32(string.IsNullOrEmpty(txtQty.Text) ? "1" : txtQty.Text);

                dt.Rows[rowIndex]["TiffinID"] = tiffinId;
                dt.Rows[rowIndex]["Quantity"] = qty;
                dt.Rows[rowIndex]["UnitPrice"] = price;
                dt.Rows[rowIndex]["SubTotal"] = qty * price;
            }
            else
            {
                dt.Rows[rowIndex]["TiffinID"] = 0;
                dt.Rows[rowIndex]["UnitPrice"] = 0;
                dt.Rows[rowIndex]["SubTotal"] = 0;
            }

            ViewState[viewStateKey] = dt;
            BindGrid(gv, dt);
        }

        private decimal GetTiffinUnitPrice(int tiffinId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT Price FROM TiffinType WHERE TiffinID = @TiffinID", con);
                cmd.Parameters.AddWithValue("@TiffinID", tiffinId);
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null ? Convert.ToDecimal(res) : 0;
            }
        }

        private void SyncGridToViewState(GridView gv, string viewStateKey)
        {
            DataTable dt = (DataTable)ViewState[viewStateKey];
            for (int i = 0; i < gv.Rows.Count; i++)
            {
                GridViewRow row = gv.Rows[i];
                DropDownList ddl = (DropDownList)row.FindControl("ddlTiffinType");
                TextBox txtQty = (TextBox)row.FindControl("txtQty");
                Label lblPrice = (Label)row.FindControl("lblPrice");

                if (ddl != null && txtQty != null && dt.Rows.Count > i)
                {
                    int qty = Convert.ToInt32(string.IsNullOrEmpty(txtQty.Text) ? "0" : txtQty.Text);
                    decimal unitPrice = Convert.ToDecimal(string.IsNullOrEmpty(lblPrice.Text) ? "0" : lblPrice.Text);

                    dt.Rows[i]["TiffinID"] = Convert.ToInt32(ddl.SelectedValue);
                    dt.Rows[i]["Quantity"] = qty;
                    dt.Rows[i]["UnitPrice"] = unitPrice;
                    dt.Rows[i]["SubTotal"] = qty * unitPrice;
                }
            }
            ViewState[viewStateKey] = dt;
        }

        private void CalculateGrandTotal()
        {
            decimal total = 0;

            if (ViewState["LunchTable"] != null)
            {
                DataTable dtL = (DataTable)ViewState["LunchTable"];
                foreach (DataRow r in dtL.Rows)
                    total += r["SubTotal"] != DBNull.Value ? Convert.ToDecimal(r["SubTotal"]) : 0;
            }

            if (ViewState["DinnerTable"] != null)
            {
                DataTable dtD = (DataTable)ViewState["DinnerTable"];
                foreach (DataRow r in dtD.Rows)
                    total += r["SubTotal"] != DBNull.Value ? Convert.ToDecimal(r["SubTotal"]) : 0;
            }

            lblGrandTotal.Text = total.ToString("F2");
        }

        protected void btnAddLunchRow_Click(object sender, EventArgs e)
        {
            SyncGridToViewState(gvLunch, "LunchTable");
            DataTable dt = (DataTable)ViewState["LunchTable"];
            dt.Rows.Add(0, 1, 0, 0);
            ViewState["LunchTable"] = dt;
            BindGrid(gvLunch, dt);
        }

        protected void btnAddDinnerRow_Click(object sender, EventArgs e)
        {
            SyncGridToViewState(gvDinner, "DinnerTable");
            DataTable dt = (DataTable)ViewState["DinnerTable"];
            dt.Rows.Add(0, 1, 0, 0);
            ViewState["DinnerTable"] = dt;
            BindGrid(gvDinner, dt);
        }

        protected void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (ddlCustomer.SelectedValue == "0")
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Please select a customer!";
                return;
            }

            SyncGridToViewState(gvLunch, "LunchTable");
            SyncGridToViewState(gvDinner, "DinnerTable");

            int customerId = Convert.ToInt32(ddlCustomer.SelectedValue);
            DateTime date = Convert.ToDateTime(txtDate.Text);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlTransaction tx = con.BeginTransaction();

                try
                {
                    string orderQuery = @"
                        IF EXISTS (SELECT 1 FROM DailyOrder WHERE CustomerId = @CustomerId AND OrderDate = @OrderDate)
                            SELECT DailyOrderId FROM DailyOrder WHERE CustomerId = @CustomerId AND OrderDate = @OrderDate;
                        ELSE
                        BEGIN
                            INSERT INTO DailyOrder (CustomerId, OrderDate, GrandTotal, CreatedAt)
                            VALUES (@CustomerId, @OrderDate, 0, GETDATE());
                            SELECT SCOPE_IDENTITY();
                        END";

                    SqlCommand cmdOrder = new SqlCommand(orderQuery, con, tx);
                    cmdOrder.Parameters.AddWithValue("@CustomerId", customerId);
                    cmdOrder.Parameters.AddWithValue("@OrderDate", date);
                    int dailyOrderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    SqlCommand cmdDel = new SqlCommand("DELETE FROM DailyOrderDetail WHERE DailyOrderId = @DailyOrderId", con, tx);
                    cmdDel.Parameters.AddWithValue("@DailyOrderId", dailyOrderId);
                    cmdDel.ExecuteNonQuery();

                    decimal grandTotal = 0;
                    grandTotal += SaveGridItems(gvLunch, "Lunch", dailyOrderId, con, tx);
                    grandTotal += SaveGridItems(gvDinner, "Dinner", dailyOrderId, con, tx);

                    SqlCommand cmdUpdateTotal = new SqlCommand("UPDATE DailyOrder SET GrandTotal = @GrandTotal WHERE DailyOrderId = @DailyOrderId", con, tx);
                    cmdUpdateTotal.Parameters.AddWithValue("@GrandTotal", grandTotal);
                    cmdUpdateTotal.Parameters.AddWithValue("@DailyOrderId", dailyOrderId);
                    cmdUpdateTotal.ExecuteNonQuery();

                    tx.Commit();

                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    lblStatus.Text = "Order Saved Successfully! Total Bill: ₹" + grandTotal.ToString("F2");
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    lblStatus.Text = "Error: " + ex.Message;
                }
            }
        }

        private decimal SaveGridItems(GridView gv, string mealType, int dailyOrderId, SqlConnection con, SqlTransaction tx)
        {
            decimal sectionTotal = 0;

            foreach (GridViewRow row in gv.Rows)
            {
                DropDownList ddl = (DropDownList)row.FindControl("ddlTiffinType");
                TextBox txtQty = (TextBox)row.FindControl("txtQty");

                if (ddl != null && ddl.SelectedValue != "0")
                {
                    int tiffinId = Convert.ToInt32(ddl.SelectedValue);
                    int qty = Convert.ToInt32(string.IsNullOrEmpty(txtQty.Text) ? "1" : txtQty.Text);

                    SqlCommand cmdPrice = new SqlCommand("SELECT Price FROM TiffinType WHERE TiffinID = @TiffinID", con, tx);
                    cmdPrice.Parameters.AddWithValue("@TiffinID", tiffinId);
                    decimal unitPrice = Convert.ToDecimal(cmdPrice.ExecuteScalar());
                    decimal subTotal = qty * unitPrice;

                    SqlCommand cmdDetail = new SqlCommand(
                        @"INSERT INTO DailyOrderDetail (DailyOrderId, TiffinID, MealType, Quantity, UnitPrice) 
                          VALUES (@DailyOrderId, @TiffinID, @MealType, @Quantity, @UnitPrice)", con, tx);

                    cmdDetail.Parameters.AddWithValue("@DailyOrderId", dailyOrderId);
                    cmdDetail.Parameters.AddWithValue("@TiffinID", tiffinId);
                    cmdDetail.Parameters.AddWithValue("@MealType", mealType);
                    cmdDetail.Parameters.AddWithValue("@Quantity", qty);
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", unitPrice);
                    cmdDetail.ExecuteNonQuery();

                    sectionTotal += subTotal;
                }
            }

            return sectionTotal;
        }
    }
}