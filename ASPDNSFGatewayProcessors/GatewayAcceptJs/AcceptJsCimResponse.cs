

namespace GatewayAcceptJs
{
	public class AcceptJsCimResponse
	{
		public string PaymentProfileId { get; set; }
		public long PaymentProfileIdLong
		{
			get
			{
				if(long.TryParse(PaymentProfileId, out var parsedId))
				{
					return parsedId;
				}
				return 0; // or whatever fallback you prefer
			}
		}
		public bool Success { get; set; }
		public string AuthCode { get; set; }
		public string AuthMessage { get; set; }
		public string TransactionId { get; set; }
		public string ErrorMessage { get; set; }
		public string ErrorCode { get; set; }
		public string AvsCode { get; set; }
	}	
	
}
