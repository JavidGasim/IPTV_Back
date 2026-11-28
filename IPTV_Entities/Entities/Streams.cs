using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Streams
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("channel")]
        public string? ChannelId { get; set; }

        [JsonPropertyName("feed")]
        public string? FeedId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("referrer")]
        public string? Referrer { get; set; }

        [JsonPropertyName("user_agent")]
        public string? UserAgent { get; set; }

        [JsonPropertyName("quality")]
        public string? Quality { get; set; }

        [JsonPropertyName("labels")]
        public string[] Labels { get; set; } = Array.Empty<string>();

        [JsonIgnore]
        public Channels? Channel { get; set; }

        [JsonIgnore]
        public Feeds? Feed { get; set; }
    }
}
