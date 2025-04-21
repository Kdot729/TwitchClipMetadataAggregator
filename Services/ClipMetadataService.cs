using Twitch.Shared.Dtos;
using TwitchClipOrganizer.Models;
using TwitchClipOrganizer.Repositories;
using TwitchClipOrganizer.Utilities;

namespace TwitchClipOrganizer.Services
{
    namespace TwitchClipOrganizer.Services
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
}
