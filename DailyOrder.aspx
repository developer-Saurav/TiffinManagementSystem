<%@ Page Title="Daily Order" Language="C#" MasterPageFile="~/headerfooter.Master" AutoEventWireup="true" CodeBehind="DailyOrder.aspx.cs" Inherits="tiffinv2.DailyOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-container { max-width: 850px; margin: 20px auto; background: #fff; padding: 25px; border-radius: 8px; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }
        .meal-box { background: #fdf6f0; border: 1px solid #f0d5c0; padding: 15px; border-radius: 6px; margin-bottom: 20px; }
        .meal-title { color: #8b0000; font-size: 18px; font-weight: bold; margin-bottom: 10px; }
        .item-row { display: flex; gap: 10px; margin-bottom: 8px; align-items: center; }
        .item-row select, .item-row input { padding: 8px; border: 1px solid #ccc; border-radius: 4px; }
        .btn-add { background: #28a745; color: white; border: none; padding: 6px 12px; border-radius: 4px; cursor: pointer; }
        .btn-remove { background: #dc3545; color: white; border: none; padding: 6px 10px; border-radius: 4px; cursor: pointer; }
        .total-banner { background: #333; color: #fff; font-size: 20px; text-align: right; padding: 15px; border-radius: 6px; }
        .btn-save { width: 100%; background: #8b0000; color: white; padding: 12px; border: none; border-radius: 4px; font-weight: bold; font-size: 16px; margin-top: 15px; cursor: pointer; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-container">
        <h2 style="color: #8b0000; text-align: center;">Daily Multi-Item Order Entry</h2>

        <!-- Customer & Date Selection -->
        <div style="display:flex; gap:15px; margin-bottom:20px;">
            <div style="flex:1;">
                <label><b>Select Customer:</b></label>
                <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control" style="width:100%; padding:8px;"></asp:DropDownList>
            </div>
            <div style="flex:1;">
                <label><b>Order Date:</b></label>
                <asp:TextBox ID="txtDate" runat="server" TextMode="Date" style="width:100%; padding:8px;"></asp:TextBox>
            </div>
        </div>

        <!-- LUNCH SECTION (Grid View with Dynamic Rows) -->
        <div class="meal-box">
            <div class="meal-title">Lunch Items</div>
            <asp:GridView ID="gvLunch" runat="server" AutoGenerateColumns="False" OnRowDeleting="gvLunch_RowDeleting" Width="100%" GridLines="None">
                <Columns>
                    <asp:TemplateField HeaderText="Item Type">
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlTiffinType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlLunchItem_Changed" style="width:90%; padding:6px;"></asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Quantity">
                        <ItemTemplate>
                            <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Quantity") %>' TextMode="Number" AutoPostBack="true" OnTextChanged="RecalculateTotals" style="width:70px; padding:6px;"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Unit Price (₹)">
                        <ItemTemplate>
                            <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("UnitPrice", "{0:F2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SubTotal (₹)">
                        <ItemTemplate>
                            <asp:Label ID="lblSubTotal" runat="server" Text='<%# Eval("SubTotal", "{0:F2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowDeleteButton="True" DeleteText="✖ Remove" />
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="btnAddLunchRow" runat="server" Text="+ Add Lunch Item" CssClass="btn-add" OnClick="btnAddLunchRow_Click" />
        </div>

        <!-- DINNER SECTION (Grid View with Dynamic Rows) -->
        <div class="meal-box">
            <div class="meal-title">Dinner Items</div>
            <asp:GridView ID="gvDinner" runat="server" AutoGenerateColumns="False" OnRowDeleting="gvDinner_RowDeleting" Width="100%" GridLines="None">
                <Columns>
                    <asp:TemplateField HeaderText="Item Type">
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlTiffinType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDinnerItem_Changed" style="width:90%; padding:6px;"></asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Quantity">
                        <ItemTemplate>
                            <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Quantity") %>' TextMode="Number" AutoPostBack="true" OnTextChanged="RecalculateTotals" style="width:70px; padding:6px;"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Unit Price (₹)">
                        <ItemTemplate>
                            <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("UnitPrice", "{0:F2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SubTotal (₹)">
                        <ItemTemplate>
                            <asp:Label ID="lblSubTotal" runat="server" Text='<%# Eval("SubTotal", "{0:F2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowDeleteButton="True" DeleteText="✖ Remove" />
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="btnAddDinnerRow" runat="server" Text="+ Add Dinner Item" CssClass="btn-add" OnClick="btnAddDinnerRow_Click" />
        </div>

        <!-- GRAND TOTAL DISPLAY -->
        <div class="total-banner">
            Grand Total: ₹ <asp:Label ID="lblGrandTotal" runat="server" Text="0.00"></asp:Label>
        </div>

        <!-- SAVE BUTTON -->
        <asp:Button ID="btnSaveOrder" runat="server" Text="Save Complete Order" CssClass="btn-save" OnClick="btnSaveOrder_Click" />
        <asp:Label ID="lblStatus" runat="server" style="display:block; text-align:center; margin-top:10px; font-weight:bold;"></asp:Label>
    </div>
</asp:Content>