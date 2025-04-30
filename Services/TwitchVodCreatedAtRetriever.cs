using Microsoft.Extensions.Options;
using Twitch.Shared.Dtos;
using Twitch.Shared.Services;
using TwitchClipMetadataAggregator.Configurations;

namespace TwitchClipMetadataAggregator.Services
{
    public class TwitchVodCreatedAtRetriever(IOptions<InternalApiConfig> internalApiConfig, TwitchDtoRetriever twitchDtoRetriever)
    {
        private readonly InternalApiConfig _internalApiConfig = internalApiConfig.Value;
        private readonly TwitchDtoRetriever _twitchDtoRetriever = twitchDtoRetriever;

        public async Task<VodCreatedAtDto> GetVodCreatedAtAsync(long vodId)
        {
            string internalApiUrl = $"{_internalApiConfig.VodServiceBaseUrl}/api/twitch/vod-id/{vodId}";

            var vodCreatedAtDto = await _twitchDtoRetriever.GetDtoAsync<VodCreatedAtDto>(internalApiUrl);

            return vodCreatedAtDto ?? throw new InvalidOperationException($"'Created at' value was not found for VOD ID {vodId}.");
        }
    }
}
