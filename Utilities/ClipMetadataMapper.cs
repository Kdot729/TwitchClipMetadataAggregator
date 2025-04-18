using Twitch.Shared.Dtos;
using TwitchClipOrganizer.Models;

namespace TwitchClipOrganizer.Utilities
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
