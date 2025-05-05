using System.Collections.Concurrent;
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
            List<VodSegmentDto>? vodSegmentDtos = await vodSegmentRetriever.GetVodSegmentsAsync(broadcasterName);

            if (vodSegmentDtos is null)
                return null;

            ConcurrentBag<bool> insertResults = new ConcurrentBag<bool>();
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            int errorFlag = 0;

            try
            {
                await Parallel.ForEachAsync(vodSegmentDtos, cancellationTokenSource.Token, async (vodSegment, token) =>
                    {
                        VodCreatedAtDto? vodCreatedAtDto = vodSegment.VideoId.HasValue
                            ? await vodCreatedAtRetriever.GetVodCreatedAtAsync(vodSegment.VideoId.Value).ConfigureAwait(false)
                            : new VodCreatedAtDto { CreatedAt = null };

                        if (vodCreatedAtDto is null)
                        {
                            Interlocked.Exchange(ref errorFlag, 1);
                            cancellationTokenSource.Cancel();
                            return;
                        }

                        ClipMetadataModel clipMetadataModel = ClipMetadataMapper.DtoToModel(vodSegment, vodCreatedAtDto);

                        if (await clipMetadataInsertion.InsertClipMetadataAsync(clipMetadataModel).ConfigureAwait(false))
                        {
                            insertResults.Add(true);
                        }
                    }
                );
            }
            catch (OperationCanceledException) when (errorFlag == 1)
            {

            }

            if (errorFlag == 1)
                return null;

            bool anyInsertSucceeded = false;

            if (insertResults != null)
            {
                anyInsertSucceeded = true;
            }

            return anyInsertSucceeded;
        }
    }
}
