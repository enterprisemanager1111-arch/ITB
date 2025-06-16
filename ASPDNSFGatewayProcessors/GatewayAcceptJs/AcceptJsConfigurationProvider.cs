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

		public AcceptJsConfigurationProvider(AppConfigProvider appConfigProvider)
		{
			ProductionApiLoginId = appConfigProvider.GetAppConfigValue("AcceptJs.Live.ApiLoginId");
			SandboxApiLoginId = appConfigProvider.GetAppConfigValue("AcceptJs.Test.ApiLoginId");
			ProductionTransactionKey = appConfigProvider.GetAppConfigValue("AcceptJs.Live.TransactionKey");
			SandboxApiTransactionKey = appConfigProvider.GetAppConfigValue("AcceptJs.Test.TransactionKey");
			CimEnabled = appConfigProvider.GetAppConfigValue<bool>("AcceptJs.CIM.Enabled");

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
