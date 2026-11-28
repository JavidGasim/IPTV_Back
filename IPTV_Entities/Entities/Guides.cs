using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Guides
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("channel")]
        public string? ChannelId { get; set; }

        [JsonPropertyName("feed")]
        public string? FeedId { get; set; }

        [JsonPropertyName("site")]
        public string Site { get; set; } = string.Empty;

        [JsonPropertyName("site_id")]
        public string SiteId { get; set; } = string.Empty;

        [JsonPropertyName("site_name")]
        public string SiteName { get; set; } = string.Empty;

        [JsonPropertyName("lang")]
        public string Lang { get; set; } = string.Empty;

        [JsonPropertyName("sources")]
        public List<GuideSource> Sources { get; set; } = new();

        [JsonIgnore]
        public Channels? Channel { get; set; }

        [JsonIgnore]
        public Feeds? Feed { get; set; }
    }
}
