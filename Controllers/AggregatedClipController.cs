using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipMetadataAggregator.Dtos;
using TwitchClipMetadataAggregator.Repositories;

namespace TwitchClipMetadataAggregator.Controllers
{
    public class AggregatedClipController(AggregatedClipRepository aggregatedClipRepository): TwitchControllerBase
    {
        private readonly AggregatedClipRepository _aggregatedClipRepository = aggregatedClipRepository;

        [HttpGet("clips/aggregate")]
        public async Task<IActionResult> AggregateClipsPaginated(
        [FromQuery] string? startDate, [FromQuery] string? endDate,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var startResult = EnsureDateFormat(startDate);
            if (startResult.Result is BadRequestObjectResult badStart)
                return badStart;

            var endResult = EnsureDateFormat(endDate);
            if (endResult.Result is BadRequestObjectResult badEnd)
                return badEnd;

            List<AggregatedClipDto> results = await _aggregatedClipRepository
                .GetClipsGroupedByDatePaginatedAsync(startResult.Value, endResult.Value, page, pageSize);

            if (results.Count == 0)
                return NotFound("No clips found for the specified date range and page.");

            return Ok(results);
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
