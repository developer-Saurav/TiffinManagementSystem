<%@ Page Title="Generate Invoice" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="tiffinv2.Invoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    .filter-card {
        max-width: 800px;
        margin: 20px auto;
        background: #fff;
        padding: 20px;
        border-radius: 8px;
        box-shadow: 0 4px 10px rgba(0,0,0,0.1);
    }
    .form-row { display: flex; gap: 15px; margin-bottom: 15px; }
    .form-group { flex: 1; }
    .form-group label { font-weight: bold; display: block; margin-bottom: 5px; }
    .form-control { width: 100%; padding: 8px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
    .btn-gen { background: #8b0000; color: #fff; padding: 10px 20px; border: none; border-radius: 4px; cursor: pointer; font-weight: bold; width: 100%; }

    /* Printable Invoice Base Styling */
    .invoice-box {
        max-width: 800px;
        margin: 20px auto;
        padding: 30px;
        border: 1px solid #eee;
        box-shadow: 0 0 10px rgba(0, 0, 0, 0.15);
        background: #fff;
        font-family: Arial, sans-serif;
        color: #333;
    }
    .invoice-header { display: flex; justify-content: space-between; border-bottom: 2px solid #8b0000; padding-bottom: 15px; }
    .company-details h2 { margin: 0; color: #8b0000; }
    .invoice-title { text-align: right; }
    .invoice-title h1 { margin: 0; color: #333; font-size: 28px; }
    
    .bill-details { display: flex; justify-content: space-between; margin: 20px 0; }
    .table-invoice { width: 100%; border-collapse: collapse; margin-top: 15px; }
    .table-invoice th { background: #8b0000; color: white; padding: 10px; text-align: left; }
    .table-invoice td { padding: 10px; border-bottom: 1px solid #ddd; }

    .invoice-summary { text-align: right; margin-top: 20px; font-size: 16px; }
    .btn-print { background: #28a745; color: white; border: none; padding: 10px 20px; font-size: 16px; border-radius: 4px; cursor: pointer; float: right; margin-bottom: 10px; }

    /* =================================================== */
    /* STRICT PRINT MEDIA RULES (Hides Master Header/Footer)*/
    /* =================================================== */
    @media print {
        /* Hide common master page header, footer, navigation bar, and non-printable controls */
        header, footer, nav, .navbar, .header, .footer, #header, #footer, .sidebar, 
        .filter-card, .btn-print, .no-print {
            display: none !important;
            visibility: hidden !important;
            height: 0 !important;
            margin: 0 !important;
            padding: 0 !important;
        }

        /* Reset body and page settings for a clean paper printout */
        body, html, form {
            background: #ffffff !important;
            margin: 0 !important;
            padding: 0 !important;
            width: 100% !important;
        }

        /* Standardize Invoice Box to fill full printable sheet */
        .invoice-box {
            border: none !important;
            box-shadow: none !important;
            width: 100% !important;
            max-width: 100% !important;
            margin: 0 !important;
            padding: 0 !important;
        }

        /* Ensure header background and table colors print properly */
        .table-invoice th {
            background-color: #8b0000 !important;
            color: #ffffff !important;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }
    }
</style>

    <script type="text/javascript">
        function printInvoice() {
            window.print();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Invoice Generation Filter Box -->
    <div class="filter-card no-print">
        <h3 style="color: #8b0000; margin-top: 0;">Generate Corporate Bill / Invoice</h3>
        <div class="form-row">
            <div class="form-group">
                <label>Select Corporate Customer *</label>
                <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>From Date *</label>
                <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>To Date *</label>
                <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>
        </div>
        <asp:Button ID="btnGenerate" runat="server" Text="Generate Bill" CssClass="btn-gen" OnClick="btnGenerate_Click" />
        <asp:Label ID="lblStatus" runat="server" ForeColor="Red" style="display:block; margin-top:10px;"></asp:Label>
    </div>

    <!-- Printable Invoice Template -->
    <asp:Panel ID="pnlInvoice" runat="server" Visible="false">
        <div style="max-width:800px; margin:0 auto;" class="no-print">
            <button type="button" class="btn-print" onclick="printInvoice()">🖨️ Print / Download PDF</button>
        </div>
        
        <div class="invoice-box">
            <!-- Header -->
            <div class="invoice-header">
                <div class="company-details">
                    <h2>Tasty Tiffin Services</h2>
                    <p style="margin: 3px 0;">123 Food Street, Corporate Hub, City</p>
                    <p style="margin: 3px 0;">Phone: +91 98765 43210 | Email: billing@tiffin.com</p>
                    <p style="margin: 3px 0;"><strong>FSSAI / GST No:</strong> 24AAAAA0000A1Z5</p>
                </div>
                <div class="invoice-title">
                    <h1>INVOICE</h1>
                    <p><strong>Invoice No:</strong> <asp:Label ID="lblInvoiceNo" runat="server"></asp:Label></p>
                    <p><strong>Date:</strong> <asp:Label ID="lblInvoiceDate" runat="server"></asp:Label></p>
                </div>
            </div>

            <!-- Customer & Period Info -->
            <div class="bill-details">
                <div>
                    <strong>Billed To:</strong><br />
                    <asp:Label ID="lblCustName" runat="server" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="lblCustPhone" runat="server"></asp:Label><br />
                    <asp:Label ID="lblCustAddress" runat="server"></asp:Label>
                </div>
                <div style="text-align: right;">
                    <strong>Billing Period:</strong><br />
                    <asp:Label ID="lblBillingPeriod" runat="server"></asp:Label><br />
                    <strong>Status:</strong> <span style="color:green; font-weight:bold;">Verified Service Log</span>
                </div>
            </div>

            <!-- Itemized Table -->
            <asp:GridView ID="gvInvoiceItems" runat="server" AutoGenerateColumns="False" CssClass="table-invoice" GridLines="None" EmptyDataText="No meals recorded in this date range.">
                <Columns>
                    <asp:BoundField DataField="MealType" HeaderText="Meal Type" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Description" />
                    <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price (₹)" DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField DataField="LineTotal" HeaderText="Total (₹)" DataFormatString="{0:F2}" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>

            <!-- Summary Totals -->
<div class="invoice-summary">
    <p>Total Order Amount: <strong>₹ <asp:Label ID="lblSubTotal" runat="server" Text="0.00"></asp:Label></strong></p>
    <p style="color: green;">Less: Total Paid / Received: <strong>(-) ₹ <asp:Label ID="lblTotalPaid" runat="server" Text="0.00"></asp:Label></strong></p>
    <hr />
    <h3 style="color:#8b0000; margin:5px 0;">
        Balance Amount Payable: ₹ <asp:Label ID="lblGrandTotal" runat="server" Text="0.00"></asp:Label>
    </h3>
</div>

            <!-- Footer / Sign Off -->
            <div style="margin-top: 50px; display: flex; justify-content: space-between; align-items: flex-end;">
                <div>
                    <p style="font-size: 12px; color: #666; margin: 0;">This is a computer-generated invoice for HR reimbursement.</p>
                    <p style="font-size: 12px; color: #666; margin: 0;">Thank you for your business!</p>
                </div>
                <div style="text-align: center;">
                    <p style="margin-bottom: 40px;">_______________________</p>
                    <p style="margin: 0;"><strong>Authorized Signatory</strong></p>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>