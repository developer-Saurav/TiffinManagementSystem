<%@ Page Title="Record Payment" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="Payments.aspx.cs" Inherits="tiffinv2.Payments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .container-box {
            max-width: 900px;
            margin: 20px auto;
            background: #ffffff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        .form-header {
            color: #8b0000;
            text-align: center;
            margin-bottom: 20px;
        }
        .form-row {
            display: flex;
            gap: 15px;
            margin-bottom: 15px;
        }
        .form-group {
            flex: 1;
        }
        .form-group label {
            display: block;
            font-weight: bold;
            margin-bottom: 5px;
            color: #333;
        }
        .form-control {
            width: 100%;
            padding: 9px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
        }
        .btn-submit {
            width: 100%;
            background-color: #28a745;
            color: white;
            padding: 12px;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
        }
        .btn-submit:hover {
            background-color: #218838;
        }
        .summary-card {
            background: #f8f9fa;
            border-left: 5px solid #8b0000;
            padding: 15px;
            margin-bottom: 20px;
            border-radius: 4px;
        }
        .grid-section {
            margin-top: 30px;
        }
        .grid-section h3 {
            color: #8b0000;
            border-bottom: 2px solid #8b0000;
            padding-bottom: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-box">
        <h2 class="form-header">Customer Payment Entry</h2>

        <!-- Customer & Payment Date Selection -->
        <div class="form-row">
            <div class="form-group">
                <label>Select Customer *</label>
                <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Payment Date *</label>
                <asp:TextBox ID="txtPaymentDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <!-- Customer Summary Card -->
        <asp:Panel ID="pnlSummary" runat="server" CssClass="summary-card" Visible="false">
            <div style="display:flex; justify-content:space-between; align-items:center;">
                <div>
                    <strong>Total Billed:</strong> ₹ <asp:Label ID="lblTotalBilled" runat="server" Text="0.00"></asp:Label> | 
                    <strong>Total Paid:</strong> ₹ <asp:Label ID="lblTotalPaid" runat="server" Text="0.00"></asp:Label>
                </div>
                <div style="font-size:18px;">
                    <strong>Pending Due: <span style="color:#dc3545;">₹ <asp:Label ID="lblPendingBalance" runat="server" Text="0.00"></asp:Label></span></strong>
                </div>
            </div>
        </asp:Panel>

        <!-- Payment Input Fields -->
        <div class="form-row">
            <div class="form-group">
                <label>Amount Received (₹) *</label>
                <asp:TextBox ID="txtAmount" runat="server" TextMode="Number" step="0.01" CssClass="form-control" placeholder="e.g. 1500"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Payment Mode *</label>
                <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="form-control">
                    <asp:ListItem Value="Online/UPI">Online / UPI (GPay, PhonePe, Paytm)</asp:ListItem>
                    <asp:ListItem Value="Cash">Cash</asp:ListItem>
                    <asp:ListItem Value="Bank Transfer">Bank Transfer (NEFT/IMPS)</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-row">
            <div class="form-group">
                <label>Transaction / Ref No. (Optional)</label>
                <asp:TextBox ID="txtTransactionNo" runat="server" CssClass="form-control" placeholder="UPI Ref / Cheque No / Bank Ref"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Notes / Remarks (Optional)</label>
                <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" placeholder="e.g. Advance payment for July"></asp:TextBox>
            </div>
        </div>

        <asp:Button ID="btnSavePayment" runat="server" Text="Record Payment" CssClass="btn-submit" OnClick="btnSavePayment_Click" />
        <asp:Label ID="lblStatus" runat="server" style="display:block; text-align:center; margin-top:10px; font-weight:bold;"></asp:Label>

        <!-- Payment History Grid -->
        <div class="grid-section">
            <h3>Recent Payment History</h3>
            <asp:GridView ID="gvPaymentHistory" runat="server" AutoGenerateColumns="False" Width="100%" CellPadding="8" ForeColor="#333333" GridLines="None" CssClass="table" EmptyDataText="No payments recorded for this customer yet.">
                <AlternatingRowStyle BackColor="#F7F7F7" />
                <Columns>
                    <asp:BoundField DataField="PaymentDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="AmountPaid" HeaderText="Amount (₹)" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="PaymentMode" HeaderText="Payment Mode" />
                    <asp:BoundField DataField="TransactionNo" HeaderText="Ref / Transaction No" NullDisplayText="-" />
                    <asp:BoundField DataField="Notes" HeaderText="Notes" NullDisplayText="-" />
                </Columns>
                <HeaderStyle BackColor="#8B0000" Font-Bold="True" ForeColor="White" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>