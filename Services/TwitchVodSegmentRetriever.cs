using System.Net;
using Microsoft.Extensions.Options;
using Twitch.Shared.Dtos;
using Twitch.Shared.Services;
using TwitchClipMetadataAggregator.Configurations;

namespace TwitchClipMetadataAggregator.Services
{
    public class TwitchVodSegmentRetriever(IOptions<InternalApiConfig> internalApiConfig, TwitchDtoRetriever twitchDtoRetriever)
    {
        private readonly InternalApiConfig _internalApiConfig = internalApiConfig.Value;
        private readonly TwitchDtoRetriever _twitchDtoRetriever = twitchDtoRetriever;

        public async Task<List<VodSegmentDto>> GetVodSegmentsAsync(string broadcasterName)
        {
            var allSegments = new List<VodSegmentDto>();
            int page = 1;

            while (true)
            {
                string url = $"{_internalApiConfig.ClipServiceBaseUrl}/api/twitch/vod-segments"
                        + $"?broadcasterName={WebUtility.UrlEncode(broadcasterName)}"
                        + $"&page={page}";

                List<VodSegmentDto> pageSegments = await _twitchDtoRetriever.GetDtoAsync<List<VodSegmentDto>>(url);

                if (pageSegments == null || pageSegments.Count == 0)
                    break;

                allSegments.AddRange(pageSegments);
                page++;
            }

            return allSegments;
        }
    }
}
