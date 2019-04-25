using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AspDotNetStorefront.Admin;
using AspDotNetStorefrontControls;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.vetadm
{
    public partial class prescription : AdminPageBase
    {
        private Func<string, string> getReturnUrl = orderNumber => $"Order.aspx?ordernumber={orderNumber}";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Page.Title = "View Prescription";
                HeaderText.Text = "Edit Prescription";

                var prescriptionId = Convert.ToInt32(Request.QueryString["id"]);
                var prescription = PrescriptionToFax.GetPrescriptionToFax(prescriptionId);

                hdnPrescriptionId.Value = prescription.Id.ToString();
                hdnOrderNumber.Value = prescription.OrderNumber;
                txtDateOfRequest.Text = prescription.OrderDate;
                txtVetName.Text = prescription.VeterinaryName;
                txtVetPhoneNumber.Text = prescription.VeterinaryPhone;
                txtVetFaxNumber.Text = prescription.VeterinaryFax;
                txtOwnerName.Text = prescription.CustomerName;
                txtOwnerAddress.Text = prescription.ShippingAddress;
                txtPetName.Text = prescription.PetName;
                txtPetSpecies.Text = prescription.PetSpecies;
                txtPetDateOfBirth.Text = prescription.PetDOB;
                txtPetWeight.Text = prescription.PetWeight;
                txtMedicationAndStrength.Text = prescription.Prescription;
                txtQuantityRequested.Text = prescription.PrescriptionQuantity;

                ReturnButton.NavigateUrl = getReturnUrl(hdnOrderNumber.Value);
            }
        }

        protected void btnSaveAndClose_OnClick(object sender, EventArgs e)
        {
            Save();
            Response.Redirect(getReturnUrl(hdnOrderNumber.Value));
        }

        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            Save();
        }

        private void Save()
        {
            PrescriptionToFax.Update(Convert.ToInt32(hdnPrescriptionId.Value), txtVetPhoneNumber.Text,
                 txtVetFaxNumber.Text, txtVetName.Text, txtOwnerName.Text, txtMedicationAndStrength.Text, txtQuantityRequested.Text,
                txtPetName.Text, txtPetSpecies.Text,txtOwnerAddress.Text, txtDateOfRequest.Text, txtPetDateOfBirth.Text, txtPetWeight.Text);

            AlertMessageDisplay.PushAlertMessage("Prescription Updated", AlertMessage.AlertType.Success);
        }

        protected void btnResetAutomaticFaxes_OnClick(object sender, EventArgs e)
        {
            PrescriptionToFax.ResetAutomaticFaxes(Convert.ToInt32(hdnPrescriptionId.Value));

            AlertMessageDisplay.PushAlertMessage("Prescription Faxes Restarted", AlertMessage.AlertType.Success);
        }
    }
}