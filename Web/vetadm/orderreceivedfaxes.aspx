<%@ Page Title="" Language="C#" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" Theme="Admin_Default"
AutoEventWireup="true" CodeBehind="orderreceivedfaxes.aspx.cs" Inherits="AspDotNetStorefront.vetadm.orderreceivedfaxes" %>

<asp:Content ID="Content2" ContentPlaceHolderID="bodyContentPlaceholder" runat="server">
    <h1>
        <i class="fa fa-list"></i>
        <asp:Literal ID="litHeader" runat="server" Text="<%$Tokens:StringResource, admin.menu.Orders %>" />
        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.breadcrumbseparator %>" />
        <asp:Literal ID="Literal1" runat="server" Text="New Received Faxes" />
    </h1>
    <div class="row">
        <div class="col-lg-4">
            <div class="white-ui-box" style="min-height:500px">
<%--                <%--<div class="white-box-heading">
                    <asp:Label runat="server" Text="New Fax Received Orders" />
                </div>--%>
                <asp:GridView ID="grdOrdersReceivedUnopenedFaxes" AutoGenerateColumns="False" ShowFooter="True" runat="server" Width="50%" GridLines="None" CellPadding="0" CssClass="table table-detail">
                    <FooterStyle CssClass="gridFooter" />
                    <RowStyle CssClass="gridRow" />
                    <EditRowStyle CssClass="DataCellGridEdit" />
                    <PagerStyle CssClass="pagerGrid" />
                    <HeaderStyle CssClass="gridHeader" />
                    <AlternatingRowStyle CssClass="gridAlternatingRow" />
                    <Columns>
                        <asp:TemplateField HeaderText="<%$Tokens:StringResource, admin.default.LatestOrdersOrder %>">
                            <HeaderTemplate>
                                Order #
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%# string.Format("<a href=\"order.aspx?ordernumber={0}\">{1}</a>", Container.DataItem, Container.DataItem) %>
                            </ItemTemplate>
                            <ItemStyle CssClass="lighterData" Width="60px" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
