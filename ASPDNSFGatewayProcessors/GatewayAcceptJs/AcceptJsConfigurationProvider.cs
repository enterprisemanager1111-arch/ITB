using System;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefrontGateways.Processors
{
	public class AcceptJsConfigurationProvider
	{
		public readonly string ProductionApiLoginId;
		public readonly string SandboxApiLoginId;
		public readonly string ActiveApiLoginId;
		public readonly string ProductionTransactionKey;
		public readonly string SandboxApiTransactionKey;
		public readonly string ActiveTransactionKey;
		public readonly bool CimEnabled;
		public readonly bool CimSandboxEnabled;

		public AcceptJsConfigurationProvider()
		{
			ProductionApiLoginId = AppLogic.AppConfig("AcceptJs.Live.ApiLoginId");
			SandboxApiLoginId = AppLogic.AppConfig("AcceptJs.Test.ApiLoginId");
			ProductionTransactionKey = AppLogic.AppConfig("AcceptJs.Live.TransactionKey");
			SandboxApiTransactionKey = AppLogic.AppConfig("AcceptJs.Test.TransactionKey");
			CimEnabled = AppLogic.AppConfigBool("AcceptJs.CIM.Enabled");
			CimSandboxEnabled = AppLogic.AppConfigBool("AcceptJs.CIM.UseSandbox");

			ActiveApiLoginId = SandboxApiLoginId;
			ActiveTransactionKey = SandboxApiTransactionKey;

			if(AppLogic.AppConfigBool("UseLiveTransactions"))
			{
				ActiveApiLoginId = ProductionApiLoginId;
				ActiveTransactionKey = ProductionTransactionKey;
			}
		}

		public AcceptJsConfigurationProvider(AppConfigProvider appConfigProvider)
		{
			ProductionApiLoginId = appConfigProvider.GetAppConfigValue("AcceptJs.Live.ApiLoginId");
			SandboxApiLoginId = appConfigProvider.GetAppConfigValue("AcceptJs.Test.ApiLoginId");
			ProductionTransactionKey = appConfigProvider.GetAppConfigValue("AcceptJs.Live.TransactionKey");
			SandboxApiTransactionKey = appConfigProvider.GetAppConfigValue("AcceptJs.Test.TransactionKey");
			CimEnabled = appConfigProvider.GetAppConfigValue<bool>("AcceptJs.CIM.Enabled");
			CimSandboxEnabled = appConfigProvider.GetAppConfigValue<bool>("AcceptJs.CIM.UseSandbox");

			ActiveApiLoginId = SandboxApiLoginId;
			ActiveTransactionKey = SandboxApiTransactionKey;

			if(appConfigProvider.GetAppConfigValue<bool>("UseLiveTransactions"))
			{
				ActiveApiLoginId = ProductionApiLoginId;
				ActiveTransactionKey = ProductionTransactionKey;
			}
		}

		public Boolean IsCimEnabled
		{
			get
			{
				return AppLogic.AppConfig("PaymentGateway").ToLower() == Gateway.ro_GWACCEPTJS.ToLower()
					&& CimEnabled
					&& !String.IsNullOrEmpty(ActiveApiLoginId)
					&& !String.IsNullOrEmpty(ActiveTransactionKey);
			}
		}
	}
}
