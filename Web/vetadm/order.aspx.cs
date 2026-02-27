// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT.
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using AspDotNetStorefront.Admin;
using AspDotNetStorefrontControls;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontCore.Klaviyo;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontGateways;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using Compunix.Integrations;

namespace AspDotNetStorefrontAdmin
{
    public enum OrderCancelActions
    {
        None,
        Adhoc,
        Refund,
        Void,
        ForceRefund,
        ForceVoid,
        MarkAsFraud,
        ClearFraud,
        CancelRecurring,
        AdjustTotal
    }

    public partial class orderdetail : AspDotNetStorefront.Admin.AdminPageBase
    {
        private int OrderNumber { get; set; }
        private int StoreId { get; set; }
        private Customer OrderCustomer { get; set; }
        private Order CurrentOrder { get; set; }
        private List<PrescriptionToFax> FaxedPrescriptions { get; set; }
        private List<PrescriptionToFaxHistory> PrescriptionFaxes { get; set; }
        private bool HasDownloadItemsDelayed { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            OrderNumber = CommonLogic.QueryStringNativeInt("ordernumber");
            CurrentOrder = new Order(OrderNumber);
            OrderCustomer = new Customer(CurrentOrder.CustomerID);
            StoreId = Order.GetOrderStoreID(OrderNumber);
            ShoppingCart cart = new ShoppingCart(OrderCustomer.SkinID, OrderCustomer, CartTypeEnum.RecurringCart, OrderNumber, true, 0);

            //var orderOptions = FilterSelectedOrderOptions(LoadAllOrderOptions());

            

            //Decimal CartTotal = Prices.Total(true, CurrentOrder.CartItems, ThisCustomer, orderOptions, true, true);
            //Decimal dShippingTotal = Prices.ShippingTotal(true, true, CurrentOrder.CartItems, ThisCustomer, orderOptions);
            //Decimal dSubTotal = Prices.SubTotal(true, false, true, true, true, false, 0, false, CurrentOrder.CartItems, ThisCustomer, orderOptions, OrderNumber, false, true);
            //Decimal RecurringDiscount = Prices.RecurringDiscount(CurrentOrder.CartItems);
            //Decimal dTaxTotal = Prices.TaxTotal(ThisCustomer, CurrentOrder.CartItems, Prices.ShippingTotal(true, false, CurrentOrder.CartItems, ThisCustomer, orderOptions), orderOptions);
            //Decimal NetTotal = CartTotal - CommonLogic.IIF(cart.Coupon.CouponType == CouponTypeEnum.GiftCard, CommonLogic.IIF(CartTotal < cart.Coupon.DiscountAmount, CartTotal, cart.Coupon.DiscountAmount), 0);

            //PromotionManager.FinalizePromotionsOnOrderComplete(cart, OrderNumber);

            if (!IsPostBack)
            {
                if (CurrentOrder.IsEmpty)
                {
                    ShowMessage(AppLogic.GetString("admin.orderframe.OrderNotFoundOrOrderHasBeenDeleted", ThisCustomer.LocaleSetting), true);
                    pnlOrderDetails.Visible = false;
                    return;
                }

                ShippingManagerUpdate();
                SetupPromotionDisplay();
                SetupLineItemDisplay();
                BindDownloadsGrid();
                SetupOrderDisplay();

                dpShippedOn.Culture = Thread.CurrentThread.CurrentUICulture;

                var faxesForOrder = PrescriptionToFax.FaxFileNamesForOrder(OrderNumber.ToString());
                divFaxes.Visible = faxesForOrder.Any();
                lstFaxes.DataSource = faxesForOrder;
                lstFaxes.DataBind();
            }

            SetupFaxDisplay();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            btnClose.DataBind();
            btnCloseTop.DataBind();
        }

        IEnumerable<AspDotNetStorefrontCore.OrderOption> LoadAllOrderOptions()
        {
            var orderOptions = new List<AspDotNetStorefrontCore.OrderOption>();

            using (var connection = new SqlConnection(DB.GetDBConn()))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
					select distinct
						OrderOption.*
					from
						OrderOption with(nolock)
						left join OrderOptionStore with (nolock) on OrderOption.OrderOptionID = OrderOptionStore.OrderOptionID
					where
						@allowOrderOptionFiltering = 0
						or OrderOptionStore.StoreID = @storeId
					order by 
						OrderOption.DisplayOrder";
                command.Parameters.AddWithValue("allowOrderOptionFiltering", AppLogic.GlobalConfigBool("AllowOrderOptionFiltering"));
                command.Parameters.AddWithValue("storeId", AppLogic.StoreID());

                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        var imgUrl = AppLogic.LookupImage(
                            "OrderOption",
                            reader.FieldInt("OrderOptionID"),
                            "icon",
                            ThisCustomer.SkinID,
                            ThisCustomer.LocaleSetting);

                        if (imgUrl.StartsWith("../"))
                            imgUrl = imgUrl.Replace("../", string.Empty);

                        var option = new AspDotNetStorefrontCore.OrderOption(
                            id: reader.FieldInt("OrderOptionID"),
                            name: reader.FieldByLocale("Name", ThisCustomer.LocaleSetting),
                            description: reader.FieldByLocale("Description", ThisCustomer.LocaleSetting),
                            displayOrder: reader.FieldInt("DisplayOrder"),
                            uniqueId: reader.FieldGuid("OrderOptionGuid"),
                            taxClassId: reader.FieldInt("TaxClassID"),
                            cost: reader.FieldDecimal("Cost"),
                            taxRate: Prices.OrderOptionVAT(ThisCustomer, reader.FieldDecimal("Cost"), DB.RSFieldInt(reader, "TaxClassID")),
                            imageUrl: imgUrl);

                        orderOptions.Add(option);
                    }
            }

