<%@ Page Language="C#" Inherits="AspDotNetStorefrontAdmin.importOTC" MaintainScrollPositionOnPostback="true" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" Codebehind="importOTC.aspx.cs" %>

<asp:Content runat="server" ContentPlaceHolderID="bodyContentPlaceholder">
	<h1>
		<i class="fa fa-tag"></i>
		Import Vets for Zip Code Lookup
	</h1>
	<aspdnsf:AlertMessage runat="server" ID="AlertMessage" />
	
	<asp:Panel runat="server" DefaultButton="btnUpload">
		<div class="white-ui-box">
			<div id="divMain" runat="server">
				<div class="form-group">
					<span><asp:Literal runat="server" Text="<%$Tokens:StringResource, admin.importProductPricing.FileToImport %>" />:</span>
					<asp:FileUpload CssClass="fileUpload" ID="fuFile" runat="server" />
				</div>
			</div>
		</div>
		<div class="item-action-bar">
			<asp:Button ID="btnUpload" runat="server" Text="Import Vets" OnClick="btnUpload_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnAll" runat="server" OnClick="btnAll_Click" Text="All OTC" CssClass="btn btn-primary" />
		</div>
	</asp:Panel>

</asp:Content>
