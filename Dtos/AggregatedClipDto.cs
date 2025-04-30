using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using Twitch.Shared.Utilities;

namespace TwitchClipMetadataAggregator.Dtos
{
public class AggregatedClipDto
    {
        [JsonPropertyName("date_group")]
        [BsonElement("date_group")]
        public required string? DateGroup { get; set; }

        [JsonPropertyName("video_id")]
        [BsonElement("video_id")]
        [BsonSerializer(typeof(NullableStructSerializer<long>))]
        public required long? VideoId { get; set; }

        [JsonPropertyName("data")]
        [BsonElement("data")]
        public required List<ClipTimingDto> Data { get; set; }

        [JsonPropertyName("duration_sum")]
        [BsonElement("duration_sum")]
        public double DurationSum { get; set; }

        [JsonPropertyName("duration_formatted")]
        [BsonElement("duration_formatted")]
        public required string? DurationFormatted { get; set; }
    }
}
