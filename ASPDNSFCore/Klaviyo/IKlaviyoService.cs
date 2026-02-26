// --------------------------------------------------------------------------------
// Klaviyo service interface. All timestamps are ISO-8601 UTC.
// Private API key is read from config only (never exposed to browser).
// --------------------------------------------------------------------------------
namespace AspDotNetStorefrontCore.Klaviyo
{
	public interface IKlaviyoService
	{
		bool TrackEvent(TrackEventRequest request);
		
		bool IdentifyProfile(IdentifyProfileRequest request);
	}
}
