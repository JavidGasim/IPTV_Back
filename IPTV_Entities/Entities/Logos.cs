using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Logos
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("channel")]
        public string ChannelId { get; set; } = string.Empty;


        [JsonPropertyName("feed")]
        public string? FeedId { get; set; }

        [JsonPropertyName("in_use")]
        public bool InUse { get; set; }

        [JsonPropertyName("tags")]
        public string[] Tags { get; set; } = Array.Empty<string>();

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("format")]
        public string? Format { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonIgnore]
        public Channels? Channel { get; set; }

        [JsonIgnore]
        public Feeds? Feed { get; set; }
    }
}
