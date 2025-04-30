using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using Twitch.Shared.Utilities.TypeConverter;

namespace TwitchClipMetadataAggregator.Models
{
    public class ClipMetadataModel
    {
        [BsonElement("clip_id")]
        public required string ClipId { get; set; }

        [JsonConverter(typeof(StringToNullableLongConverter))]
        [BsonElement("vod_id")]
        public long? VodId { get; set; }

        [BsonElement("clip_title")]
        public required string ClipTitle { get; set; }

        [BsonElement("clip_duration")]
        public required double ClipDuration { get; set; }

        [JsonConverter(typeof(StringToNullableIntConverter))]
        [BsonElement("vod_offset")]
        public int? VodOffset { get; set; }

        [BsonElement("vod_created_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? VodCreatedAt { get; set; }
    }
}
