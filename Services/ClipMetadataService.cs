using Twitch.Shared.Dtos;
using Twitch.Shared.Services;
using TwitchClipMetadataAggregator.Models;
using TwitchClipMetadataAggregator.Repositories;
using TwitchClipMetadataAggregator.Utilities;

namespace TwitchClipMetadataAggregator.Services
{
    public class ClipMetadataService(TwitchVodSegmentRetriever vodSegmentRetriever, TwitchVodCreatedAtRetriever vodCreatedAtRetriever,
    ClipMetadataInsertion clipMetadataInsertion)
    {
        public async Task<bool?> InsertClipMetadataForBroadcasterAsync(string broadcasterName)
        {
            List<VodSegmentDto> vodSegmentDtos = await vodSegmentRetriever.GetVodSegmentsAsync(broadcasterName);

            if (vodSegmentDtos == null)
                return null;

            bool anyInserted = false;

            foreach (VodSegmentDto vodSegment in vodSegmentDtos)
            {
                VodCreatedAtDto createdAtDto = vodSegment.VideoId.HasValue
                    ? await vodCreatedAtRetriever.GetVodCreatedAtAsync(vodSegment.VideoId.Value)
                    : new VodCreatedAtDto { CreatedAt = null };

                if (createdAtDto == null)
                    return null;

                ClipMetadataModel model = ClipMetadataMapper.DtoToModel(vodSegment, createdAtDto);

                if (await clipMetadataInsertion.InsertClipMetadataAsync(model))
                    anyInserted = true;
            }

            return anyInserted;
        }
    }
}
