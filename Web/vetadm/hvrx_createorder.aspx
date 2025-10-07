<%@ Page Language="C#" AutoEventWireup="true" Inherits="AspDotNetStorefrontAdmin.Hvrx_CreateOrder" MaintainScrollPositionOnPostback="true" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" Codebehind="hvrx_createorder.aspx.cs" %>

<%@ Import Namespace="AspDotNetStorefrontCore" %>



<asp:Content ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">
		var impersonateConfirmPrompt = "<asp:Literal runat="server" Text="<%$Tokens:EscapedStringResource, admin.createorder.confirm, javascript %>" />";
	</script>
</asp:Content>

<asp:Content ContentPlaceHolderID="bodyContentPlaceholder" runat="Server">

	<h1>
		<i class="fa fa-users"></i>
		<asp:Literal runat="server" Text="<%$ Tokens:StringResource, admin.title.createorder %>" />
	</h1>

	<aspdnsf:ReturnUrlTracker runat="server" ID="ReturnUrlTracker" DefaultReturnUrl="Customers.aspx" Blacklist="customeraddress.aspx" />
	<aspdnsf:AlertMessage runat="server" ID="AlertMessageDisplay" />

	<div class="white-ui-box">
		<div class="row form-group">
			<div class="col-sm-3">
				<asp:Literal runat="server" Text="<%$ Tokens:StringResource, admin.hvrx_createorder.label.referral %>" />
			</div>
			<div class="col-sm-3">
				<asp:DropDownList runat="server" ID="ddlReferral" CssClass="form-control" />
				<asp:RequiredFieldValidator
					runat="server"
					ControlToValidate="ddlReferral"
					InitialValue=""
					ErrorMessage="Please select a referral."
					CssClass="text-danger">
				</asp:RequiredFieldValidator>
			</div>
		</div>

		<div class="row form-group">
			<div class="col-sm-3">
				<asp:Literal runat="server" Text="<%$ Tokens:StringResource, admin.hvrx_createorder.label.referral %>" />
			</div>
			<div class="col-sm-3">
				<asp:DropDownList runat="server" ID="ddlMedium" CssClass="form-control">
					<asp:ListItem Text="Select Medium" Value="" />
					<asp:ListItem Text="Chat" Value="Chat" />
					<asp:ListItem Text="Phone" Value="Phone" />
					<asp:ListItem Text="Email" Value="Email" />
				</asp:DropDownList>
				<asp:RequiredFieldValidator
					runat="server"
					ControlToValidate="ddlMedium"
					InitialValue=""
					ErrorMessage="Please select a medium."
					CssClass="text-danger">
				</asp:RequiredFieldValidator>
			</div>
		</div>

		<div>
			<asp:HyperLink runat="server"
				CssClass="btn btn-default"
				NavigateUrl="<%# ReturnUrlTracker.GetHyperlinkReturnUrl() %>"
				Text="Cancel" />

			<asp:Button runat="server"
				CssClass="btn btn-primary"
				OnClientClick="return confirm(impersonateConfirmPrompt);"
				OnClick="btnStartImpersonation_Click"
				CausesValidation="true"
				Text="Start Impersonation" />
		</div>
	</div>

</asp:Content>
