<%@ Page Language="c#" Inherits="AspDotNetStorefrontAdmin.recurringorder" MaintainScrollPositionOnPostback="true" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" CodeBehind="recurringorder.aspx.cs" %>

<%@ Register TagPrefix="telerik" Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" %>

<asp:Content runat="server" ContentPlaceHolderID="bodyContentPlaceholder">
    <aspdnsf:ReturnUrlTracker runat="server" ID="ReturnUrlTracker" DefaultReturnUrl="recurringorders.aspx" />
    <aspdnsf:AlertMessage ID="AlertMessage" runat="server" />
    <h1><i class="fa fa-list"></i>
        <asp:Literal ID="litHeader" Text="<%$Tokens:StringResource, admin.title.recurringorder %>" runat="server" /></h1>

    <div runat="server" id="divContent">
        <div class="list-action-bar">
            <asp:HyperLink runat="server" ID="btnCloseTop" CssClass="btn btn-default" NavigateUrl="<%# ReturnUrlTracker.GetHyperlinkReturnUrl() %>" Text="<%$Tokens:StringResource, admin.common.close %>" />
            <asp:LinkButton runat="server" ID="lnkRetry" CssClass="btn btn-default" Visible="false" Text="Retry Payment"
                OnClientClick="return confirm('Are you sure you want to retry the payment on this Recurring AutoBill order?');" />
            <asp:LinkButton runat="server" ID="lnkRestart" CssClass="btn btn-default" Visible="false" Text="Restart Payment"
                OnClientClick="return confirm('Are you sure you want to restart the payment on this Recurring AutoBill order?');" />
            <asp:Button runat="server" ID="btnStopBilling" CssClass="btn btn-default" Text="Stop Future Billing" OnClick="btnStopBilling_Click"
                OnClientClick="return confirm('Are you sure you want to stop future billing & shipment for this order?');" />
            <asp:Button runat="server" ID="btnProcess" CssClass="btn btn-primary" Text="Process Order" OnClick="btnProcess_Click" />
        </div>

        <div class="admin-row">
            <div id="divOrderInfo" class="white-ui-box">
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group form-inline">
                            <asp:Label runat="server" Text="Original Recurring Order Number:" />
                            <asp:Literal runat="server" ID="litOrderNumber" />
                        </div>
                        <div class="form-group form-inline">
                            <asp:Label runat="server" Text="Recurring Index:" />
                            <asp:Literal runat="server" ID="litRecurringIndex" />
                        </div>
                        <div class="form-group form-inline">
                            <asp:Label runat="server" Text="Original Order Date:" />
                            <asp:Literal runat="server" ID="litOriginalDate" />
                        </div>
                        <div class="form-group form-inline">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" Text="Next Ship Date:" /></div>
                                <div class="col-sm-6">
                                    <telerik:RadDatePicker Width="100%" InputMode="DatePicker" ID="dpNextShipDate" runat="server" MaxDate="9999-12-31" MinDate="0001-01-01">
                                        <Calendar runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x" />
                                    </telerik:RadDatePicker>
                                </div>
                            </div>


                        </div>
                        <%--<div class="form-group form-inline">
							<asp:Label runat="server" Text="Recurring Interval:" />
							<asp:TextBox runat="server" ID="txtInterval" /><br />
							<asp:CompareValidator Operator="DataTypeCheck" Type="Integer" ErrorMessage="Please enter an integer value!" ControlToValidate="txtInterval" runat="server" Display="Dynamic" ValidationGroup="Main" />
						</div>--%>
                        <div class="form-group form-inline">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" Text="Interval Type:" /></div>
                                <div class="col-sm-6">
                                    <asp:DropDownList runat="server" ID="ddIntervalType" AutoPostBack="false" /></div>
                            </div>


                        </div>
                        <div class="form-group form-inline">
                            <asp:Button runat="server" ID="btnUpdate" ValidationGroup="Main" CssClass="btn btn-primary" Text="<%$Tokens:StringResource, admin.common.Update %>" OnClick="btnUpdate_Click" />
                        </div>
                        <asp:Panel runat="server" ID="pnlDateEditNotice" Visible="false" CssClass="form-group form-inline">
                            <asp:Label runat="server" ID="lblNoDateEditingExplanation" Text="" />
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <div class="admin-row">
            <div runat="server" id="divAddressInfo" class="white-ui-box">
                <div class="row">
                    <div class="col-md-12">
                        <iframe id="addressFrame" frameborder="0" runat="server" scrolling="no" seamless="seamless" width="1000" height="1200"></iframe>
                    </div>
                </div>
            </div>
        </div>

        <div class="admin-row">
            <div runat="server" id="divItemsInfo" class="white-ui-box">
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="grdProducts" CssClass="table table-detail" ShowHeader="true" runat="server" GridLines="None" CellSpacing="-1" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.ID %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# Eval("ProductID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.SKU %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# Eval("SKU") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.ProductName %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# Eval("ProductName") + " - " + Eval("VariantName") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.Size %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# AspDotNetStorefrontCore.AppLogic.CleanSizeColorOption(Eval("ChosenSize").ToString()) %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.common.Color %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# AspDotNetStorefrontCore.AppLogic.CleanSizeColorOption(Eval("ChosenColor").ToString()) %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.orderdetails.Qty %>" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# Eval("Quantity") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div id="divFaxInfo" class="white-ui-box" runat="server">
                <div class="white-box-heading">
                    <asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.orderdetails.FaxInfo %>" />
                </div>
                <div id="div1" runat="server">
                    <div class="row">
                        <div class="col-md-12">
                            <asp:GridView ID="faxesGrid" runat="server" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:BoundField ItemStyle-Width="200" HeaderText="Fax Number" DataField="FaxNumber" />
                                    <asp:BoundField ItemStyle-Width="200" HeaderText="Sent Date" DataField="SentDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False" />
                                    <asp:BoundField ItemStyle-Width="200" HeaderText="Result" DataField="Note" />
                                    <asp:BoundField ItemStyle-Width="200" HeaderText="Prescription" DataField="Prescription" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="divPrescriptionsToFax" class="white-ui-box" runat="server">
                <div class="white-box-heading">
                    <asp:Literal runat="server" Text="Prescriptions To Fax" />
                </div>
                <div id="div3" runat="server">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="row">
                                <div class="col-md-5">
                                    Prescription Name
                                </div>
                                <div class="col-md-2">
                                    Pet Name
                                </div>
                                <div class="col-md-1">
                                    Sent Count
                                </div>
                                <div class="col-md-2">
                                    Last Date Sent
                                </div>
                                <div class="col-md-2">
                                </div>
                            </div>
                            <asp:ListView runat="server" ID="lstPrescriptions">
                                <ItemTemplate>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <a href='<%# "prescription.aspx?id=" + DataBinder.Eval(Container.DataItem, "Id") %>'>
                                                <%# DataBinder.Eval(Container.DataItem, "Prescription").ToString().Length > 40 ? 
                                                       DataBinder.Eval(Container.DataItem, "Prescription").ToString().Substring(0, 39) + "..." : 
                                                       DataBinder.Eval(Container.DataItem, "Prescription") %>
                                            </a>
                                        </div>
                                        <div class="col-md-2">
                                            <%# DataBinder.Eval(Container.DataItem, "PetName") %>
                                        </div>
                                        <div class="col-md-1">
                                            <%# DataBinder.Eval(Container.DataItem, "CountFaxesSent") %>
                                        </div>
                                        <div class="col-md-2">
                                            <%# DataBinder.Eval(Container.DataItem, "LastDateFaxSent") %>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:Button ID="btnViewFax" CssClass="btn btn-primary" Visible='<%# !Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "StopFaxes")) %>'
                                                Text='Stop Fax' CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Id") %>' OnClick="btnStopFax_OnClick"
                                                runat="server" />
                                            <asp:Literal runat="server" ID="lblFaxesStopped" Text="Fax Stopped" Visible='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "StopFaxes")) %>' />
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>


