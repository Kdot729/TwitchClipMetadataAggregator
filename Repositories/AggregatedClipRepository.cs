using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using Twitch.Shared.Utilities;
using TwitchClipMetadataAggregator.Dtos;
using TwitchClipMetadataAggregator.Models;

namespace TwitchClipMetadataAggregator.Repositories
{
    public class AggregatedClipRepository(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipMetadataModel> _clipsMetadataCollection = mongoClientProvider.GetTypedCollection<ClipMetadataModel>(mongoConfig.Value.CollectionName);
        private readonly string _mongoId = "_id";
        private readonly string _clipId = "clip_id";
        private readonly string _vodId = "vod_id";
        private readonly string _vodOffset = "vod_offset";
        private readonly string _clipDuration = "clip_duration";
        private readonly string _vodCreatedAt = "vod_created_at";
        private readonly string durationSum = "duration_sum";
        private readonly string _group = "date_group";
        private readonly string _projectOperator = "$project";
        private readonly string _setOperator = "$set";
        private readonly string _sortOperator = "$sort";
        private readonly string _videoId = "video_id";
        private readonly string _data = "data";

        public async Task<List<AggregatedClipDto>> GetClipsGroupedByDatePaginatedAsync(
        DateTime? startDate, DateTime? endDate, int page, int pageSize)
        {
            List<BsonDocument> stages = new();

            var matchStage = BuildDateMatchStage(startDate, endDate);
            if (matchStage != null)
                stages.Add(matchStage);

            stages.Add(BuildProjectStage());
            stages.Add(BuildInitialSortStage());
            stages.Add(BuildGroupStage());
            stages.Add(BuildCeilDurationStage());
            stages.Add(BuildFinalProjectStage());

            List<BsonDocument> countStages = new List<BsonDocument>(stages)
            {
                new BsonDocument("$count", "totalCount")
            };

            var countResult = await _clipsMetadataCollection.Aggregate<BsonDocument>(countStages).FirstOrDefaultAsync();
            int totalCount = countResult?["totalCount"].AsInt32 ?? 0;

            if (!PaginationHelper.IsValidPage(page, totalCount, pageSize))
                return [];

            int skipPage = PaginationHelper.CalculatePageSkip(page, pageSize);

            stages.Add(BuildFinalSortStage());
            stages.Add(new BsonDocument("$skip", skipPage));
            stages.Add(new BsonDocument("$limit", pageSize));

            return await _clipsMetadataCollection
                .Aggregate<AggregatedClipDto>(stages)
                .ToListAsync();
        }

        private BsonDocument? BuildDateMatchStage(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue && !endDate.HasValue)
                return null;

            BsonDocument range = new BsonDocument();

            if (startDate.HasValue)
                range.Add("$gte", new BsonDateTime(startDate.Value));

            if (endDate.HasValue)
                range.Add("$lte", new BsonDateTime(endDate.Value));

            return new BsonDocument("$match",
                new BsonDocument(_vodCreatedAt, range));
        }

        private BsonDocument BuildProjectStage() =>
        new BsonDocument(_projectOperator, new BsonDocument
        {
            { _mongoId, 0 },
            { _clipId, 1 },
            { _vodId, 1 },
            { _vodOffset, 1 },
            { _clipDuration, 1 },
            { _vodCreatedAt, 1 }
        });

        private BsonDocument BuildInitialSortStage() =>
        new BsonDocument(_sortOperator, new BsonDocument
        {
            { _vodCreatedAt, 1 },
            { _vodOffset, 1 }
        });

        private BsonDocument BuildGroupStage() =>
        new BsonDocument("$group", new BsonDocument
        {
            { _mongoId, new BsonDocument("$dateToString", new BsonDocument
                {
                    { "format", "%Y-%m-%d" },
                    { "date", $"${_vodCreatedAt}" }
                })
            },
            { _videoId, new BsonDocument("$first", $"${_vodId}") },
            { _data, new BsonDocument("$push", new BsonDocument
                {
                    { _clipId, $"${_clipId}" },
                    { _vodOffset, $"${_vodOffset}" }
                })
            },
            { durationSum, new BsonDocument("$sum", $"${_clipDuration}") }
        });

        private BsonDocument BuildCeilDurationStage() =>
        new BsonDocument(_setOperator, new BsonDocument
        {
            { durationSum, new BsonDocument("$ceil", $"${durationSum}") }
        });

        private BsonDocument BuildFinalProjectStage() =>
        new BsonDocument(_projectOperator, new BsonDocument
        {
            { _mongoId, 0 },
            { _group, $"${_mongoId}" },
            { _videoId, 1 },
            { _data, 1 },
            { durationSum, 1 },
            { "duration_formatted", BuildDurationFormattedExpression() }
        });

        /// Build the $let expression that formats total seconds into H:MM:SS or M:SS
        private BsonDocument BuildDurationFormattedExpression()
        {
            return new BsonDocument("$let", new BsonDocument
            {
                { "vars", BuildDurationVars() },
                { "in", BuildDurationInCondition() }
            });
        }

        /// Compute the helper vars: seconds, hours, minutes, secs.
        private BsonDocument BuildDurationVars()
        {
            return new BsonDocument
            {
                { "seconds", $"${durationSum}" },
                { "hours", new BsonDocument("$floor", new BsonDocument("$divide", new BsonArray { $"${durationSum}", 3600 })) },
                { "minutes", new BsonDocument("$mod", new BsonArray
                    {
                        new BsonDocument("$floor", new BsonDocument("$divide", new BsonArray { $"${durationSum}", 60 })),
                        60
                    })
                },
                { "secs", new BsonDocument("$mod", new BsonArray { $"${durationSum}", 60 }) }
            };
        }

        /// Choose between H:MM:SS (when hours > 0) or M:SS format.
        /// Pad minutes and seconds with leading zero when needed.
        private BsonDocument BuildDurationInCondition()
        {
            // condition: hours > 0
            var hasHours = new BsonDocument("$gt", new BsonArray { "$$hours", 0 });

            // build H:MM:SS
            var hhmmss = new BsonDocument("$concat", new BsonArray
            {
                new BsonDocument("$toString", "$$hours"), ":",
                BuildPaddedField("minutes"),
                ":",
                BuildPaddedField("secs")
            });

            // build M:SS
            var mmss = new BsonDocument("$concat", new BsonArray
            {
                new BsonDocument("$toString", "$$minutes"), ":",
                BuildPaddedField("secs")
            });

            return new BsonDocument("$cond", new BsonArray { hasHours, hhmmss, mmss });
        }

        /// Return a $cond that pads $$field to two digits if < 10.
        private BsonDocument BuildPaddedField(string field)
        {
            return new BsonDocument("$cond", new BsonArray
            {
                new BsonDocument("$lt", new BsonArray { $"$${field}", 10 }),
                new BsonDocument("$concat", new BsonArray { "0", new BsonDocument("$toString", $"$${field}") }),
                new BsonDocument("$toString", $"$${field}")
            });
        }

        private BsonDocument BuildFinalSortStage() =>
            new BsonDocument(_sortOperator, new BsonDocument
            {
                { _group, 1 }
            });
    }
}
