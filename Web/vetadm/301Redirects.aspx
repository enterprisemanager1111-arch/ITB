<%@ Page Language="C#" AutoEventWireup="true" Title="301 Redirect" Inherits="AspDotNetStorefrontAdmin.Redirect" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" CodeBehind="301Redirects.aspx.cs" %>


<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="bodyContentPlaceholder">

       <asp:Panel ID="pnlMain" runat="server">
        <div>
            Use this page to create URL redirects to maintain your SEO rankings during site transfers.
            <br />
            There is no limit to the number of pages you can redirect. If a page match is not found in the redirects you setup, default.aspx is invoked.
            <br />
            Works for all file types, including asp, php, jsp, html, htm and aspx (as 302).
            <br />
            If the page you are trying to redirect from already exists, this utility will not catch it as it's not a 404 error.
            <br /><br />
            <b>SETUP:</b>
            <br />
            1) Open up the web.config and find the CustomErrors section. Make sure you have the bolded section in your web.config below:
            <pre>
            &lt;customErrors mode="On">
                &lt;!-- This will redirect 404 error on PageNotFound.aspx ,this will work only for file-types that IIS passes to ASP.NET  -->
                <b>&lt;error statusCode="404" redirect="301Redirect.aspx" /></b>
            &lt;/customErrors></pre>
            2) Setup a 404 redirect in the IIS for your website to point to the /301Redirect.aspx page.
            <br />
            3) Setup your mappings below which will be used for the 301 redirect.
        </div>
        
        <h3> Add New Mappings </h3>
        Request URL:
        <asp:TextBox ID="txtRequestURL" runat="server"></asp:TextBox>
        &nbsp;&nbsp;&nbsp; Resolve to URL:
        <asp:TextBox ID="txtResolveURL" runat="server"></asp:TextBox>
        &nbsp;&nbsp;&nbsp;
        <asp:Button ID="btnAdd" runat="server" Text="Add Mapping" OnClick="btnAdd_Click" />
        <h3>
            Existing Mappings</h3>
        <div>
            <asp:GridView runat="server" ID="gvMain" AutoGenerateColumns="false" PageSize="999999"
                OnRowCommand="gvMain_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="ID" SortExpression="Iden">
                        <ItemTemplate>
                            <%# Eval("Iden") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="From" SortExpression="RequestedURL">
                        <ItemTemplate>
                            <%# Eval("RequestedURL") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="To" SortExpression="ResolvedURL">
                        <ItemTemplate>
                            <%# Eval("ResolvedURL") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnDelete" CommandName="DeleteItem" CommandArgument='<%# Eval("Iden") %>'
                                runat="Server" Text="Delete Mapping" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
