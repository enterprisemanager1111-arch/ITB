<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ActiveCampaign.aspx.cs" Inherits="Moco.ActiveCampaign.Prefix.ActiveCampaignPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Active Campaign</title>
    <style type="text/css">
        ::-webkit-input-placeholder {
            color: lightgrey;
            font-size: 16px;
            font-family: Comic Sans MS, Comic Sans, cursive;
        }

        ::-moz-placeholder {
            color: lightgrey;
            font-size: 16px;
            font-family: Comic Sans MS, Comic Sans, cursive;
        }

        :-ms-input-placeholder {
            color: lightgrey;
            font-size: 16px;
            font-family: Comic Sans MS, Comic Sans, cursive;
        }

        ::placeholder {
            color: lightgrey;
            font-size: 16px;
            font-family: Comic Sans MS, Comic Sans, cursive;
        }
		
        .button {
            font-size: 16px;
            font-family: Comic Sans MS, Comic Sans, cursive;
			background-color: white;
			color:black;
			border-radius: 7px;
			border: 1px solid black;
        }
        .button:hover { 
			background-color: black;
			color:white;
        }

        div:empty {
            display: none;
        }
        .padding {
            padding: 25px 25px;
        }
        .version {
			right: 10px;
			position: fixed;
			top: 10px;
			font-size: x-small;
        } 
        .literallbl {
            margin: 0px 10px ;
			margin-top:10px;
        }
        input {
            width: 80%;
            margin: 10px 10px;
            border-radius: 4px;
            padding: 15px 15px;

        }
		select{
            width: 80%;
            margin: 10px 10px;
            border-radius: 4px;
            padding: 15px 15px;
		}
        img {
            vertical-align: middle;
        }
        .appconfig_key_link { 
        }
        .outer {
            margin: 100px auto;
            box-shadow: #ccc 1px 3px 3px 4px;
            width: 50%;
        }
        @media (max-width:1024px) {
            .outer {
                width: 90%;
            }
        }
        @media (max-width:1322px) and (min-width:1025px) {
            .outer {
                width: 80%;
            }
        }
		input[type="checkbox"]{
			width: 30px; /*Desired width*/
			height: 30px; /*Desired height*/
			cursor: pointer; 
		}
		.store_enable input{
			margin-left: 50px;
			vertical-align: middle;
		}
		.appconfig_key_link{ 
			font-size:x-small;
		}
		.AltColumn{
			text-align:center; 
		} 
		.AltColumnImg{ 
			display: block;
			margin-left: auto;
			margin-right: auto; 
		}
        .BottomRow {
			border-bottom:2px solid black;
        }
        .LeftColumn {
			border:1px none black;
			border-left:1px solid black;
        }
        .RightColumn {
			border:1px none black;
			border-right:1px solid black;
        }  
        .conn_logo_connection {
			padding-right: 10px;
			padding-left: 10px;
            width:100px;
        }    
        .config_txt_name {
			font-size: small;
			color: red;  
        }    
        .config_txt_value { 
			text-align:center; 
        }    
        .config_txt_description { 
			font-size: small;
            width:200px;
        }    
        .config_link {
			text-align:center;
        }
        .config_txt_count {
			text-align:center;
        }
        .lbl_tester {
			width:300px;
        }     
        .tester_txt_id {  
        }    
        .tester_txt_name { 
            text-align:center;
            font-size:smaller;
        }   
        .tester_txt_callout { 
            font-size:smaller; 
        }      
        .tester_txt_xmlpackage { 
            font-size:smaller;
        }     
        .tester_txt_debug { 
            text-align:center;
            font-size:smaller;
        }    
        .tester_txt_active { 
            text-align:center;
            font-size:smaller;
        }   
        .tester_txt_upgrade { 
            font-size:smaller;
        }      
        #txtSiteScript{
            width:100%;
            height:500px;
        }
        .lbl_conn {
            width:200px;
        }
        .txt_conn {
            width:500px;
        }
        .text_area{
            margin: 10px 10px;
            border-radius: 4px;
            padding: 15px 15px;
        }
        .text_area_lbl{
            margin: 10px 10px;
            border-radius: 4px; 
            padding: 15px 15px;
            width:auto;
            height:200px;
			overflow-wrap:break-word;
			color:white;
			background-color:black;
        }
        .auto_lbl_value {
            height: 15px;
            line-height: 60px;
            margin: 10px 10px;
            border-radius: 4px;
            padding: 15px 15px;
            font-size: 30px;
        }
        .disabled_txt{
            background-color:lightgray;
            cursor:none;
        }
		.customer_button{

		}
		.delete_button{
			background-color:red;
			color:white; 
		}

    </style>
