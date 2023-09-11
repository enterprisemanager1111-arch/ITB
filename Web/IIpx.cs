// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT.
// --------------------------------------------------------------------------------
using AspDotNetStorefront.Models;
using HVRX.Models;
using System.Collections.Generic;
using System.ServiceModel;

namespace AspDotNetStorefront
{
	[ServiceContract(
		Namespace = "http://www.aspdotnetstorefront.com/",
		SessionMode = SessionMode.Allowed)]
	public interface IIpx
	{
		[OperationContract(
			Action = "http://www.aspdotnetstorefront.com/DoItUsernamePwd",
			ReplyAction = "http://www.aspdotnetstorefront.com/DoItUsernamePwd")]
		string DoItUsernamePwd(string AuthenticationEMail, string AuthenticationPassword, string XmlInputRequestString);

		[OperationContract(
			Action = "http://www.aspdotnetstorefront.com/DoIt",
			ReplyAction = "http://www.aspdotnetstorefront.com/DoIt")]
		string DoIt(string AuthenticationEMail, string AuthenticationPassword, string XmlInputRequestString);

        [OperationContract(
            Action = "http://localhost:1234/GetRemainderEmailList",
            ReplyAction = "http://localhost:1234/GetRemainderEmailList")]
        List<ReminderEmail> GetRemainderEmailList();


        [OperationContract(
            Action = "http://localhost:1234/GetValue",
            ReplyAction = "http://localhost:1234/GetValue")]
        string GetValue();


        [OperationContract(
            Action = "http://localhost:1234/ProcessAllRecurringOrder",
            ReplyAction = "http://localhost:1234/ProcessAllRecurringOrder")]
        string ProcessAllRecurringOrder();

        [OperationContract(
            Action = "http://localhost:1234/ConsumeGTIN",
            ReplyAction = "http://localhost:1234/ConsumeGTIN")]
        FeedConsumerResponse ConsumeGTIN(string apiKey, List<FeedConsumerGTINItem> items);
    }
}
