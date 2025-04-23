using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipOrganizer.Repositories;

namespace TwitchClipOrganizer.Controllers
{
    public class AggregatedClipController(AggregatedClipRepository aggregatedClipRepository): TwitchControllerBase
    {
        private readonly AggregatedClipRepository _aggregatedClipRepository = aggregatedClipRepository;

        [HttpGet("clips/aggregate")]
        public async Task<IActionResult> AggregateClips([FromQuery] string? startDate, [FromQuery] string? endDate)
        {
            var startResult = EnsureDateFormat(startDate);
            if (startResult.Result is BadRequestObjectResult badStartDate)
                return badStartDate;

            var endResult = EnsureDateFormat(endDate);
            if (endResult.Result is BadRequestObjectResult badEndDate)
                return badEndDate;

            DateTime? filterStart = startResult.Value;
            DateTime? filterEnd = endResult.Value;

            var result = await _aggregatedClipRepository
                .GetClipsGroupedByDateAsync(filterStart, filterEnd);

            return Ok(result);
        }

        private static ActionResult<DateTime?> EnsureDateFormat(string? date)
        {
            if (string.IsNullOrEmpty(date))
            {
                return new ActionResult<DateTime?>((DateTime?)null);
            }

            if (!DateTime.TryParseExact(date, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal,
            out var parsedDate))
            {
                return new BadRequestObjectResult("Invalid date format. Use yyyy-MM-dd.");
            }

            return parsedDate;
        }
    }
}