</head>
<body> 

    <form id="form1" runat="server" >
		<div style="margin: 10px 10px;">
			<img src="https://www.morrisonconsulting.com/wp-content/uploads/2017/04/Moco-Logo255x53.png" alt="Morrison Consulting logo" style="width:255px; height:53px;" /> 
			<svg xmlns="http://www.w3.org/2000/svg" style="vertical-align: middle;fill:blue;" height="53" viewBox="0 0 320 33" class="mw-100">
				<path fill-rule="evenodd" d="M239.62.248c1.152 0 1.395.691 1.395 1.272v2.139h-2.202c-1.102 0-1.333-.658-1.333-1.21V.25h2.14zm-.187 7.008c.913 0 1.396.46 1.396 1.333v17.954h-1.985v-.07c-.711-.064-1.178-.58-1.178-1.325V7.256h1.767zM134.365 21.255c.68.617.875.874.882.885l.079.105-.09.095c-3.062 3.207-6.137 4.575-10.283 4.575-7.442 0-13.055-5.772-13.055-13.426C111.898 5.925 117.66 0 125.015 0c5.048 0 7.833 1.988 10.091 4.136l.11.104-.102.112c-.005.006-.567.63-1.121 1.184-.63.701-1.486.529-2.01.07-2.138-1.794-4.372-2.63-7.03-2.63-5.569 0-9.768 4.467-9.768 10.388 0 5.894 4.291 10.512 9.768 10.512 2.76 0 4.834-.78 7.157-2.693.572-.508 1.533-.65 2.255.072zM181.51 6.76c4.457 0 7.225 2.982 7.225 7.783v11.876h-1.644c-1.284 0-1.457-.8-1.457-1.582v-9.674c0-3.528-1.73-5.55-4.744-5.55-2.547 0-5.117 1.773-5.117 5.736v11.07h-1.705c-.9 0-1.396-.496-1.396-1.396v-9.922c0-3.437-1.773-5.488-4.743-5.488-2.965 0-5.116 2.438-5.116 5.798v9.612c0 1.115-.489 1.334-1.334 1.334h-1.767V7.07h1.705c.926 0 1.457.53 1.457 1.457V9.89c1.19-1.67 2.87-3.253 5.985-3.253 3.62 0 5.349 2.174 6.1 3.633 1.677-2.36 3.823-3.51 6.55-3.51zm22.388.062c4.464 0 9.209 3.51 9.209 10.015 0 6.506-4.745 10.016-9.21 10.016-2.877 0-5.203-1.215-7.1-3.712v9.17h-1.767c-.873 0-1.334-.483-1.334-1.396V7.194h1.52c1.034 0 1.58.525 1.58 1.519v1.99c1.899-2.611 4.226-3.881 7.102-3.881zm5.984 10.015c0-4.743-3.292-7.224-6.543-7.224-3.307 0-6.728 2.679-6.728 7.162 0 4.522 3.42 7.225 6.728 7.225 3.853 0 6.543-2.945 6.543-7.163zm51.411-8.247c0-.94.861-1.458 1.457-1.458h1.705v15.845c0 5.971-3.56 9.395-9.767 9.395-3.252 0-6.181-.907-8.71-2.695l-.108-.077.06-.119c.007-.015.194-.387.688-1.19.264-.43.603-.63.98-.625.311.008.656.143 1.156.45a12.04 12.04 0 0 0 5.872 1.528c4.276 0 6.728-2.408 6.728-6.605V21.25c-2.031 2.475-4.42 3.68-7.286 3.68-4.404 0-9.085-3.185-9.085-9.086 0-2.632 1-5.013 2.817-6.703 1.67-1.553 3.954-2.444 6.268-2.444 3.646 0 5.912 1.838 7.225 3.53V8.59zm.124 7.379c0-4.129-3.499-6.357-6.79-6.357-3.72 0-6.42 2.648-6.42 6.295 0 3.624 2.76 6.356 6.42 6.356 3.338 0 6.79-2.354 6.79-6.294zm17.644-9.147c4.501 0 7.41 3.03 7.41 7.72V26.48h-1.892c-.867 0-1.27-.422-1.27-1.332v-9.923c0-3.476-1.913-5.55-5.117-5.55-3.268 0-5.55 2.384-5.55 5.798l.063 11.007h-3.164V7.194h1.705c.726 0 1.458.412 1.458 1.333v1.642c1.514-2.222 3.65-3.347 6.357-3.347zm-54.326.124c5.277 0 8.217 2.74 8.28 7.719v11.754h-1.706c-.91 0-1.334-.404-1.334-1.271v-1.305c-1.699 1.972-4.016 3.01-6.728 3.01-4.964 0-7.226-3.167-7.226-6.109 0-3.882 3.018-6.108 8.28-6.108h3.193v1.085c0 .897-.456 1.333-1.395 1.333h-1.55c-3.46 0-5.365 1.289-5.365 3.628 0 2.493 2.395 3.628 4.62 3.628 3.576 0 6.17-2.1 6.17-4.992v-4.59c0-3.22-1.948-4.992-5.487-4.992-1.595 0-3.032.284-4.657.92-.591.197-1.31.18-1.565-.459a54.133 54.133 0 0 1-.56-1.494l-.048-.134.13-.06c2.38-1.081 4.523-1.563 6.948-1.563zm-78.078 0c5.276 0 8.217 2.74 8.28 7.719v11.754h-1.706c-.91 0-1.334-.404-1.334-1.271v-1.305c-1.698 1.972-4.015 3.01-6.728 3.01-4.964 0-7.225-3.167-7.225-6.109 0-3.882 3.018-6.108 8.28-6.108h3.17v1.085c0 .897-.457 1.333-1.395 1.333h-1.528c-3.46 0-5.364 1.289-5.364 3.628 0 2.493 2.395 3.628 4.62 3.628 3.576 0 6.17-2.1 6.17-4.992v-4.59c0-3.22-1.949-4.992-5.488-4.992-1.595 0-3.031.284-4.657.92-.594.199-1.31.18-1.564-.459a48.953 48.953 0 0 1-.56-1.494l-.05-.136.133-.058c1.841-.812 3.956-1.563 6.946-1.563zm171.69 7.162c.698.49 1.054 1.096 1.054 1.799v.349c-.008.543-.203 1.307-1.054 1.946l-.003.002c-.41.293-4.583 3.184-9.001 6.246-4.322 2.995-9.192 6.37-9.787 6.791v.487l-.289-.486c-.014-.025-.027-.046-.012-.08h-.009V28.62c0-.867.096-1.284 1.061-1.927.806-.518 13.564-9.365 15.257-10.537-1.68-1.167-14.274-9.91-15.137-10.542l-.102-.074c-.638-.462-1.14-.826-1.14-1.788V.726l.242.17c.753.524 18.427 12.843 18.92 13.212zm-11.047 3.422c-.437 0-.87-.152-1.326-.455-1.104-.737-6.767-4.675-6.824-4.715l-.066-.046v-1.942c0-.446.192-.799.529-.97.361-.184.812-.124 1.206.162.852.548 9.092 6.266 9.175 6.325l.187.129-.19.127s-.557.371-1.175.803c-.529.388-1.024.582-1.516.582zM44.256 22.06c.605.605.915.855.918.858l.125.1-.104.122c-1.507 1.757-3.755 3.775-7.808 3.775-5.454 0-9.892-4.493-9.892-10.016 0-5.651 4.345-10.077 9.892-10.077 3.117 0 5.486 1.048 7.68 3.398l.096.104-.095.105a34.87 34.87 0 0 1-1.06 1.123c-.608.606-1.246.571-2.07-.115-1.112-.902-2.533-1.825-4.613-1.825-3.703 0-6.605 3.174-6.605 7.225 0 4.052 2.983 7.226 6.79 7.226 1.757 0 3.37-.655 4.796-1.945.419-.336 1.29-.718 1.95-.057zM64.86.249c.848 0 1.395.572 1.395 1.458v1.953h-2.201c-1.102 0-1.334-.658-1.334-1.21V.25h2.14zm-.248 7.008c.913 0 1.395.46 1.395 1.333v17.954h-1.984v-.07c-.712-.064-1.179-.58-1.179-1.325V7.256h1.768zM84.996 8.28c.305-.732.859-1.087 1.693-1.087h2.16l-.095.217c-.076.174-7.57 17.373-7.877 18.048-.325.716-.794 1.022-1.567 1.022h-.373c-.798 0-1.294-.153-1.631-.963-.305-.672-7.8-17.995-7.875-18.17l-.094-.217h2.22c.847 0 1.438.388 1.756 1.15.225.675 4.924 12.076 5.81 14.227.888-2.15 5.594-13.557 5.873-14.227zm19.43 7.41c.18 0 .313-.048.39-.143.108-.127.134-.358.077-.668-.256-3.194-2.562-5.33-5.739-5.33-3.152 0-5.613 2.595-5.985 6.31-.001.011-.061.439-.061 1.039 0 .54.06.967.06.971.396 3.78 3.025 6.316 6.544 6.316 2.043 0 3.713-.615 5.105-1.882.37-.37 1.073-.599 1.814-.007.5.438.934.81.934.81l.122.104-.108.118c-2.261 2.48-4.706 3.586-7.929 3.586-5.497 0-9.643-4.333-9.643-10.077 0-5.746 3.986-10.078 9.271-10.078 4.825 0 8.376 3.27 8.837 8.14.077 1.041-.158 1.887-.68 2.449-.506.545-1.268.822-2.265.822-1.696 0-5.79.006-9.316.062l-.157.002v-1.212c0-.834.498-1.333 1.333-1.333h7.396zM15.264 1.205c.368.798 11.178 24.814 11.288 25.056l.098.219h-1.852c-.394 0-1.592 0-2.064-1.021-.342-.743-8.25-18.692-9.41-21.325L7.672 16.806h8.366v1.396c0 .909-.66 1.519-1.643 1.519H6.417c-.301.664-2.16 4.751-2.502 5.491-.48.892-1.04 1.269-1.877 1.269H0l.098-.22c.11-.244 11.042-24.563 11.287-25.115.34-.614.887-.96 1.506-.96h.744c.837 0 1.247.257 1.627 1.016l.002.004zm42.98 22.545c.175.13.383.392.383.9 0 .683-.06 1.234-.062 1.258l-.01.083-.075.038c-.984.493-2.557.823-3.915.823-3.539 0-5.488-1.95-5.488-5.489V.31h1.52c.96 0 1.58.572 1.58 1.458v5.488h4.373c.791 0 1.643.456 1.643 1.457v1.333h-6.015l.062 10.884c0 1.996 1.012 3.008 3.007 3.008.655 0 1.125-.115 1.82-.304.46-.138.89-.096 1.177.117z"></path>
			</svg>
			<div class="version">
                <div>
				    <asp:Literal runat="server" Text="0.0" ID="lblCurrentVersion" />
                </div>
                <div>
                    <asp:HyperLink runat="server" ID="btnLink" Target="_blank">Go To Active Campaign</asp:HyperLink>
                </div>
			</div>
		</div>
		<table>
			<tr>
				<td valign="top"style="width:100px; VERTICAL-ALIGN: TOP;">
					<asp:Button CssClass="button" runat="server" ID ="btnSetup" OnClick="TabSetupButton_Click" Text="Setup" Width="150px" /> 
					<asp:Button CssClass="button" runat="server" ID ="btnConn" OnClick="TabConnButton_Click" Text="Connections" Width="150px" /> 
					<asp:Button CssClass="button" runat="server" ID ="btnConfig" OnClick="TabConfigButton_Click" Text="AppConfigs" Width="150px" />  
					<asp:Button CssClass="button" runat="server" ID ="btnBatch" OnClick="TabBatchButton_Click" Text="Batch" Width="150px" />  
					<asp:Button CssClass="button" runat="server" ID ="btnSite" OnClick="TabSiteButton_Click" Text="Site Tracking" Width="150px"/> 
					<asp:Button CssClass="button" runat="server" ID ="btnEventTable" OnClick="TabEventTableButton_Click" Text="Events" Width="150px"/> 
					<asp:Button CssClass="button" runat="server" ID ="btnTest" OnClick="TabTestButton_Click" Text="Error Loggers" Width="150px" /> 
					<asp:Button CssClass="button" runat="server" ID ="btnAutomation" OnClick="Automation_Click" Text="Automations" Width="150px" /> 
				</td>
				<td valign="top"style="width:850px">
					<div style="margin: 10px 10px;">   
						<asp:Panel runat ="server" ID="pnlSetup" Visible ="true"> 
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<asp:Literal runat="server" Text="ApiKey:" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypApiKey" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control" ID="txtApiKey" runat="server" MaxLength="100" Width="600px" /> 
								</div>
							</div>
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<asp:Literal runat="server"  Text="AccountName:" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypAccountName" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control" ID="txtAccountName" runat="server" MaxLength="100"  Width="100px" />
								</div>
							</div>
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<asp:Literal runat="server" ID="lblDefaultListID"   Text="DefaultListID:" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypDefaultListId" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<asp:DropDownList CssClass="form-control" ID="cmbDefaultListID" runat="server" MaxLength="100" Width="250px" />  
								</div>
							</div> 
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<asp:Literal runat="server" ID="lblUrlVersion2"  Text="Url Version 2:" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypUrlVersion2" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control" ID="txtUrlVersion2" runat="server" MaxLength="400" Width="600px" placeholder="https://[ACCOUNT_NAME].activehosted.com/admin/api.php"   /> 
								</div>
							</div>
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<asp:Literal runat="server" ID="lblUrlVersion3"  Text="Url Version 3:" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypUrlVersion3" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control" ID="txtUrlVersion3" runat="server" MaxLength="400" Width="600px" placeholder="https://[ACCOUNT_NAME].api-us1.com/api/3/"   /> 
								</div>
							</div> 
							<div class="row form-group">
								<asp:CheckBox CssClass="form-control" ID="chkEnableSiteTracking" runat="server"  Width="50px" />
								<asp:Literal runat="server" ID="lblEnableSiteTracking"  Text="Enable Site Tracking:" />
								<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypEnableSiteTracking" Target="_blank">View AppConfig</asp:HyperLink>

								<asp:CheckBox CssClass="form-control" ID="chkConnectionOnePer" runat="server"  Width="50px" />
								<asp:Literal runat="server" ID="Literal2"  Text="Create Only One Connection:" />
								<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypConnectionOnePer" Target="_blank">View AppConfig</asp:HyperLink> 
							</div> 
							<span> 
								<asp:Button CssClass="button save_button"  runat="server" ID ="btnSave" OnClick="Save_Click" Text="Save" Width="75px" />  
								

							</span> 
						</asp:Panel>
						<asp:Panel runat ="server" ID="pnlBatch" Visible ="true">  
						    <asp:Panel runat ="server" ID="pnlBatchEnd" Visible ="true">  
							    <div class="row form-group">
								    <asp:Literal runat="server" Text="ApiKey" ID ="lblStartTime" />
							    </div>
							    <div class="row form-group">
								    <asp:Literal runat="server" Text="ApiKey" ID ="lblEndTime" />
							    </div>
							    <div class="row form-group">
								    <asp:Literal runat="server" Text="ApiKey" ID ="lblTotalTime" />
							    </div>  
							    <div class="row form-group">
								    <asp:Literal runat="server" Text="ApiKey" ID ="lblCount" />
							    </div> 
						    </asp:Panel>  
						    <asp:Panel runat ="server" ID="pnlBatchStart" Visible ="true">   
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server" Text="Store Selection: " /> 
								    </div>
								    <div class="col-sm-6">
									<asp:DropDownList CssClass="form-control" ID="cmbBatchStores" runat="server" MaxLength="100" Width="250px" />
								    </div>
							    </div>
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server" Text="Start Date" /> 
								    </div>
								    <div class="col-sm-6">
									    <asp:TextBox CssClass="form-control" ID="txtBatchStart" runat="server" TextMode="Date"  Width="130px" /> 
								    </div>
							    </div> 
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server"  Text="End Date" /> 
								    </div>
								    <div class="col-sm-6">
									    <asp:TextBox CssClass="form-control" ID="txtBatchEnd" runat="server" TextMode="Date"  Width="130px" /> 
								    </div>
							    </div> 
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server" ID="Literal3"  Text="Email Addresses for updates" /> 
								    </div>
								    <div class="col-sm-6">
									    <asp:TextBox CssClass="form-control text_area" ID="txtBatchEmails" runat="server" TextMode="MultiLine" Rows="14" Width="500px" Height="80px"  /> 
								    </div>
							    </div>  
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server" ID="Literal1"  Text="Run Batch Orders" /> 
								    </div>
								    <div class="col-sm-6">
								        <asp:Button CssClass="button customer_button delete_button"  runat="server" ID ="btnBatchDeleteOrders" OnClick="BatchDeleteOrders_Click" Text="Delete Orders" Width="175px" />  
								        <asp:Button CssClass="button customer_button"  runat="server" ID ="btnBatchOrders" OnClick="BatchOrders_Click" Text="Import Orders" Width="175px" />
								        <asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypBatchOrders" Target="_blank">View Query</asp:HyperLink>   
								    </div>
							    </div>
							    <div class="row form-group">
								    <div class="col-sm-3 literallbl">
									    <asp:Literal runat="server" ID="Literal4"  Text="Run Batch Customers" /> 
								    </div>
								    <div class="col-sm-6"> 
								        <%--<asp:Button CssClass="button customer_button delete_button"  runat="server" ID ="btnBatchDeleteCustomers" OnClick="BatchDeleteCustomers_Click" Text="Delete Customers" Width="175px" />--%>
								        <asp:Button CssClass="button customer_button"  runat="server" ID ="btnBatchCustomers" OnClick="BatchCustomers_Click" Text="Import Customers" Width="175px" />
								        <asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypBatchCustomers" Target="_blank">View Query</asp:HyperLink>   
								    </div>
							    </div>
                                  
						    </asp:Panel>  
						</asp:Panel>  
						<asp:Panel runat ="server" ID="pnlConfig" Visible ="true"> 
							<asp:Table runat="server" ID="tableConfig" Visible="true" Enabled ="true" ViewStateMode="Enabled" GridLines="Both" Width="100%" BorderStyle="None"   >
								<asp:TableHeaderRow runat="server">
									<asp:TableHeaderCell runat="server" Text ="Name">
									</asp:TableHeaderCell>
									<asp:TableHeaderCell runat="server" Text ="Default Value" >
									</asp:TableHeaderCell>
									<asp:TableHeaderCell runat="server" Text ="Description">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="Stores Used"  Width ="50px" >
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="View"  Width ="80px"  >
									</asp:TableHeaderCell> 
								</asp:TableHeaderRow> 
							</asp:Table>
						</asp:Panel>  
						<asp:Panel runat ="server" ID="pnlConn" Visible ="true" Enabled="true">
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Connections</label>
                                </div> 
                                <asp:DropDownList runat="server" ID="lstConnConnections" CssClass="txt_conn" onchange="selectedConn(this)"  ></asp:DropDownList>
                            </div>
                            <hr> 
                            <script type="text/javascript"> 
                                function selectedConn(item) { 
                                    document.getElementById('imgConnLogo').src = item.options[item.selectedIndex].getAttribute('LogoUrl');
                                    document.getElementById('txtConnName').value = item.options[item.selectedIndex].getAttribute('Name');
                                    document.getElementById('txtConnId').value = item.options[item.selectedIndex].getAttribute('value');
                                    document.getElementById('txtConnService').value = item.options[item.selectedIndex].getAttribute('Service'); 

                                    var store = item.options[item.selectedIndex].getAttribute('StoreId');
                                    if ("" == store) {
                                        document.getElementById('txtConnStoreId').value = "--";
                                        document.getElementById('txtConnStoreName').value = "Not Connected To A Store";
                                        document.getElementById('hypConnStore').setAttribute('href', "javascript:void(0)");
                                    }
                                    else { 
                                        document.getElementById('txtConnStoreId').value = store;
                                        document.getElementById('txtConnStoreName').value = item.options[item.selectedIndex].getAttribute('StoreName');
                                        document.getElementById('hypConnStore').setAttribute('href', "http://" + item.options[item.selectedIndex].getAttribute('StoreUrl'));
                                    }
                                }
                            </script> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Store</label>
                                </div>
                                <asp:TextBox runat="server" ID="txtConnStoreId" CssClass="" Width="65px"  ReadOnly="true"  ></asp:TextBox>
                                <asp:TextBox runat="server" ID="txtConnStoreName" CssClass="txt_conn" ReadOnly="true"></asp:TextBox>
								<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypConnStore" Target="_blank">Go to Store</asp:HyperLink> 
                            </div>
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Id</label>
                                </div>
                               <asp:Image runat="server" ID="imgConnLogo" CssClass="conn_logo_connection" />
                                <asp:TextBox runat="server" ID="txtConnId" CssClass="" Width="75px"  ReadOnly="true"></asp:TextBox>
                            </div>
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Name</label>
                                </div>
							    <asp:Button CssClass="button save_button"  runat="server" ID ="btnConnUpdate" OnClick="Conn_Update_Click" Text="Update" Width="100px" Enabled="false" />
                                <asp:TextBox runat="server" ID="txtConnName" CssClass="txt_conn"  ></asp:TextBox>
                            </div>
							<div class="row form-group">
							    <div> 
                                    <label class="lbl_conn">Service</label>
                                </div>
                                <asp:Button CssClass="button save_button"  runat="server" ID ="btnConnService" OnClick="Conn_Service_Click" Text="Update" Width="100px" Enabled="false" />
                                <asp:TextBox runat="server" ID="txtConnService" CssClass="txt_conn" ></asp:TextBox>
                            </div>  
						</asp:Panel>    
						<asp:Panel runat ="server" ID="pnlAuto" Visible ="true" Enabled="true">
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Automations</label>
                                </div> 
                                <asp:DropDownList runat="server" ID="lstAutomations" CssClass="txt_conn" onchange="selectedAuto(this)"  ></asp:DropDownList>
                            </div>
                            <hr> 
                            <script type="text/javascript"> 
                                function selectedAuto(item) { 
                                    document.getElementById('imgAutoLogo').src = item.options[item.selectedIndex].getAttribute('Defaultscreenshot');
                                    document.getElementById('txtAutoName').value = item.options[item.selectedIndex].getAttribute('AutomationName');
                                    document.getElementById('txtAutoId').value = item.options[item.selectedIndex].getAttribute('value');
                                    document.getElementById('txtAutoStatus').value = item.options[item.selectedIndex].getAttribute('Status');
                                    document.getElementById('txtAutoEntered').value = item.options[item.selectedIndex].getAttribute('Entered');
                                    document.getElementById('txtAutoExited').value = item.options[item.selectedIndex].getAttribute('Exited'); 
                                    document.getElementById('txtAutoCreated').value = item.options[item.selectedIndex].getAttribute('Mdate');
                                    document.getElementById('txtAuoModifed').value = item.options[item.selectedIndex].getAttribute('Cdate');
                                    document.getElementById('chkAutoAbandonedCart').checked = "true" == item.options[item.selectedIndex].getAttribute('ChkAbandoned');
                                    document.getElementById("btnAutoSave").disabled = false;
                                    
                                    document.getElementById("txtAutoName").classList.remove("disabled_txt");
                                    document.getElementById("txtAutoId").classList.remove("disabled_txt");
                                    document.getElementById("txtAutoStatus").classList.remove("disabled_txt");
                                    document.getElementById("txtAutoEntered").classList.remove("disabled_txt");
                                    document.getElementById("txtAutoExited").classList.remove("disabled_txt");
                                    document.getElementById("txtAutoCreated").classList.remove("disabled_txt");
                                    document.getElementById("txtAuoModifed").classList.remove("disabled_txt"); 
                                     
                                }
                            </script>  
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Id</label>
                                </div>
                               <asp:Image runat="server" ID="imgAutoLogo" CssClass="conn_logo_connection" />
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoId" CssClass="txt_conn disabled_txt" Width="75px" ></asp:TextBox>
                            </div>
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Name</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoName" CssClass="txt_conn disabled_txt"  ></asp:TextBox>
                            </div> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Status</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoStatus" CssClass="txt_conn disabled_txt"  ></asp:TextBox>
                            </div> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Entered</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoEntered" CssClass="txt_conn disabled_txt"  ></asp:TextBox>
                            </div> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Exited</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoExited" CssClass="txt_conn disabled_txt"  ></asp:TextBox>
                            </div> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Created</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAutoCreated" CssClass="txt_conn disabled_txt "  ></asp:TextBox>
                            </div> 
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Modified</label>
                                </div> 
                                <asp:TextBox ReadOnly ="true" runat="server" ID="txtAuoModifed" CssClass="txt_conn disabled_txt"  ></asp:TextBox>
                            </div>  
							<div class="row form-group">
							    <div>
                                    <label class="lbl_conn">Abandoned Cart?</label>
                                </div> 
                                <asp:CheckBox runat="server" ID="chkAutoAbandonedCart" CssClass="auto_lbl_value"  ></asp:CheckBox>
                            </div>  

							<asp:Button Enabled="false" CssClass="button save_button"  runat="server" ID ="btnAutoSave" OnClick="Save_Auto_Click" Text="Save" Width="75px" CommandArgument="ftre" />   
						</asp:Panel>    
						<asp:Panel runat ="server" ID="pnlTest" Visible ="false" Enabled="true">
                            <div>
							    <asp:Button CssClass="button save_button"  runat="server" ID ="btnTesterG" OnClick="Tester_G_Click" Text="Run" Width="75px" />
                                <label class="lbl_tester">GreyLog Tester</label>
                            </div>
                            <div>
							    <asp:Button CssClass="button save_button"  runat="server" ID ="btnTesterE" OnClick="Tester_E_Click" Text="Run" Width="75px" /> 
                                <label class="lbl_tester">Error Tester</label>
                            </div>
                            <div>
							    <asp:CheckBox CssClass="" runat="server" ID ="chkErrorLogStoreFront" Text="Has Store Front" Checked="false" Width="200px" Enabled ="false" />
                            </div>
                            <div>
							    <asp:CheckBox CssClass="" runat="server" ID ="chkErrorLogLog4Net" Text="Has Log 4 Net" Checked="false" Width="200px" Enabled ="false" />
                            </div>
                            <div>
							    <asp:CheckBox CssClass="" runat="server" ID ="chkErrorLogGreyLog" Text="Has Grey Log" Checked="false" Width="200px" Enabled ="false" />
                            </div>
						</asp:Panel> 
						<asp:Panel runat ="server" ID="pnlEventTable" Visible ="false" Enabled="true">
							<asp:Table runat="server" ID="tableEventAll" Visible="true" Enabled ="true" ViewStateMode="Enabled" GridLines="Both" Width="800" BorderStyle="None"   >
								<asp:TableHeaderRow runat="server">
									<asp:TableHeaderCell runat="server" Text ="Id" >
									</asp:TableHeaderCell>
									<asp:TableHeaderCell runat="server" Text ="Event Name"  >
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="CalloutUrl" Width="500px">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="Override CalloutUrl" Width="500px">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="View">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="XML Package">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="Override XML Package">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="View">
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="Debug" >
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="Active" >
									</asp:TableHeaderCell> 
									<asp:TableHeaderCell runat="server" Text ="UpdatedOn"  >
									</asp:TableHeaderCell> 
								</asp:TableHeaderRow> 
							</asp:Table> 
						</asp:Panel>     
						<asp:Panel runat ="server" ID="pnlSite" Visible ="true" Enabled="true">
							<div class="row form-group">
								<div class="col-sm-5 literallbl">
									<label class="lbl_tester">Download Latest Site Tracking Script</label>
									<asp:Button CssClass="button save_button"  runat="server" ID ="btnSiteDownload" OnClick="Site_Download_Click" Text="Download" Width="100px" />
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptFull" Target="_blank">View Topic</asp:HyperLink>
								</div>
								<div class="col-sm-6">
									<div class="row text_area_lbl">
										<label class=""> 
											<asp:Literal id="lblScriptFull" runat="server" ></asp:Literal> 
										</label>   
									</div>  
								</div>
							</div>  
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<label class="lbl_tester">Load Script Replace Find From Appconfig</label>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control text_area" ID="txtScriptReplaceFind" runat="server" ReadOnly="true"  /> 
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptReplaceFind" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
							</div>  
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<label class="lbl_tester">Load Script Replace Script From Appconfig</label>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control text_area" ID="txtScriptReplaceScript" runat="server" ReadOnly="true"  /> 
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptReplaceScript" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
							</div>  
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<label class="lbl_tester">Load Script Replace Customer From Appconfig</label>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control text_area" ID="txtScriptReplaceCustomer" runat="server" ReadOnly="true"  /> 
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptReplaceCustomer" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
							</div>  
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<label class="lbl_tester">Load Script Replace Enable From Appconfig</label>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control text_area" ID="txtScriptReplaceEnabled" runat="server" ReadOnly="true"  /> 
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptReplaceEnabled" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
							</div>  
							<div class="row form-group">
								<div class="col-sm-3 literallbl">
									<label class="lbl_tester">Load Script Enable From Appconfig</label>
								</div>
								<div class="col-sm-6">
									<asp:TextBox CssClass="form-control text_area" ID="txtScriptEnable" runat="server" ReadOnly="true"  /> 
									<asp:HyperLink CssClass="appconfig_key_link" runat="server" ID="hypScriptEnable" Target="_blank">View AppConfig</asp:HyperLink>
								</div>
							</div>  
						</asp:Panel>   
					</div> 
				</td>
			</tr>
		</table> 
    </form>
</body>
</html>
