<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Interval.aspx.cs" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" Inherits="AspDotNetStorefront.vetadm.Interval" %>

<asp:Content runat="server" ContentPlaceHolderID="bodyContentPlaceholder">
	<aspdnsf:ReturnUrlTracker runat="server" ID="ReturnUrlTracker" DefaultReturnUrl="producttypes.aspx" />
	<div class="admin-module">
	<aspdnsf:AlertMessage ID="ctlAlertMessage" runat="server" />
		<h1>
			<i class="fa fa-archive"></i>
			<asp:Literal ID="litHeader" runat="server" />
		</h1>	
		<div class="item-action-bar">
			<asp:HyperLink runat="server" ID="btnCloseTop" CssClass="btn btn-default" NavigateUrl="<%# ReturnUrlTracker.GetHyperlinkReturnUrl() %>" Text="<%$Tokens:StringResource, admin.common.close %>" />
			<asp:Button ID="btnSaveAndCloseTop" runat="server" CssClass="btn btn-default" OnClick="btnSaveAndClose_Click" ValidationGroup="gAdd" Text="<%$Tokens:StringResource, admin.common.SaveAndClose %>" />
			<asp:Button ID="btnSubmitTop" runat="server" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="gAdd" Text="<%$Tokens:StringResource, admin.common.Save %>" />
		</div>

		<div class="admin-row">
			<div id="divEditState" class="white-ui-box">
				<div class="row">
					<div class="col-md-4">
						<div class="form-inline">
							<asp:Label AssociatedControlID="litIntervalId" for="litIntervalId" runat="server" Text="<%$Tokens:StringResource, admin.common.ID %>" />:
							<asp:Literal ID="litIntervalId" runat="server" />
						</div>
						<div class="form-group">
							<span class="text-danger">*</span><asp:Label AssociatedControlID="txtIntervalName" for="txtIntervalName" runat="server" Text="Interval Name" />:
							<asp:TextBox ID="txtIntervalName" CssClass="form-control" runat="server" />
							<asp:RequiredFieldValidator ErrorMessage="Fill in Name!" CssClass="text-danger" ControlToValidate="txtIntervalName" ID="RequiredFieldValidator9" ValidationGroup="gAdd" SetFocusOnError="true" runat="server"></asp:RequiredFieldValidator>
						</div>
                        <div class="form-group">
							<span class="text-danger">*</span><asp:Label AssociatedControlID="txtDays" for="txtDays" runat="server" Text="Interval Days" />:
							<asp:TextBox ID="txtDays" CssClass="form-control" runat="server" />
							<asp:RequiredFieldValidator ErrorMessage="Fill in Days!" CssClass="text-danger" ControlToValidate="txtDays" ID="RequiredFieldValidator1" ValidationGroup="gAdd" SetFocusOnError="true" runat="server"></asp:RequiredFieldValidator>
						</div>
						<div class="form-group">
							<span class="text-danger">*</span><asp:Label AssociatedControlID="txtDisplayOrder" for="txtDisplayOrder" runat="server" Text="<%$Tokens:StringResource, admin.Common.DisplayOrder %>" />
							<asp:TextBox ID="txtDisplayOrder" CssClass="form-control" runat="server" />
							<asp:RequiredFieldValidator ErrorMessage="Fill in Display Order!" CssClass="text-danger" ControlToValidate="txtDisplayOrder" ID="RequiredFieldValidator2" ValidationGroup="gAdd" SetFocusOnError="true" runat="server"></asp:RequiredFieldValidator>
						</div>
					</div>
				</div>
			</div>

			<div class="item-action-bar">
				<asp:HyperLink runat="server" ID="btnClose" CssClass="btn btn-default" NavigateUrl="<%# ReturnUrlTracker.GetHyperlinkReturnUrl() %>" Text="<%$Tokens:StringResource, admin.common.close %>" />
				<asp:Button ID="btnSaveAndClose" runat="server" CssClass="btn btn-default" OnClick="btnSaveAndClose_Click" ValidationGroup="gAdd" Text="<%$Tokens:StringResource, admin.common.SaveAndClose %>" />
				<asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="gAdd" Text="<%$Tokens:StringResource, admin.common.Save %>" />
			</div>
		</div>
	</div>
</asp:Content>