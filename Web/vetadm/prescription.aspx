<%@ Page Title="" Language="C#" MasterPageFile="~/App_Templates/Admin_Default/AdminMaster.master" AutoEventWireup="true" CodeBehind="prescription.aspx.cs" Inherits="AspDotNetStorefront.vetadm.prescription" %>

<asp:Content ID="Content2" ContentPlaceHolderID="bodyContentPlaceholder" runat="server">
    <h1>
        <i class="fa fa-fax"></i>
        <asp:Literal runat="server" ID="HeaderText" />
    </h1>
    <aspdnsf:AlertMessage runat="server" ID="AlertMessageDisplay" />
    <asp:Panel ID="pnlPrescriptionEdit" runat="server" DefaultButton="btnSave">
        <div class="item-action-bar">
            
            <asp:Button runat="server"
                        ID="btnSave"
                        OnClick="btnSave_OnClick"
                        CssClass="btn btn-primary"
                        Text="Save" />
            
            <asp:Button runat="server"
                        ID="btnResetAutomaticFaxes"
                        OnClick="btnResetAutomaticFaxes_OnClick"
                        CssClass="btn btn-primary"
                        Text="Restart Automated Faxes" />
            <asp:HyperLink runat="server"
                ID="ReturnButton"
                CssClass="btn btn-default"
                Text="Close" />

          <%--  <asp:Button runat="server"
                ID="btnSaveAndClose"
                OnClick="btnSaveAndClose_OnClick"
                CssClass="btn btn-default"
                Text="Save and Close" />--%>

          
        </div>
        <asp:Panel runat="server" CssClass="white-ui-box">
            <asp:HiddenField runat="server" id="hdnPrescriptionId"/>
            <asp:HiddenField runat="server" id="hdnOrderNumber"/>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Date of Request" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtDateOfRequest" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Vet Name" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtVetName" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Vet Phone Number" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtVetPhoneNumber" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Vet Fax Number" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtVetFaxNumber" runat="server" MaxLength="255" />
                </div>
            </div>

            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Owner Name" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtOwnerName" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Owner Address" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtOwnerAddress" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Pet Name" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtPetName" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Pet Species" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtPetSpecies" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Pet Date of Birth" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtPetDateOfBirth" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Pet Weight" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtPetWeight" runat="server" MaxLength="255" />
                </div>
            </div>
            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Medication & Strength" />
                </div>
                <div class="col-sm-4">
                    <asp:TextBox CssClass="form-control" ID="txtMedicationAndStrength" runat="server" MaxLength="255" />
                </div>
            </div>

            <div class="row form-group">
                <div class="col-sm-2">
                    <asp:Literal runat="server" Text="Quantity Requested" />
                </div>
                <div class="col-sm-3">
                    <asp:TextBox CssClass="form-control" ID="txtQuantityRequested" runat="server" MaxLength="255" />
                </div>
            </div>
        </asp:Panel>
    </asp:Panel>
</asp:Content>
