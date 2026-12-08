using MHWApp.Client.Provider.NewProviders;
using System.Net;

namespace MHWApp.Client.Utils
{
    public static class ProviderUtils
    {
        public static void LogUnexpectedResponse(HttpStatusCode statusCode, ILogger logger)
        {
            logger.LogWarning(
                "Unexpected HTTP Response: {StatusCode}",
                statusCode);
        }
    }
}
