using Twitch.Shared.Dtos;
using TwitchClipMetadataAggregator.Models;

namespace TwitchClipMetadataAggregator.Utilities
{
    public static class ClipMetadataMapper
    {
        public static ClipMetadataModel DtoToModel(VodSegmentDto vodSegmentDto, VodCreatedAtDto vodCreatedAtDto)
        {
            return new ClipMetadataModel
            {
                ClipId = vodSegmentDto.ClipId,
                VodId = vodSegmentDto.VideoId,
                ClipTitle = vodSegmentDto.Title,
                ClipDuration = vodSegmentDto.Duration,
                VodOffset = vodSegmentDto.VodOffset,
                VodCreatedAt = vodCreatedAtDto.CreatedAt
            };
        }
    }
}
