<%@ Page Title="Customer Statement" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="CustomerStatement.aspx.cs" Inherits="tiffinv2.CustomerStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .filter-card {
            max-width: 850px;
            margin: 20px auto;
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        .form-row { display: flex; gap: 15px; margin-bottom: 15px; }
        .form-group { flex: 1; }
        .form-group label { font-weight: bold; display: block; margin-bottom: 5px; color: #333; }
        .form-control { width: 100%; padding: 8px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
        .btn-gen { background: #8b0000; color: #fff; padding: 10px 20px; border: none; border-radius: 4px; cursor: pointer; font-weight: bold; width: 100%; }

        /* Modern Statement Container */
        .statement-box {
            max-width: 850px;
            margin: 20px auto;
            padding: 30px;
            border: 1px solid #e0e0e0;
            border-radius: 8px;
            background: #ffffff;
            font-family: 'Segoe UI', Arial, sans-serif;
            color: #333;
        }
        .statement-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            border-bottom: 2px solid #8b0000;
            padding-bottom: 15px;
            margin-bottom: 20px;
        }
        .brand-title h2 { margin: 0; color: #8b0000; font-size: 24px; }
        .brand-title p { margin: 3px 0 0 0; color: #666; font-size: 13px; }

        /* Customer Meta Cards */
        .meta-grid {
            display: flex;
            justify-content: space-between;
            background: #f8f9fa;
            border-radius: 6px;
            padding: 15px;
            margin-bottom: 20px;
        }
        .meta-card h4 { margin: 0 0 5px 0; color: #8b0000; font-size: 14px; text-transform: uppercase; }
        .meta-card p { margin: 2px 0; font-size: 14px; }

        /* Modern Detailed Ledger Table */
        .ledger-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
            font-size: 14px;
        }
        .ledger-table th {
            background-color: #8b0000;
            color: #ffffff;
            text-align: left;
            padding: 10px;
            font-weight: 600;
        }
        .ledger-table td {
            padding: 10px;
            border-bottom: 1px solid #eeeeee;
        }
        .ledger-table tr:nth-child(even) { background-color: #fafafa; }
        
        .badge-lunch {
            background-color: #fff3cd;
            color: #856404;
            padding: 3px 8px;
            border-radius: 4px;
            font-weight: bold;
            font-size: 12px;
        }
        .badge-dinner {
            background-color: #d1ecf1;
            color: #0c5460;
            padding: 3px 8px;
            border-radius: 4px;
            font-weight: bold;
            font-size: 12px;
        }

        .statement-summary {
            margin-top: 25px;
            padding-top: 15px;
            border-top: 2px dashed #ccc;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .summary-total {
            text-align: right;
            font-size: 18px;
        }

        .btn-print {
            background: #28a745;
            color: white;
            border: none;
            padding: 10px 20px;
            font-size: 15px;
            border-radius: 4px;
            cursor: pointer;
            float: right;
            margin-bottom: 10px;
            font-weight: bold;
        }

        /* Strict Print Rules */
        @media print {
            header, footer, nav, .navbar, .header, .footer, #header, #footer, 
            .filter-card, .btn-print, .no-print {
                display: none !important;
            }
            body, html { background: #fff !important; margin: 0 !important; padding: 0 !important; }
            .statement-box { border: none !important; box-shadow: none !important; width: 100% !important; margin: 0 !important; padding: 0 !important; }
            .ledger-table th {
                background-color: #8b0000 !important;
                color: #ffffff !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }
            .badge-lunch, .badge-dinner {
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }
        }
    </style>

    <script type="text/javascript">
        function printStatement() {
            window.print();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Filter Section (Hidden during print) -->
    <div class="filter-card no-print">
        <h3 style="color: #8b0000; margin-top: 0;">Customer Daily Activity Statement</h3>
        <div class="form-row">
            <div class="form-group">
                <label>Select Customer *</label>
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
        <asp:Button ID="btnGenerate" runat="server" Text="View Statement" CssClass="btn-gen" OnClick="btnGenerate_Click" />
        <asp:Label ID="lblStatus" runat="server" ForeColor="Red" style="display:block; margin-top:10px;"></asp:Label>
    </div>

    <!-- Printable Statement View -->
    <asp:Panel ID="pnlStatement" runat="server" Visible="false">
        <div style="max-width:850px; margin:0 auto;" class="no-print">
            <button type="button" class="btn-print" onclick="printStatement()">📄 Print / Save as PDF</button>
        </div>

        <div class="statement-box">
            <!-- Statement Header -->
            <div class="statement-header">
                <div class="brand-title">
                    <h2>Shuddh Desi Khana</h2>
                    <p>Daily Meal Delivery & Consumption Log</p>
                </div>
                <div style="text-align: right;">
                    <h3 style="margin:0; color:#333;">DAILY ORDER LOG</h3>
                    <p style="margin:3px 0 0 0; font-size:12px; color:#666;">Generated on: <asp:Label ID="lblGenDate" runat="server"></asp:Label></p>
                </div>
            </div>

            <!-- Customer Meta Info -->
            <div class="meta-grid">
                <div class="meta-card">
                    <h4>Customer Details</h4>
                    <p><strong>Name:</strong> <asp:Label ID="lblCustName" runat="server"></asp:Label></p>
                    <p><strong>Phone:</strong> <asp:Label ID="lblCustPhone" runat="server"></asp:Label></p>
                    <p><strong>Address:</strong> <asp:Label ID="lblCustAddress" runat="server"></asp:Label></p>
                </div>
                <div class="meta-card" style="text-align: right;">
                    <h4>Statement Period</h4>
                    <p><strong>From:</strong> <asp:Label ID="lblFromDate" runat="server"></asp:Label></p>
                    <p><strong>To:</strong> <asp:Label ID="lblToDate" runat="server"></asp:Label></p>
                </div>
            </div>

            <!-- Itemized Daily Breakdown -->
            <asp:GridView ID="gvDailyDetails" runat="server" AutoGenerateColumns="False" CssClass="ledger-table" GridLines="None" EmptyDataText="No tiffin records found for the selected period.">
    <Columns>
        <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy (ddd)}" ItemStyle-Width="160px" />
        
        <asp:TemplateField HeaderText="Meal" ItemStyle-Width="90px">
            <ItemTemplate>
                <span class='<%# Eval("MealType").ToString() == "Lunch" ? "badge-lunch" : "badge-dinner" %>'>
                    <%# Eval("MealType") %>
                </span>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="ItemName" HeaderText="Tiffin / Item Delivered" />
        <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px" />
        <asp:BoundField DataField="UnitPrice" HeaderText="Rate (₹)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="90px" />
        <asp:BoundField DataField="LineTotal" HeaderText="Total (₹)" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" />
    </Columns>
</asp:GridView>

            <!-- Statement Summary -->
            <div class="statement-summary">
                <div>
                    <p style="margin:0; font-size:12px; color:#666;">If you have any questions regarding this log, please contact us within 3 days.</p>
                </div>
                <div class="summary-total">
                    <strong>Total Meals Delivered: </strong><asp:Label ID="lblTotalMeals" runat="server" Text="0"></asp:Label><br />
                    <span style="color:#8b0000; font-size:20px;"><strong>Total Amount: ₹ <asp:Label ID="lblGrandTotal" runat="server" Text="0.00"></asp:Label></strong></span>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>