            return orderOptions;
        }

        IEnumerable<AspDotNetStorefrontCore.OrderOption> FilterSelectedOrderOptions(IEnumerable<AspDotNetStorefrontCore.OrderOption> allOptions)
        {
            return allOptions
                .Join(
                    (CurrentOrder.OrderOptions ?? string.Empty).ParseAsDelimitedList<Guid>(),
                    orderOption => orderOption.UniqueID,
                    orderOptionGuid => orderOptionGuid,
                    (orderOption, orderOptionGuid) => orderOption)
                .Distinct();
        }

        #region Page Setup
        void SetupOrderDisplay()
        {
            //Renew the order object here, as it may have changed after a postback and we need to update fields.
            CurrentOrder = new Order(OrderNumber);

            //Simple display stuff
            lblOrderNumber.Text = FormatStringForDisplay(OrderNumber.ToString());
            litOrderDate.Text = FormatStringForDisplay(FormatDateTime(CurrentOrder.OrderDate));
            litCustomerID.Text = FormatStringForDisplay(OrderCustomer.CustomerID.ToString());
            lnkOrderHistory.Text = FormatStringForDisplay(String.Format(AppLogic.GetString("admin.orderdetails.PreviousOrders", ThisCustomer.LocaleSetting), GetOrderCount(OrderCustomer.CustomerID).ToString()));
            lnkOrderHistory.NavigateUrl = "customer_history.aspx?customerid=" + OrderCustomer.CustomerID.ToString();
            litAffiliateID.Text = FormatStringForDisplay(CurrentOrder.AffiliateID.ToString());
            litReferrer.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "Referrer"));

			var dobDate = Hvrx.AppCode.HvrxCustomerHelper.GetCustomerDateOfBirth(OrderCustomer.CustomerID);
			litDateOfBirth.Text = (dobDate.HasValue && dobDate.Value != DateTime.MinValue) ? dobDate.Value.ToShortDateString() : string.Empty;

			litCustomerRegisterDate.Text = FormatDateTime(GetCustomerRegisterDate(OrderCustomer.CustomerID));
            lnkCustomerName.Text = FormatStringForDisplay(String.Format("{0} {1}", GetOrderStringField(OrderNumber, "FirstName"), GetOrderStringField(OrderNumber, "LastName")));
            lnkCustomerName.NavigateUrl = String.Format("customer.aspx?customerid={0}", OrderCustomer.CustomerID);
            litCustomerPhone.Text = FormatStringForDisplay(OrderCustomer.Phone);
            txtCustomerEmail.Text = FormatStringForDisplay(CurrentOrder.EMail);
            litBillingAddress.Text = FormatAddress(CurrentOrder.BillingAddress);
            litShippingAddress.Text = CurrentOrder.HasMultipleShippingAddresses()
                ? AppLogic.GetString("checkoutreview.aspx.25", ThisCustomer.LocaleSetting)
                : FormatAddress(CurrentOrder.ShippingAddress);
            litPaymentGateway.Text = FormatStringForDisplay(CurrentOrder.PaymentGateway);
            litPaymentMethod.Text = FormatStringForDisplay(CurrentOrder.PaymentMethod);
            litTransactionState.Text = FormatStringForDisplay(CurrentOrder.TransactionState);
            litAVSResult.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "AVSResult"));
            litOrderTotal.Text = GetOrderBooleanField(OrderNumber, "QuoteCheckout") ? AppLogic.GetString("admin.orderframe.RequestForQuote", LocaleSetting) : ThisCustomer.CurrencyString(CurrentOrder.Total());
            txtOrderWeight.Text = Localization.CurrencyStringForGatewayWithoutExchangeRate(CurrentOrder.OrderWeight);
            litAuthorizedOn.Text = FormatDateTime(CurrentOrder.AuthorizedOn);
            litCapturedOn.Text = FormatDateTime(CurrentOrder.CapturedOn);
            litRefundedOn.Text = FormatDateTime(CurrentOrder.RefundedOn);
            litVoidedOn.Text = FormatDateTime(CurrentOrder.VoidedOn);
            litFraudedOn.Text = FormatDateTime(CurrentOrder.FraudedOn);
            litReceiptSentOn.Text = FormatDateTime(CurrentOrder.ReceiptEMailSentOn);
            lblRecurringOrder.Text = IsRecurring(OrderNumber);
			if(CurrentOrder.PaymentGateway == Gateway.ro_GWACCEPTJS
				&& CurrentOrder.PaymentMethod == AppLogic.ro_PMECheck)
				ctrlAlertMessage.PushAlertMessage(AppLogic.GetString("admin.orderdetails.echeck.payment.status.warning"), AlertMessage.AlertType.Warning);
            //Localization
            if (AppLogic.NumLocaleSettingsInstalled() > 1)
            {
                litCustomerLocale.Text = FormatStringForDisplay(CurrentOrder.LocaleSetting);

                divLocale.Visible = true;
            }

            //MultiStore
            if (Store.StoreCount > 1)
            {
                litStoreId.Text = FormatStringForDisplay(StoreId.ToString());
                litStoreName.Text = FormatStringForDisplay(Store.GetStoreName(StoreId));

                divStore.Visible = true;
            }

            //Maxmind
            if (AppLogic.AppConfigBool("MaxMind.Enabled"))
            {
                litMaxMindScore.Text = FormatStringForDisplay(CurrentOrder.MaxMindFraudScore.ToString());
                lnkMaxMindDetails.NavigateUrl = AppLogic.AppConfig("MaxMind.ExplanationLink");

                divMaxMind.Visible = true;
            }
            else
            {
                lnkMaxMindDetails.Visible = false;
            }

            //Parent Order
            if (CurrentOrder.ParentOrderNumber > 0)
            {
                divParentOrder.Visible = true;
                lnkParentOrder.NavigateUrl = String.Format("order.aspx?ordernumber={0}", CurrentOrder.ParentOrderNumber);
                lnkParentOrder.Text = CurrentOrder.ParentOrderNumber.ToString();
            }

            //Related Order
            if (CurrentOrder.RelatedOrderNumber > 0)
            {
                divRelatedOrder.Visible = true;
                lnkRelatedOrder.NavigateUrl = String.Format("order.aspx?ordernumber={0}", CurrentOrder.RelatedOrderNumber);
                lnkRelatedOrder.Text = CurrentOrder.RelatedOrderNumber.ToString();
            }

            //Child Orders
            if (!String.IsNullOrEmpty(CurrentOrder.ChildOrderNumbers))
            {
                List<Order> childOrders = new List<Order>();
                foreach (string child in CurrentOrder.ChildOrderNumbers.Split(','))
                {
                    Order childOrder = new Order(int.Parse(child));
                    childOrders.Add(childOrder);
                }

                rptChildOrders.DataSource = childOrders;
                rptChildOrders.DataBind();

                divChildOrders.Visible = true;
            }

            //Payment Info
            string paymentMethod = CurrentOrder.PaymentMethod;
            string paymentGateway = CurrentOrder.PaymentGateway;
            bool isPayPal = (paymentMethod == AppLogic.ro_PMPayPalExpress || paymentGateway == Gateway.ro_GWPAYPALPRO);

            if (paymentMethod == AppLogic.ro_PMCreditCard)
            {	
				string ccType = GetOrderStringField(OrderNumber, "CardType");

				litCCType.Text = FormatStringForDisplay(ccType);
				litCCNumber.Text = FormatCardNumberForDisplay(ccType);
				litCCLastFour.Text = FormatStringForDisplay(CurrentOrder.Last4);
				litCCExpirationDate.Text = (litCCNumber.Text == AppLogic.ro_CCNotStoredString) ?
					AppLogic.ro_CCNotStoredString :
					CurrentOrder.CardExpirationMonth + "/" + CurrentOrder.CardExpirationYear;

				//show the card info that was saved on the order for the payment profile				
				if(CurrentOrder.CreatedWithProfileId > 0 || CurrentOrder.AuthorizeNetProfileId > 0)
				{
					long useProfileId = CurrentOrder.CreatedWithProfileId;
					if(useProfileId <= 0)
					{
						useProfileId = CurrentOrder.AuthorizeNetProfileId;
					}
					var paymentProfile = GatewayAuthorizeNet.DataUtility.GetPaymentProfile(CurrentOrder.CustomerID, useProfileId);
					if(null != paymentProfile)
					{
						litCCNumber.Text = $"Payment Profile: {paymentProfile.AuthorizeNetProfileId}";
						litCCLastFour.Text = $"****{paymentProfile.Last4}";
						litCCExpirationDate.Text = $"{paymentProfile.ExpirationMonth.PadLeft(2, '0')}/{paymentProfile.ExpirationYear}";
						litCCType.Text = paymentProfile.CardType;
					}
				}

				divCCInfo.Visible = true;

                if (AppLogic.AppConfigBool("ShowCardStartDateFields"))
                {
                    litCCStartDate.Text = Localization.ParseLocaleDateTime(GetOrderStringField(OrderNumber, "CardStartDate"), ThisCustomer.LocaleSetting).ToString();
                    litCCIssueNumber.Text = GetOrderMungedStringField(OrderNumber, "CardIssueNumber");

                    divCCIssueInfo.Visible = true;
                }
            }
            else if (isPayPal)
            {
                divPayPalInfo.Visible = true;
            }

            //Delivery
            bool hasShippableComponents = AppLogic.OrderHasShippableComponents(OrderNumber);
            bool hasDownloadComponents = CurrentOrder.HasDownloadComponents(false);

            if (hasShippableComponents)
            {
                dpShippedOn.SelectedDate = CurrentOrder.ShippedOn > System.DateTime.MinValue ? CurrentOrder.ShippedOn : System.DateTime.Now;
                dpShippedOn.Enabled = CurrentOrder.ShippedOn == System.DateTime.MinValue && hasShippableComponents;
                txtShippedVia.Text = GetOrderStringField(OrderNumber, "ShippedVIA");
                txtShippedVia.Enabled = txtShippedVia.Text.Length < 1 && hasShippableComponents;
                txtTrackingNumber.Text = GetOrderStringField(OrderNumber, "ShippingTrackingNumber");
                txtTrackingNumber.Enabled = txtTrackingNumber.Text.Length < 1 && hasShippableComponents;
                litShippingMethod.Text = CurrentOrder.ShippingMethod.Contains("|") ? CurrentOrder.ShippingMethod.Substring(0, CurrentOrder.ShippingMethod.IndexOf("|")) : CurrentOrder.ShippingMethod;
                litShippingPricePaid.Text = ThisCustomer.CurrencyString(CurrentOrder.ShippingTotal());

                //Multiship
                if (CurrentOrder.HasMultipleShippingAddresses())
                {
                    divMultiShip.Visible = true;
                }
                litMultipleShippingAddresses.Text = AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting);

                divShippingDeliveryInfo.Visible = true;
            }

            if (hasDownloadComponents)
            {
                litHasDownloadItems.Text = CurrentOrder.HasDownloadComponents(false) ? AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting)
                    : AppLogic.GetString("admin.common.no", ThisCustomer.LocaleSetting);
                litAllDownloaditems.Text = CurrentOrder.IsAllDownloadComponents() ? AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting)
                    : AppLogic.GetString("admin.common.no", ThisCustomer.LocaleSetting);

                divDelayedDownloadWarning.Visible = litDelayedDownloadWarning.Visible = HasDownloadItemsDelayed;

                divDownloadDeliveryInfo.Visible = true;
            }

            if (hasShippableComponents && CurrentOrder.HasDistributorComponents())
            {
                litHasDistributorItems.Text = FormatStringForDisplay(AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting));
                litDistributorEmailSentOn.Text = FormatDateTime(CurrentOrder.DistributorEMailSentOn);
                litDistributorNotifications.Text = FormatStringForDisplay(AppLogic.GetAllDistributorNotifications(CurrentOrder));

                divDistributorDeliveryInfo.Visible = true;
            }

            //Notes
            txtFinalizationData.Text = CurrentOrder.FinalizationData;
            txtOrderNotes.Text = CurrentOrder.OrderNotes;
            txtAdminNotes.Text = GetOrderStringField(OrderNumber, "Notes");
            txtCustomerServiceNotes.Text = CurrentOrder.CustomerServiceNotes;
            litCustomerServiceVisible.Text = String.Format("{0} {1} {2})",
                AppLogic.AppConfigBool("ShowCustomerServiceNotesInReceipts") ? AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting) : AppLogic.GetString("admin.common.no", ThisCustomer.LocaleSetting),
                AppLogic.GetString("admin.orderframe.EditableHere", ThisCustomer.LocaleSetting),
                AppLogic.GetString("admin.common.yes", ThisCustomer.LocaleSetting)
                    );

            //Debug info
            if (ThisCustomer.AdminCanViewCC)
            {
                divTransactionInfoWrap.Visible = true;
                txtTransactionCommand.Text = GetOrderStringField(OrderNumber, "TransactionCommand");
                divTransactionCommand.Visible = txtTransactionCommand.Text.Length > 0;
                txtAuthorizationResult.Text = GetOrderStringField(OrderNumber, "AuthorizationResult");
                divAuthorizationResult.Visible = txtAuthorizationResult.Text.Length > 0;
                txtAuthorizationCode.Text = CurrentOrder.AuthorizationCode;
                divAuthorizationCode.Visible = txtAuthorizationCode.Text.Length > 0;
                txtCaptureCommand.Text = CurrentOrder.CaptureTXCommand;
                divCaptureCommand.Visible = txtCaptureCommand.Text.Length > 0;
                txtCaptureResult.Text = CurrentOrder.CaptureTXResult;
                divCaptureResult.Visible = txtCaptureResult.Text.Length > 0;
                txtVoidCommand.Text = GetOrderStringField(OrderNumber, "VoidTXCommand");
                divVoidCommand.Visible = txtVoidCommand.Text.Length > 0;
                txtVoidResult.Text = GetOrderStringField(OrderNumber, "VoidTXResult");
                divVoidResult.Visible = txtVoidResult.Text.Length > 0;
                txtRefundCommand.Text = CurrentOrder.RefundTXCommand;
                divRefundCommand.Visible = txtRefundCommand.Text.Length > 0;
                txtRefundResult.Text = CurrentOrder.RefundTXResult;
                divRefundResult.Visible = txtRefundResult.Text.Length > 0;

                if (AppLogic.AppConfigBool("CardinalCommerce.Centinel.Enabled"))
                {
                    txtCardinalLookup.Text = GetOrderStringField(OrderNumber, "CardinalLookupResult");
                    divCardinalLookup.Visible = txtCardinalLookup.Text.Length > 0;
                    txtCardinalAuthenticate.Text = GetOrderStringField(OrderNumber, "CardinalAuthenticateResult");
                    divCardinalAuthenticate.Visible = txtCardinalAuthenticate.Text.Length > 0;
                }
                else if (GetOrderStringField(OrderNumber, "CardinalLookupResult").Length > 0)
                {
                    txtThreedSecure.Text = GetOrderStringField(OrderNumber, "CardinalLookupResult");
                    div3dSecure.Visible = true;
                }
            }

            if (ThisCustomer.IsAdminSuperUser)
            {
                divXmlInfoWrap.Visible = true;
                litOrderXml.Text = XmlCommon.PrettyPrintXml(AppLogic.RunXmlPackage("DumpOrder", null, ThisCustomer, SkinID, "", "OrderNumber=" + OrderNumber.ToString(), false, true));
            }

            if (ThisCustomer.AdminCanViewCC && (CurrentOrder.RecurringSubscriptionID.Length > 0 || CurrentOrder.TransactionType == AppLogic.TransactionTypeEnum.RECURRING_AUTO))
            {
                divRecurringInfoWrap.Visible = true;

                txtRecurringCommand.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "RecurringSubscriptionCommand"));
                txtRecurringResult.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "RecurringSubscriptionResult"));

                if (CurrentOrder.PaymentGateway == AspDotNetStorefrontGateways.Gateway.ro_GWPAYFLOWPRO)
                {
                    lnkRecurringStatus.NavigateUrl = String.Format("recurringgatewaydetails.aspx?RecurringSubscriptionID={0}", CurrentOrder.RecurringSubscriptionID);
                    lnkRecurringStatus.Text = FormatStringForDisplay(CurrentOrder.RecurringSubscriptionID);
                    lnkRecurringStatus.Visible = true;
                }
                else
                {
                    litRecurringSubscriptionId.Text = FormatStringForDisplay(CurrentOrder.RecurringSubscriptionID);
                    litRecurringSubscriptionId.Visible = true;
                }

            }

            txtRTShippingRequest.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "RTShipRequest"));
            txtRTShippingResponse.Text = FormatStringForDisplay(GetOrderStringField(OrderNumber, "RTShipResponse"));

            //More complicated features
            SetButtonState();
            SetupCancelActions();
        }

        void SetupFaxDisplay()
        {
            divFaxInfo.Visible = false;
            divPrescriptionsToFax.Visible = false;
            if (OrderNumber > 0)
            {
                FaxedPrescriptions = PrescriptionToFax.GetPrescriptionsToFax(OrderNumber.ToString());
                PrescriptionFaxes = PrescriptionToFaxHistory.GetPrescriptionToFaxHistory(OrderNumber.ToString());
                if (FaxedPrescriptions != null && FaxedPrescriptions.Any())
                {
                    divFaxInfo.Visible = true;
                    divPrescriptionsToFax.Visible = true;
                    //lblCountFaxesSent.Text = FaxedPrescriptions.CountFaxesSent.ToString();
                    //lblLastDateFaxSent.Text = FaxedPrescriptions.LastDateFaxSent.ToString("MM/dd/yyyy");
                    //btnStopFaxes.Visible = !FaxedPrescriptions.StopFaxes;
                    //lblFaxesStopped.Visible = FaxedPrescriptions.StopFaxes;
                    lstPrescriptions.DataSource = FaxedPrescriptions;
                    lstPrescriptions.DataBind();

                    var faxedRecordsAvailable = PrescriptionFaxes != null && PrescriptionFaxes.Any();
                    faxesGrid.Visible = faxedRecordsAvailable;
                    if (faxedRecordsAvailable)
                    {
                        faxesGrid.DataSource = PrescriptionFaxes;
                        faxesGrid.DataBind();
                    }
                }
                #region Code Commented For #1506
                //else if (CurrentOrder.ParentOrderNumber > 0)
                //{
                //    FaxedPrescriptions = PrescriptionToFax.GetPrescriptionsToFax(CurrentOrder.ParentOrderNumber.ToString());
                //    PrescriptionFaxes = PrescriptionToFaxHistory.GetPrescriptionToFaxHistory(CurrentOrder.ParentOrderNumber.ToString());
                //    if (FaxedPrescriptions != null && FaxedPrescriptions.Any())
                //    {
                //        divFaxInfo.Visible = true;
                //        divPrescriptionsToFax.Visible = true;
                //        //lblCountFaxesSent.Text = FaxedPrescriptions.CountFaxesSent.ToString();
                //        //lblLastDateFaxSent.Text = FaxedPrescriptions.LastDateFaxSent.ToString("MM/dd/yyyy");
                //        //btnStopFaxes.Visible = !FaxedPrescriptions.StopFaxes;
                //        //lblFaxesStopped.Visible = FaxedPrescriptions.StopFaxes;
                //        lstPrescriptions.DataSource = FaxedPrescriptions;
                //        lstPrescriptions.DataBind();

                //        var faxedRecordsAvailable = PrescriptionFaxes != null && PrescriptionFaxes.Any();
                //        faxesGrid.Visible = faxedRecordsAvailable;
                //        if (faxedRecordsAvailable)
                //        {
                //            faxesGrid.DataSource = PrescriptionFaxes;
                //            faxesGrid.DataBind();
                //        }
                //    }
                //} 
                #endregion
            }
        }

        void SetButtonState()
        {
            var transactionState = CurrentOrder.TransactionState;
            //if (!(AppLogic.OrderHasShippableComponents(OrderNumber)
            //  && CurrentOrder.ShippedOn == DateTime.MinValue) && txtTrackingNumber.Text.Length > 0 && transactionState != AppLogic.ro_TXStateCaptured)
            //{
            //    string status = Gateway.OrderManagement_DoCapture(CurrentOrder);
            //}
            //CurrentOrder = new Order(OrderNumber);
            //transactionState = CurrentOrder.TransactionState;

            btnAdjustOrderWeight.Enabled = !CurrentOrder.HasMultipleShippingAddresses();

            btnCapture.Enabled = (transactionState == AppLogic.ro_TXStateAuthorized || transactionState == AppLogic.ro_TXStatePending)
                && CurrentOrder.TransactionType != AppLogic.TransactionTypeEnum.RECURRING_AUTO;

            btnMarkAsShipped.Enabled = AppLogic.OrderHasShippableComponents(OrderNumber)
                && CurrentOrder.ShippedOn == DateTime.MinValue;

            btnSendToShipManager.Enabled = AppLogic.AppConfigBool("FedExShipManager.Enabled")
                && (transactionState == AppLogic.ro_TXStateAuthorized
                    || transactionState == AppLogic.ro_TXStateCaptured
                    || transactionState == AppLogic.ro_TXStatePending)
                && CurrentOrder.ShippedOn != DateTime.MinValue
                && CurrentOrder.TransactionType == AppLogic.TransactionTypeEnum.CHARGE;



            btnSendToShipManager.Text = CurrentOrder.ShippedOn == DateTime.MinValue
                ? AppLogic.GetString("admin.orderframe.SendToFedExShipManager", ThisCustomer.LocaleSetting)
                : AppLogic.GetString("admin.orderframe.ReSendToFedExShipManager", ThisCustomer.LocaleSetting);

            btnGetMaxMind.Enabled = CurrentOrder.MaxMindFraudScore == -1
                && AppLogic.AppConfigBool("MaxMind.Enabled");

            btnReceiptEmail.Enabled = !CurrentOrder.HasBeenEdited
                && (transactionState == AppLogic.ro_TXStateAuthorized
                    || transactionState == AppLogic.ro_TXStateCaptured
                    || transactionState == AppLogic.ro_TXStatePending);

            btnReceiptEmail.Text = CurrentOrder.ReceiptEMailSentOn == DateTime.MinValue
                ? AppLogic.GetString("admin.orderframe.SendReceiptEMail", ThisCustomer.LocaleSetting)
                : AppLogic.GetString("admin.orderframe.ReSendReceiptEmail", ThisCustomer.LocaleSetting);

            btnSendDistributorEmail.Enabled = !CurrentOrder.HasBeenEdited
                && (transactionState == AppLogic.ro_TXStateAuthorized
                    || transactionState == AppLogic.ro_TXStateCaptured
                    || transactionState == AppLogic.ro_TXStatePending);

            btnSendDistributorEmail.Text = CurrentOrder.DistributorEMailSentOn == DateTime.MinValue
                ? AppLogic.GetString("admin.orderframe.SendDistributorEmails", ThisCustomer.LocaleSetting)
                : AppLogic.GetString("admin.orderframe.ReSendDistributorEmails", ThisCustomer.LocaleSetting);

            btnPayPalReauth.Enabled = (transactionState == AppLogic.ro_TXStateAuthorized || transactionState == AppLogic.ro_TXStatePending)
                && CurrentOrder.TransactionType != AppLogic.TransactionTypeEnum.RECURRING_AUTO;

            //Add warnings to some of the button actions
            btnMarkAsShipped.OnClientClick = (transactionState == AppLogic.ro_TXStateCaptured) ?
                "return confirm('Are you sure you want to set the shipping info and email it to the customer?')"
                : "return confirm('Are you sure you want to proceed? The payment for this order has not yet cleared, and this will email the customer.')";

            btnSendDistributorEmail.OnClientClick = string.Format("return confirm('{0}');", AppLogic.GetString("admin.orderframe.QuerySendDistributorEmail", ThisCustomer.LocaleSetting));
            btnReceiptEmail.OnClientClick = string.Format("return confirm('{0}');", AppLogic.GetString("admin.orderframe.QuerySendReceiptEmail", ThisCustomer.LocaleSetting));
            btnChangeEmail.OnClientClick = string.Format("return confirm('{0}');", AppLogic.GetString("admin.orderframe.QueryChange", ThisCustomer.LocaleSetting));
            btnAdjustOrderWeight.OnClientClick = string.Format("return confirm('{0}');", AppLogic.GetString("admin.orderframe.QueryChange", ThisCustomer.LocaleSetting));
            btnCancel.OnClientClick = string.Format(@"
													if (
														$('#ddlCancelActions').val() === 'MarkAsFraud'
														|| $('#ddlCancelActions').val() === 'ClearFraud'
													) 
													return confirm('{0}');", AppLogic.GetString("admin.orderframe.QueryMark", ThisCustomer.LocaleSetting));

            radOrderNew.Checked = GetOrderBooleanField(CurrentOrder.OrderNumber, "IsNew");
            radOrderNotNew.Checked = !radOrderNew.Checked;
        }

        void SetupCancelActions()
        {
            ddlCancelActions.Items.Clear();

            var paymentMethod = CurrentOrder.PaymentMethod;
            var paymentGateway = CurrentOrder.PaymentGateway;
            var orderHasBeenEdited = CurrentOrder.HasBeenEdited;
            var isCOD = paymentMethod == AppLogic.ro_PMCOD;
            var transactionState = CurrentOrder.TransactionState;
            var gateway = GatewayLoader.GetProcessor(paymentGateway);
            var transactionType = CurrentOrder.TransactionType;

			var adjustable = transactionState == AppLogic.ro_TXStateAuthorized
				&& (paymentMethod == AppLogic.ro_PMCreditCard
					|| paymentMethod == AppLogic.ro_PMMicropay
					|| paymentMethod == AppLogic.ro_PMPayPalExpress
					|| isCOD)
				&& !CurrentOrder.HasBeenEdited;

            var adhocable = (CurrentOrder.ParentOrderNumber == 0 || transactionType == AppLogic.TransactionTypeEnum.RECURRING_AUTO)
                && CurrentOrder.TransactionIsCaptured()
                && (paymentMethod == AppLogic.ro_PMCreditCard
                    || paymentMethod == AppLogic.ro_PMMicropay
                    || paymentMethod == AppLogic.ro_PMPayPalExpress)
                && !CurrentOrder.HasBeenEdited
                && (transactionType != AppLogic.TransactionTypeEnum.RECURRING_AUTO || CurrentOrder.AuthorizationPNREF.Length > 0)
                && gateway.SupportsAdHocOrders();

            var forcevoidable = !CurrentOrder.HasBeenEdited
                && (transactionState == AppLogic.ro_TXStateAuthorized
                    || transactionState == AppLogic.ro_TXStatePending)
                && transactionType != AppLogic.TransactionTypeEnum.RECURRING_AUTO;

            var voidable = forcevoidable
                && paymentMethod != AppLogic.ro_PMCOD
                && paymentMethod != AppLogic.ro_PMPurchaseOrder
                && paymentMethod != AppLogic.ro_PMRequestQuote;     //Don't show the void option for payment methods that will just be rejected on the next page

			// Accept.js eChecks are not refundable, but we provide the option to "force refund" if the funds are refunded outside of adnsf.
			var orderUsesAcceptJsEcheck = paymentMethod == AppLogic.ro_PMECheck && paymentGateway.EqualsIgnoreCase(Gateway.ro_GWACCEPTJS);
            var refundable = !orderHasBeenEdited
                && transactionState == AppLogic.ro_TXStateCaptured
                && (transactionType != AppLogic.TransactionTypeEnum.RECURRING_AUTO
                    || CurrentOrder.AuthorizationPNREF.Length > 0)
				&& !orderUsesAcceptJsEcheck;

			var paymentMethodAllowsRefunds =
				paymentMethod == AppLogic.ro_PMCreditCard
                    || paymentMethod == AppLogic.ro_PMMicropay
				|| paymentMethod == AppLogic.ro_PMAmazonPayments;

			var forcerefundable = (refundable && paymentMethodAllowsRefunds)
				|| (orderUsesAcceptJsEcheck && transactionState != AppLogic.ro_TXStateRefunded);
            var fraudable = !orderHasBeenEdited
                && transactionState != AppLogic.ro_TXStateFraud
                && transactionType == AppLogic.TransactionTypeEnum.CHARGE
                && paymentMethod != AppLogic.ro_PMAmazonPayments
                && !Customer.StaticIsAdminSuperUser(CurrentOrder.CustomerID);

            var clearfraudable = !orderHasBeenEdited
                && (transactionState == AppLogic.ro_TXStateFraud && transactionType == AppLogic.TransactionTypeEnum.CHARGE);

            var cancellable = (CurrentOrder.ParentOrderNumber == 0 || transactionType == AppLogic.TransactionTypeEnum.RECURRING_AUTO)
                && CurrentOrder.TransactionIsCaptured()
                && (paymentMethod == AppLogic.ro_PMCreditCard
                    || paymentMethod == AppLogic.ro_PMMicropay)
                && gateway.SupportsAdHocOrders()
                && !CurrentOrder.HasBeenEdited
                && (CurrentOrder.RecurringSubscriptionID.Length != 0
                    && CurrentOrder.AuthorizationPNREF.Length > 0
                    && CurrentOrder.RefundedOn == DateTime.MinValue);

            var cancelActions = new List<ListItem>();

            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.AdjustOrderTotal", ThisCustomer.LocaleSetting), OrderCancelActions.AdjustTotal.ToString(), adjustable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.CreateAdhocChargeRefund", ThisCustomer.LocaleSetting), OrderCancelActions.Adhoc.ToString(), adhocable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.Void", ThisCustomer.LocaleSetting), OrderCancelActions.Void.ToString(), voidable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.ForceVoid", ThisCustomer.LocaleSetting), OrderCancelActions.ForceVoid.ToString(), forcevoidable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.common.Refund", ThisCustomer.LocaleSetting), OrderCancelActions.Refund.ToString(), refundable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.ForceRefund", ThisCustomer.LocaleSetting), OrderCancelActions.ForceRefund.ToString(), forcerefundable));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.MarkAsFraud", ThisCustomer.LocaleSetting), OrderCancelActions.MarkAsFraud.ToString(), (fraudable && ThisCustomer.IsAdminSuperUser)));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.ClearFraudFlag", ThisCustomer.LocaleSetting), OrderCancelActions.ClearFraud.ToString(), (clearfraudable && ThisCustomer.IsAdminSuperUser)));
            cancelActions.Add(new ListItem(AppLogic.GetString("admin.orderframe.StopFutureBillingAndRefund", ThisCustomer.LocaleSetting), OrderCancelActions.CancelRecurring.ToString(), (cancellable)));

            foreach (var action in cancelActions.Where(i => i.Enabled))
                ddlCancelActions.Items.Add(action);

            ddlCancelActions.Enabled = btnCancel.Enabled = ddlCancelActions.Items.Count > 0;
        }

        void SetupPromotionDisplay()
        {
            var adminPromoUsages = new List<AdminPromoUsage>();

            using (var promoConn = DB.dbConn())
            {
                SqlParameter[] promoSpa = { new SqlParameter("@OrderNumber", OrderNumber) };
                var promoSQL = @"SELECT pu.ShippingDiscountAmount, pu.LineItemDiscountAmount, pu.OrderDiscountAmount, pu.DiscountAmount, p.Code, 
												CASE  WHEN pu.ShippingDiscountAmount + pu.LineItemDiscountAmount + pu.OrderDiscountAmount != pu.DiscountAmount THEN 1
													  WHEN pu.ShippingDiscountAmount + pu.LineItemDiscountAmount + pu.OrderDiscountAmount = pu.DiscountAmount THEN 0
													END
												AS GiftWithPurchase
											FROM PromotionUsage pu
											INNER JOIN Promotions p ON pu.PromotionID = p.ID
											WHERE pu.OrderId = @OrderNumber";

                promoConn.Open();
                using (var promoRS = DB.GetRS(promoSQL, promoSpa, promoConn))
                {
                    while (promoRS.Read())
                    {
                        var usage = new AdminPromoUsage()
                        {
                            Code = DB.RSField(promoRS, "Code"),
                            LineItemDiscount = Localization.CurrencyStringForGatewayWithoutExchangeRate(DB.RSFieldDecimal(promoRS, "LineItemDiscountAmount")),
                            ShippingDiscount = Localization.CurrencyStringForGatewayWithoutExchangeRate(DB.RSFieldDecimal(promoRS, "ShippingDiscountAmount")),
                            OrderDiscount = Localization.CurrencyStringForGatewayWithoutExchangeRate(DB.RSFieldDecimal(promoRS, "OrderDiscountAmount")),
                            TotalDiscount = Localization.CurrencyStringForGatewayWithoutExchangeRate(DB.RSFieldDecimal(promoRS, "DiscountAmount")),
                            GiftWithPurchase = DB.RSFieldBool(promoRS, "GiftWithPurchase")
                        };

                        adminPromoUsages.Add(usage);
                    }
                }
            }

            grdPromotions.DataSource = adminPromoUsages;
            grdPromotions.DataBind();
        }

        void SetupLineItemDisplay()
        {
            grdProducts.DataSource = CurrentOrder.CartItems;
            grdProducts.DataBind();
        }

        void BindDownloadsGrid()
        {
            List<DownloadItem> downloadItems = new List<DownloadItem>();

            foreach (CartItem c in CurrentOrder.CartItems)
            {
                if (c.IsDownload)
                {
                    DownloadItem downloadItem = new DownloadItem();
                    downloadItem.Load(c.ShoppingCartRecordID);

                    if (downloadItem.Status == DownloadItem.DownloadItemStatus.Pending &&
                        AppLogic.AppConfigBool("MaxMind.Enabled") &&
                        CurrentOrder.MaxMindFraudScore >= AppLogic.AppConfigNativeDecimal("MaxMind.DelayDownloadThreshold"))
                    {
                        HasDownloadItemsDelayed = true;
                    }

                    downloadItems.Add(downloadItem);
                }
            }

            grdDownloadItems.DataSource = downloadItems;
            grdDownloadItems.DataBind();
        }
        #endregion

        #region Events
        //protected void btnStopFaxes_Click(object sender, EventArgs e)
        //{
        //    PrescriptionToFax.ToggleSendFaxes(FaxedPrescriptions.OrderNumber, enableFaxes: false);
        //    SetupFaxDisplay();
        //}

        public void btnChangeEmail_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_ChangeOrderEMail(CurrentOrder, ThisCustomer.LocaleSetting, txtCustomerEmail.Text.Trim());
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnCapture_Click(object sender, EventArgs e)
        {
            //Need to do a warning/prompt here first
            string status = Gateway.OrderManagement_DoCapture(CurrentOrder);
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnMarkAsShipped_Click(object sender, EventArgs e)
        {
            AppLogic.eventHandler("OrderShipped").CallEvent("&OrderShipped=true&OrderNumber=" + OrderNumber.ToString());

            DateTime shippedOn = Localization.ParseNativeDateTime(dpShippedOn.SelectedDate.ToString());

            if (shippedOn == System.DateTime.MinValue)
                shippedOn = System.DateTime.Now;

            string shippedVia = txtShippedVia.Text.Trim();
            string trackingNumber = txtTrackingNumber.Text.Trim();

            string status = Gateway.OrderManagement_MarkAsShipped(CurrentOrder, ThisCustomer.LocaleSetting, shippedVia, trackingNumber, shippedOn);
            if (string.Equals(status, AppLogic.ro_OK, StringComparison.OrdinalIgnoreCase))
            {
                TryTrackFulfilledOrder(shippedOn, shippedVia, trackingNumber);
            }
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        void TryTrackFulfilledOrder(DateTime shippedOn, string shippedVia, string trackingNumber)
        {
            try
            {
                var order = new Order(OrderNumber, ThisCustomer.LocaleSetting);
                if (order.IsEmpty)
                    return;

                var shippedOnUtc = shippedOn.Kind == DateTimeKind.Utc
                    ? shippedOn
                    : shippedOn.ToUniversalTime();

                var klaviyo = new KlaviyoService();
                klaviyo.TrackEvent(new TrackEventRequest
                {
                    MetricName = "Fulfilled Order",
                    Email = !string.IsNullOrWhiteSpace(order.EMail) ? order.EMail : OrderCustomer?.EMail,
                    FirstName = OrderCustomer?.FirstName,
                    LastName = OrderCustomer?.LastName,
                    ExternalId = OrderCustomer != null && OrderCustomer.CustomerID > 0
                        ? OrderCustomer.CustomerID.ToString()
                        : null,
                    PhoneNumber = OrderCustomer?.Phone,
                    Time = shippedOnUtc,
                    UniqueId = "fulfilled_order_" + order.OrderNumber,
                    EmailMarketingConsent = OrderCustomer?.OKToEMail,
                    SmsMarketingConsent = null,
                    ConsentTimestampUtc = shippedOnUtc,
                    ConsentSource = "fulfillment",
                    ProfileProperties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(OrderCustomer),
                    Properties = new Dictionary<string, object>
                    {
                        { "order_id", order.OrderNumber.ToString() },
                        { "fulfillment_status", "shipped" },
                        { "shipment_date_utc", KlaviyoService.ToIso8601Utc(shippedOnUtc) },
                        { "shipped_via", shippedVia ?? string.Empty },
                        { "tracking_number", trackingNumber ?? string.Empty }
                    }
                });
            }
            catch
            {
                // Never block admin fulfillment action due to analytics.
            }
        }

        public void btnAdjustOrderWeight_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_SetOrderWeight(CurrentOrder, ThisCustomer.LocaleSetting, decimal.Parse(txtOrderWeight.Text.Trim()));
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnSendToShipManager_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_SendToFedexShippingMgr(CurrentOrder, ThisCustomer.LocaleSetting);

            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnReSendToTaxJar_Click(object sender, EventArgs e)
        {
            //Compunix - TaxJar Integration
            if (AppLogic.AppConfigBool("Compunix.TaxJar.Orders.Enabled") 
                && CurrentOrder.EMail.EqualsIgnoreCase(AppLogic.AppConfig("Compunix.TaxJar.TestMode.Email")))
            {
                TaxJar taxJar = new TaxJar();
                taxJar.CreateTaxJarOrder(CurrentOrder);
            }
            //Compunix - TaxJar Integration
        }

        protected void btnViewFax_OnClick(object sender, EventArgs e)
        {
            var script = new StringBuilder();
            var cs = Page.ClientScript;

            Button btn = (Button)sender;
            var faxFileName = btn.CommandArgument;
            var faxUrl = "/ReceivedVetPDFs/" + faxFileName;

            script.Append(string.Format("window.open('{0}', '_blank'); location.href = location.href;\n", //location.href to reload the page completely and refresh the unopened fax count on the side menu
                faxUrl));

            cs.RegisterClientScriptBlock(this.Page.GetType(), Guid.NewGuid().ToString(), script.ToString(), true);

            PrescriptionToFax.UpdateFaxOpenedByCustomerService(OrderNumber.ToString(), faxFileName);
        }

        public void btnViewReceipt_Click(object sender, EventArgs e)
        {
            var script = new StringBuilder();
            var cs = Page.ClientScript;
            var urlHelper = DependencyResolver.Current.GetService<UrlHelper>();

            var receiptUrl = urlHelper.Action(
                actionName: ActionNames.Index,
                controllerName: ControllerNames.Receipt,
                routeValues: new RouteValueDictionary
                    {
                        { RouteDataKeys.OrderNumber, OrderNumber }
                    });

            script.Append(string.Format("window.open('{0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n",
                receiptUrl));

            cs.RegisterClientScriptBlock(this.Page.GetType(), Guid.NewGuid().ToString(), script.ToString(), true);

            SetupOrderDisplay();
        }

        public void btnUpdateNotes_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_SetPrivateNotes(CurrentOrder, LocaleSetting, txtAdminNotes.Text.Trim());
            status = Gateway.OrderManagement_SetCustomerServiceNotes(CurrentOrder, LocaleSetting, txtCustomerServiceNotes.Text.Trim());
            ShowMessage(status, status != AppLogic.ro_OK);

            //JWL Send Email with Customer Service Notes
            Gateway.OrderManagement_SendCSNote(CurrentOrder, LocaleSetting, txtCustomerServiceNotes.Text.Trim());
            //END
            SetupOrderDisplay();
        }

        public void btnReceiptEmail_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_SendReceipt(CurrentOrder, LocaleSetting);
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnRegenerateReceipt_Click(object sender, EventArgs e)
        {
            string status = CurrentOrder.RegenerateReceipt(new Customer(CurrentOrder.CustomerID));
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnPayPalReauth_Click(object sender, EventArgs e)
        {
            StringBuilder script = new StringBuilder();
            script.Append(String.Format("window.open('paypalreauthorder.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
            ClientScriptManager cs = Page.ClientScript;
            cs.RegisterClientScriptBlock(this.Page.GetType(), Guid.NewGuid().ToString(), script.ToString(), true);

            SetupOrderDisplay();
        }

        public void btnUpdateAmazonTransaction_Click(object sender, EventArgs e)
        {
            StringBuilder script = new StringBuilder();
            script.Append(String.Format("window.open('amazontransaction.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
            ClientScriptManager cs = Page.ClientScript;
            cs.RegisterClientScriptBlock(this.Page.GetType(), Guid.NewGuid().ToString(), script.ToString(), true);

            SetupOrderDisplay();
        }

        public void btnSendDistributorEmail_Click(object sender, EventArgs e)
        {
            string status = Gateway.OrderManagement_SendDistributorNotification(CurrentOrder, true);
            ShowMessage(status, status != AppLogic.ro_OK);

            SetupOrderDisplay();
        }

        public void btnReleaseDownload_Click(object sender, EventArgs e)
        {
            var btnReleaseDownload = (Button)sender;
            var row = (GridViewRow)btnReleaseDownload.NamingContainer;
            var txtDownloadLocation = row.FindControl("txtDownloadLocation") as TextBox;

            int itemId;
            if (!int.TryParse(btnReleaseDownload.CommandArgument, out itemId))
                return;

            var downloadItem = new DownloadItem();
            downloadItem.Load(itemId);

            if (txtDownloadLocation != null && !string.IsNullOrWhiteSpace(txtDownloadLocation.Text))
                downloadItem.UpdateDownloadLocation(txtDownloadLocation.Text.Trim());

            if (string.IsNullOrWhiteSpace(downloadItem.DownloadLocation))
            {
                ctrlAlertMessage.PushAlertMessage("You must set a download location to release a download", AlertMessage.AlertType.Error);
                return;
            }

            downloadItem.Release(true);
            downloadItem.SendDownloadEmailNotification(true);

            BindDownloadsGrid();
            SetupOrderDisplay();
        }

        public void btnGetMaxMind_Click(object sender, EventArgs e)
        {
            try
            {
                String fraudDetails = String.Empty;
                Address billingAddress = new Address();
                billingAddress.LoadByCustomer(CurrentOrder.CustomerID, AddressTypes.Billing);
                Address shippingAddress = new Address();
                shippingAddress.LoadByCustomer(CurrentOrder.CustomerID, AddressTypes.Shipping);
                Customer customer = new Customer(CurrentOrder.CustomerID, true);
                Decimal fraudScore = Gateway.MaxMindFraudCheck(OrderNumber
                , customer
                , billingAddress
                , shippingAddress
                , CurrentOrder.Total()
                , customer.CurrencySetting
                , CurrentOrder.PaymentMethod
                , out fraudDetails);

                DB.ExecuteSQL(String.Format("update orders set MaxMindFraudScore={0}, MaxMindDetails={1} where OrderNumber={2}", Localization.DecimalStringForDB(fraudScore), DB.SQuote(fraudDetails), OrderNumber.ToString()));
            }
            catch (Exception ex)
            {
                DB.ExecuteSQL(String.Format("update orders set MaxMindFraudScore={0}, MaxMindDetails={1} where OrderNumber={2}", -1.0M, DB.SQuote(ex.Message), CurrentOrder.OrderNumber.ToString()));
            }

            SetupOrderDisplay();
        }

        public void btnCancel_Click(object sender, EventArgs e)
        {
            string action = ddlCancelActions.SelectedValue;
            StringBuilder script = new StringBuilder();

            switch (action)
            {
                case "None":
                    {
                        return;
                    }
                case "Adhoc":
                    {
                        script.Append(String.Format("window.open('adhoccharge.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "Void":
                    {
                        script.Append(String.Format("window.open('voidorder.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "ForceVoid":
                    {
                        script.Append(String.Format("window.open('voidorder.aspx?ordernumber={0}&ForceVoid=1','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "Refund":
                    {
                        script.Append(String.Format("window.open('refundorder.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "ForceRefund":
                    {
                        script.Append(String.Format("window.open('refundorder.aspx?ordernumber={0}&force=true','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "MarkAsFraud":
                    {
                        Gateway.OrderManagement_MarkAsFraud(CurrentOrder, ThisCustomer.LocaleSetting);
                        return;
                    }
                case "ClearFraud":
                    {
                        Gateway.OrderManagement_ClearFraud(CurrentOrder, LocaleSetting);
                        return;
                    }
                case "CancelRecurring":
                    {
                        script.Append(String.Format("window.open('recurringrefundcancel.aspx?ordernumber={0}','toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=no,width=600,height=500,left=0,top=0');\n", OrderNumber));
                        break;
                    }
                case "AdjustTotal":
                    {
                        Response.Redirect(String.Format("adjustcharge.aspx?ordernumber={0}", OrderNumber));
                        break;
                    }
            }

            ClientScriptManager cs = Page.ClientScript;
            cs.RegisterClientScriptBlock(this.Page.GetType(), Guid.NewGuid().ToString(), script.ToString(), true);

            SetupOrderDisplay();
        }

        protected void radOrderNew_CheckedChanged(object sender, EventArgs e)
        {
            var orderSql = @"UPDATE Orders SET IsNew = @isNew WHERE OrderNumber = @orderNumber";

            var orderParams = new SqlParameter[]
            {
                new SqlParameter("@isNew", radOrderNew.Checked),
                new SqlParameter("@orderNumber", CurrentOrder.OrderNumber),
            };

            try
            {
                DB.ExecuteSQL(orderSql, orderParams);
                SetButtonState();
                var alertString = radOrderNew.Checked
                    ? AppLogic.GetString("admin.order.IsNewSet")
                    : AppLogic.GetString("admin.order.NotNewSet");

                ctrlAlertMessage.PushAlertMessage(alertString, AlertMessage.AlertType.Success);
            }
            catch (Exception exception)
            {
                ctrlAlertMessage.PushAlertMessage(exception.Message, AlertMessage.AlertType.Error);
            }
        }

        protected void grdDownloadItems_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            var downloadItem = e.Row.DataItem as DownloadItem;

            var litDownloadItemName = e.Row.FindControl("litDownloadItemName") as Literal;
            if (litDownloadItemName != null)
                litDownloadItemName.Text = downloadItem.DownloadName;

            var litDownloadReleasedOn = e.Row.FindControl("litDownloadReleasedOn") as Literal;
            if (litDownloadReleasedOn != null)
                litDownloadReleasedOn.Text = FormatDateTime(downloadItem.ReleasedOn);

            var litDownloadExpirationLabel = e.Row.FindControl("litDownloadExpirationLabel") as Literal;
            if (litDownloadExpirationLabel != null)
                litDownloadExpirationLabel.Text = downloadItem.ExpiresOn < DateTime.Now
                    ? AppLogic.GetString("admin.orderframe.DownloadExpiredOn")
                    : AppLogic.GetString("admin.orderframe.DownloadExpiresOn");

            var litDownloadExpiresOn = e.Row.FindControl("litDownloadExpiresOn") as Literal;
            if (litDownloadExpiresOn != null)
                litDownloadExpiresOn.Text = FormatDateTime(downloadItem.ExpiresOn);

            var txtDownloadLocation = e.Row.FindControl("txtDownloadLocation") as TextBox;
            if (txtDownloadLocation != null)
                txtDownloadLocation.Text = downloadItem.DownloadLocation;

            var btnReleaseDownload = e.Row.FindControl("btnReleaseDownload") as Button;
            if (btnReleaseDownload != null)
            {
                btnReleaseDownload.Enabled = AppLogic
                    .AppConfig("Download.ReleaseOnAction", StoreId, true)
                    .Equals("manual", StringComparison.OrdinalIgnoreCase);

                if (downloadItem.ReleasedOn < DateTime.Now)
                    btnReleaseDownload.Text = "Re-Release Download";
            }
        }

        protected void grdDownloadItems_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdDownloadItems.PageIndex = e.NewPageIndex;
            BindDownloadsGrid();
        }

        protected void grdProducts_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdProducts.PageIndex = e.NewPageIndex;
            SetupLineItemDisplay();
        }

        protected void grdPromotions_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdPromotions.PageIndex = e.NewPageIndex;
            SetupPromotionDisplay();
        }

        protected void rptChildOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var childOrder = e.Item.DataItem as Order;
            if (childOrder == null)
                return;

            HyperLink childLink = e.Item.FindControl("childLink") as HyperLink;

            if (childLink == null)
                return;

            childLink.NavigateUrl = String.Format("order.aspx?ordernumber={0}", childOrder.OrderNumber);
        }

        #endregion

        #region Lookup methods
        int GetOrderCount(int CustomerId)
        {
            string lookupSQL = String.Format("select count(ordernumber) as N from orders   with (NOLOCK)  where TransactionState in ({0},{1}) AND CustomerID = @CustomerID",
                DB.SQuote(AppLogic.ro_TXStateCaptured),
                DB.SQuote(AppLogic.ro_TXStateAuthorized));

            List<SqlParameter> lookupParams = new List<SqlParameter>() { new SqlParameter("@CustomerID", CustomerId) };

            return DB.GetSqlN(lookupSQL, lookupParams.ToArray());
        }

        string GetOrderMungedStringField(int OrderNum, string FieldName)
        {
            var fieldValue = string.Empty;
            var lookupSQL = string.Format("SELECT {0} FROM Orders WHERE OrderNumber = @OrderNumber", FieldName);
            var lookupParams = new List<SqlParameter>() { new SqlParameter("@OrderNumber", OrderNum) };

            using (var lookupConn = new SqlConnection(DB.GetDBConn()))
            {
                lookupConn.Open();
                using (var reader = DB.GetRS(lookupSQL, lookupParams.ToArray(), lookupConn))
                {
                    while (reader.Read())
                    {
                        fieldValue = Security.UnmungeString(DB.RSField(reader, FieldName));
                    }
                }
            }

            return fieldValue;
        }

        string GetOrderStringField(int OrderNum, string FieldName)
        {
            var fieldValue = string.Empty;
            var lookupSQL = string.Format("SELECT {0} FROM Orders WHERE OrderNumber = @OrderNumber", FieldName);
            var lookupParams = new List<SqlParameter>() { new SqlParameter("@OrderNumber", OrderNum) };

            using (var lookupConn = new SqlConnection(DB.GetDBConn()))
            {
                lookupConn.Open();
                using (var reader = DB.GetRS(lookupSQL, lookupParams.ToArray(), lookupConn))
                {
                    while (reader.Read())
                    {
                        fieldValue = DB.RSField(reader, FieldName);
                    }
                }
            }

            return fieldValue;
        }

        bool GetOrderBooleanField(int OrderNum, string FieldName)
        {
            bool fieldValue = false;
            string lookupSQL = String.Format("SELECT {0} FROM Orders WHERE OrderNumber = @OrderNumber", FieldName);
            List<SqlParameter> lookupParams = new List<SqlParameter>() { new SqlParameter("@OrderNumber", OrderNum) };

            using (var lookupConn = new SqlConnection(DB.GetDBConn()))
            {
                lookupConn.Open();
                using (var reader = DB.GetRS(lookupSQL, lookupParams.ToArray(), lookupConn))
                {
                    while (reader.Read())
                    {
                        fieldValue = DB.RSFieldBool(reader, FieldName);
                    }
                }
            }

            return fieldValue;
        }

        DateTime GetCustomerRegisterDate(int CustomerId)
        {
            DateTime registerDate = System.DateTime.MinValue;
            string lookupSQL = "SELECT RegisterDate FROM Customer WHERE CustomerID = @CustomerID";
            List<SqlParameter> lookupParams = new List<SqlParameter>() { new SqlParameter("@CustomerID", CustomerId) };

            using (var lookupConn = new SqlConnection(DB.GetDBConn()))
            {
                lookupConn.Open();
                using (var reader = DB.GetRS(lookupSQL, lookupParams.ToArray(), lookupConn))
                {
                    while (reader.Read())
                    {
                        registerDate = DB.RSFieldDateTime(reader, "RegisterDate");
                    }
                }
            }

            return registerDate;
        }

        #endregion

        #region Display Formatting Methods
        void ShowMessage(string Message, bool IsError)
        {
            if (Message == AppLogic.ro_OK)
                Message = AppLogic.GetString("admin.orderdetails.UpdateSuccessful", ThisCustomer.LocaleSetting);

            lblMessage.Text = Message;

            if (IsError)
                divMessage.Attributes.Add("class", "alert alert-danger");
            else
                divMessage.Attributes.Add("class", "alert alert-success");

            divMessage.Visible = true;
        }

        string FormatAddress(AddressInfo Address)
        {
            string formattedAddress = string.Empty;

            formattedAddress += Address.m_FirstName + " " + Address.m_LastName;
            formattedAddress += Address.m_Company.Length > 0 ? "<div>" + Address.m_Company + "</div>" : string.Empty;
            formattedAddress += Address.m_Address1.Length > 0 ? "<div>" + Address.m_Address1 + "</div>" : string.Empty;
            formattedAddress += Address.m_Address2.Length > 0 ? "<div>" + Address.m_Address2 + "</div>" : string.Empty;
            formattedAddress += Address.m_Suite.Length > 0 ? "<div>" + Address.m_Suite + "</div>" : string.Empty;
            formattedAddress += Address.m_City.Length > 0 ? "<div>" + Address.m_City + ", " : "<div>";
            formattedAddress += Address.m_State.Length > 0 ? Address.m_State + " " : string.Empty;
            formattedAddress += Address.m_Zip.Length > 0 ? Address.m_Zip + "</div>" : "</div>";
            formattedAddress += Address.m_Country.Length > 0 ? "<div>" + Address.m_Country + "</div>" : string.Empty;

            return formattedAddress;
        }

        string FormatDateTime(DateTime OriginalTime)
        {
            string displayDate = "N/A";

            if (OriginalTime != null && OriginalTime != System.DateTime.MinValue)
                displayDate = Localization.ToNativeDateTimeString(OriginalTime);

            return displayDate;
        }

        string FormatStringForDisplay(string OriginalString)
        {
            string displayString = "N/A";

            if (!String.IsNullOrEmpty(OriginalString) && OriginalString != "0")
                displayString = OriginalString;

            return displayString;
        }

        string FormatCardNumberForDisplay(string CardType)  //Weird thing to pass in, but it saves a DB lookup
        {
            string cardNumber = String.Empty;

            //Might be PayPal info
            if (CardType.StartsWith(AppLogic.ro_PMPayPal, StringComparison.InvariantCultureIgnoreCase))
            {
                cardNumber = AppLogic.GetString("admin.orders.PaymentMethod.PayPal", ThisCustomer.LocaleSetting);
                return cardNumber;
            }

            //Maybe we didn't store anything at all?
            if ((!AppLogic.AppConfigBool("StoreCCInDB") || CurrentOrder.CardNumber.Length == 0 || CurrentOrder.CardNumber == AppLogic.ro_CCNotStoredString))
            {
                cardNumber = AppLogic.GetString("admin.orderframe.NotStored", ThisCustomer.LocaleSetting);

                return cardNumber;
            }

            //Finally, try for the real thing
            if (AppLogic.AppConfigBool("StoreCCInDB") && ThisCustomer.AdminCanViewCC)
            {
                cardNumber = AppLogic.AdminViewCardNumber(CurrentOrder.CardNumber, "Orders", OrderNumber);
                if (cardNumber.Length > 0 && cardNumber != AppLogic.ro_CCNotStoredString) //log admin viewing card number
                {
                    Security.LogEvent("Viewed Credit Card Success", AppLogic.GetString("admin.orderframe.ViewedCardNumber", SkinID, LocaleSetting) + cardNumber.Substring(cardNumber.Length - 4).PadLeft(cardNumber.Length, '*') + " " + AppLogic.GetString("admin.orderframe.ViewedCardNumberOnOrderNumber", SkinID, LocaleSetting) + OrderNumber.ToString(), OrderCustomer.CustomerID, ThisCustomer.CustomerID, Convert.ToInt32(ThisCustomer.CurrentSessionID));
                }
            }

            return cardNumber;
        }
        #endregion

        #region Maintenance Methods

        void ShippingManagerUpdate()
        {
            if (AppLogic.AppConfigBool("FedExShipManager.Enabled"))
            {
                // look for status back from shipmanager
                using (var shippingManagerConn = DB.dbConn())
                {
                    shippingManagerConn.Open();
                    using (var rsfedex = DB.GetRS("SELECT * FROM ShippingImportExport WHERE (TrackingNumber IS NOT NULL and TrackingNumber <> '') ", shippingManagerConn))
                    {
                        while (rsfedex.Read())
                        {
                            string tracking = DB.RSField(rsfedex, "TrackingNumber").Trim();
                            string shippedVia = CommonLogic.IIF(DB.RSField(rsfedex, "ServiceCarrierCode").Length != 0, DB.RSField(rsfedex, "ServiceCarrierCode"), AppLogic.GetString("order.cs.1", SkinID, LocaleSetting));
                            decimal cost = DB.RSFieldDecimal(rsfedex, "Cost");
                            decimal weight = DB.RSFieldDecimal(rsfedex, "Weight");
                            int ordno = DB.RSFieldInt(rsfedex, "OrderNumber");

                            try
                            {
                                //send confirmation before we put the price in shippedVia
                                Order.MarkOrderAsShipped(ordno, shippedVia, tracking, DateTime.Now, false, !AppLogic.AppConfigBool("BulkImportSendsShipmentNotifications"));
                                //Update Orders
                                DB.ExecuteSQL(String.Format("UPDATE Orders SET ShippedVia = {0}, CarrierReportedWeight = {1}, CarrierReportedRate = {2}, ShippingTrackingNumber = {3} WHERE OrderNumber = {4}",
                                    DB.SQuote(shippedVia + "|" + cost),
                                    DB.SQuote(weight.ToString()),
                                    DB.SQuote(cost.ToString()),
                                    DB.SQuote(tracking),
                                    ordno));

                                //Delete from FedEx synch table
                                DB.ExecuteSQL(String.Format("DELETE FROM ShippingImportExport WHERE OrderNumber = {0}", ordno));
                            }
                            catch (Exception ex)
                            {
                                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
                            }
                        }
                    }
                }
            }
        }

        #endregion

        protected void btnStopFax_OnClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            var prescriptionToFaxId = Convert.ToInt32(btn.CommandArgument);

            PrescriptionToFax.ToggleSendFaxes(prescriptionToFaxId, enableFaxes: false);
            SetupFaxDisplay();
        }
        protected string IsRecurring(int orderNumber)
        {
            try
            {
                Order _order = new Order(orderNumber);
                int ProcessCustomerID = Order.GetOrderCustomerID(orderNumber);
                Customer ProcessCustomer = new Customer(ProcessCustomerID, true);
                ShoppingCart _shoppingCart = new ShoppingCart(_order.SkinID, ProcessCustomer, CartTypeEnum.RecurringCart, _order.ParentOrderNumber == 0 ? _order.OrderNumber : _order.ParentOrderNumber, false, 0, null);

                if (_shoppingCart.CartItems.Count() > 0 && _shoppingCart.CartItems.Where(x => x.RecurringIntervalType != 1).Count() > 0)
                {
                    return "Yes";
                }
                else
                {
                    return "No";
                }
            }
            catch (Exception ex)
            {

                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
                return "No";
            }
        }
    }

    /*Check it is recurring order*/

}
