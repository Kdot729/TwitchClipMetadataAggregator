using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipOrganizer.Services.TwitchClipOrganizer.Services;

namespace TwitchClipOrganizer.Controllers
{
    public class ClipMetadataController(ClipMetadataService clipMetadataService): TwitchControllerBase
    {
        private readonly ClipMetadataService _clipMetadataService = clipMetadataService;

        [HttpGet("clip-metadata/broadcaster-name/{broadcasterName}")]
        public async Task<IActionResult> GetClipMetadataWithBroadcasterName(string broadcasterName)
        {
            bool? result = await _clipMetadataService.InsertClipMetadataForBroadcasterAsync(broadcasterName);

            return result switch
            {
                null => NotFound(),
                true => Ok("Clip's metadata successfully inserted."),
                false => Ok("Clip's metadata were already present.")
            };
        }
    }
}
