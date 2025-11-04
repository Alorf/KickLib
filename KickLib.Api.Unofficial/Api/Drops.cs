using KickLib.Api.Unofficial.Core;
using KickLib.Api.Unofficial.Interfaces;
using KickLib.Api.Unofficial.Models.Response.v1.Drops;
using KickLib.Api.Unofficial.Models.Response.v1.Videos;
using Microsoft.Extensions.Logging;

namespace KickLib.Api.Unofficial.Api
{
    public class Drops : BaseApi
    {
        private const string ApiUrlPart = "drops/";

        public Drops(IApiCaller client, ILogger logger = null)
            : base(client, logger)
        {
        }
    
        /// <summary>
        ///     Gets all campaigns.
        /// </summary>
        public Task<CampaignsResponse> GetCampaignsAsync()
        {
            var urlPart = $"{ApiUrlPart}campaigns";
            return GetAsync<CampaignsResponse>(urlPart, ApiVersion.Web);
        }
    }
}