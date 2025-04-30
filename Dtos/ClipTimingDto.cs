using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using Twitch.Shared.Utilities;

namespace TwitchClipMetadataAggregator.Dtos
{
    public class ClipTimingDto
    {
        [JsonPropertyName("clip_id")]
        [BsonElement("clip_id")]
        public required string ClipId { get; set; }

        [JsonPropertyName("vod_offset")]
        [BsonElement("vod_offset")]
        [BsonSerializer(typeof(NullableStructSerializer<int>))]
        public required int? VodOffset { get; set; }
    }
}
