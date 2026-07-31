<%@ Page Title="Customer Info" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="CustomerInfo.aspx.cs" Inherits="tiffinv2.CustomerInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-container {
            max-width: 600px;
            margin: 30px auto;
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        .form-container h2 {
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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-container">
        <h2>Customer Registration</h2>

        <!-- Customer Name -->
        <div class="form-group">
            <asp:Label ID="lblName" runat="server" Text="Full Name *"></asp:Label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Placeholder="Enter full name"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" 
                ErrorMessage="Name is required." CssClass="error-message" Display="Dynamic" />
        </div>

        <!-- Phone Number -->
        <div class="form-group">
            <asp:Label ID="lblPhone" runat="server" Text="Phone Number *"></asp:Label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" Placeholder="Enter phone number"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone" 
                ErrorMessage="Phone number is required." CssClass="error-message" Display="Dynamic" />
        </div>

        <!-- Address -->
        <div class="form-group">
            <asp:Label ID="lblAddress" runat="server" Text="Delivery Address *"></asp:Label>
            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" Placeholder="Enter delivery address"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress" 
                ErrorMessage="Address is required." CssClass="error-message" Display="Dynamic" />
        </div>

        <!-- Reference Customer Dropdown -->
        <div class="form-group">
            <asp:Label ID="lblReference" runat="server" Text="Referred By (Optional)"></asp:Label>
            <asp:DropDownList ID="ddlReferenceCustomer" runat="server" CssClass="form-control">
            </asp:DropDownList>
        </div>

        <!-- Submit Button -->
        <div class="form-group">
            <asp:Button ID="btnSave" runat="server" Text="Save Customer" CssClass="btn-submit" OnClick="btnSave_Click" />
        </div>

        <!-- Status Message -->
        <asp:Label ID="lblStatus" runat="server" CssClass="alert-lbl"></asp:Label>
    </div>
</asp:Content>