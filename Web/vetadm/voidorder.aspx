<%@ Page Language="c#" Inherits="AspDotNetStorefrontAdmin.voidorder" MasterPageFile="~/App_Templates/Admin_Default/Popup.master" Theme="Admin_Default" Title="Void Order" Codebehind="voidorder.aspx.cs" %>

<asp:Content runat="server" ContentPlaceHolderID="head">
	<script type="text/javascript" src="scripts/formValidate.js"></script>
	<!-- Google Tag Manager -->
	<asp:Literal runat="server" Text="<%$Tokens:Topic, Script.Google.TagManager %>" />
	<!-- End Google Tag Manager -->
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="bodyContentPlaceholder">
	<asp:Literal ID="ltContent" runat="server" />
</asp:Content>
