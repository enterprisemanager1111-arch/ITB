<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Compunix_ExistingRedirects.aspx.cs"
    Inherits="AspDotNetStorefrontAdmin.Compunix_ExistingRedirects" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceholder" runat="server">
    <div style="padding: 10px;">
        <div style="border: solid 1px #c2c2c2; background-color: #f9f9f9; padding: 10px;">
            <table border="0" cellpadding="0" cellspacing="0" class="">
                <tr>
                    <td class="titleTable">
                        Now In : &nbsp;
                    </td>
                    <td class="">
                        <big>Redirects for AspDotNetStorefront by <a href="http://www.compunix.us" target="_blank">
                            Compunix, LLC</a></big>
                    </td>
                </tr>
            </table>
        </div>
        <div style="margin-bottom: 5px; margin-top: 5px; color: red; font-size: 120%;">
            <asp:Literal ID="ltError" runat="server"></asp:Literal>
        </div>
        <div style="border: solid 1px #c2c2c2; background-color: #f9f9f9; padding: 10px;">
            <fieldset style="padding: 0 5px; background-color: #f2f2f2;">
                <legend>Add Redirect</legend>
                <div style="padding: 5px;"><b>FROM page:</b>
                    <asp:TextBox runat="server" ID="txtFromPage" Width="450" MaxLength="450" style="margin: 0 0 0 19px;" />
                    <br />
                    <b>TO page:</b>
                    <asp:TextBox runat="server" ID="txtToPage" Width="450" MaxLength="500" style="margin: 0 0 0 37px;" />
                    <br />
                    <b>Redirect Type:</b>
                    <asp:DropDownList ID="ddRedirectType" runat="server">
                        <asp:ListItem Value="300 Multiple Choices" Text="300 multiple choices (e.g. offer different languages)" />
                        <asp:ListItem Value="301 Moved Permanently" Text="301 moved permanently" Selected="True" />
                        <asp:ListItem Value="302 Found" Text="302 found (originally temporary redirect, but now commonly used to specify redirection for unspecified reason)" />
                        <asp:ListItem Value="303 See Other" Text="303 see other (e.g. for results of cgi-scripts)" />
                        <asp:ListItem Value="307 Temporary Redirect" Text="307 temporary redirect" />
                    </asp:DropDownList>
                    <br />
                    <br />
                    <asp:Button ID="btnInsert" runat="server" Text="Add Redirect" OnClick="btnInsert_Click" />
                </div>
            </fieldset>
            <div>&nbsp;</div>
            <asp:GridView Width="100%" ID="gMain" runat="server" PageSize="99999" HorizontalAlign="Left"
                OnRowCommand="gMain_RowCommand" OnRowDataBound="gMain_RowDataBound" GridLines="None" AutoGenerateColumns="false"
                CellPadding="0">
                <Columns>
                    <asp:BoundField HeaderText="FROM" DataField="FromPage" />
                    <asp:BoundField HeaderText="REDIRECT" DataField="RedirectType" />
                    <asp:BoundField HeaderText="TO" DataField="ToPage" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="imgDelete" CommandName="DeleteItem" CommandArgument='<%# Eval("FromPage") %>'
                                runat="Server" Text="Delete" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle CssClass="gridRowPlain" />
                <HeaderStyle CssClass="gridHeader" />
                <AlternatingRowStyle CssClass="gridAlternatingRowPlain" />
            </asp:GridView>
            <div style="clear: both;" />
        </div>
    </div>
</asp:Content>
