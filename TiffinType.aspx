<%@ Page Title="Tiffin Type" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="TiffinType.aspx.cs" Inherits="tiffinv2.TiffinType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-container {
            max-width: 800px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        .form-container h2, .list-container h3 {
            margin-bottom: 20px;
            color: #8b0000;
            text-align: center;
        }

        .form-group {
            margin-bottom: 15px;
        }

        .form-group label {
            display: block;
            font-weight: bold;
            margin-bottom: 5px;
            color: #333;
        }

        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
            font-size: 14px;
        }

        .form-control:focus {
            border-color: #8b0000;
            outline: none;
        }

        .btn-submit {
            width: 100%;
            background-color: #8b0000;
            color: white;
            padding: 12px;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: background-color 0.3s;
        }

        .btn-submit:hover {
            background-color: #ff9900;
            color: #000;
        }

        .error-message {
            color: #d9534f;
            font-size: 12px;
            margin-top: 3px;
            display: block;
        }

        .alert-lbl {
            display: block;
            margin-top: 15px;
            text-align: center;
            font-weight: bold;
        }

        .grid-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .grid-table th {
            background-color: #8b0000;
            color: white;
            padding: 10px;
            text-align: left;
        }

        .grid-table td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
        }

        .grid-table tr:nth-child(even) {
            background-color: #f9f9f9;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-container">
        <h2>Manage Tiffin Types</h2>

        <!-- Tiffin Name -->
        <div class="form-group">
            <asp:Label ID="lblName" runat="server" Text="Tiffin Name *"></asp:Label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Placeholder="e.g., Deluxe Veg Tiffin"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" 
                ErrorMessage="Tiffin name is required." CssClass="error-message" Display="Dynamic" />
        </div>

        <!-- Price -->
        <div class="form-group">
            <asp:Label ID="lblPrice" runat="server" Text="Price (₹) *"></asp:Label>
            <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" Placeholder="e.g., 120.00"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" 
                ErrorMessage="Price is required." CssClass="error-message" Display="Dynamic" />
            <asp:CompareValidator ID="cvPrice" runat="server" ControlToValidate="txtPrice" Operator="GreaterThan" ValueToCompare="0" Type="Double"
                ErrorMessage="Enter a valid positive price." CssClass="error-message" Display="Dynamic" />
        </div>

        <!-- Description -->
        <div class="form-group">
            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" Placeholder="e.g., 4 Roti, 2 Sabzi, Rice, Dal, Salad, Sweet"></asp:TextBox>
        </div>

        <!-- Save Button -->
        <div class="form-group">
            <asp:Button ID="btnSave" runat="server" Text="Save Tiffin Type" CssClass="btn-submit" OnClick="btnSave_Click" />
        </div>

        <!-- Status Message -->
        <asp:Label ID="lblStatus" runat="server" CssClass="alert-lbl"></asp:Label>

        <hr style="margin: 30px 0; border: 0; border-top: 1px solid #ccc;" />

        <!-- Existing Tiffin Types Table -->
        <h3>Existing Tiffin Plans</h3>
        <asp:GridView ID="gvTiffinTypes" runat="server" AutoGenerateColumns="False" CssClass="grid-table" EmptyDataText="No tiffin types added yet.">
            <Columns>
                <asp:BoundField DataField="TiffinID" HeaderText="ID" />
                <asp:BoundField DataField="Name" HeaderText="Tiffin Name" />
                <asp:BoundField DataField="Price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Created Date" DataFormatString="{0:dd-MMM-yyyy}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>