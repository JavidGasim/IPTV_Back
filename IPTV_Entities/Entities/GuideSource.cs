using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class GuideSource
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("host")]
        public string? Host { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("format")]
        public string? Format { get; set; }
    }
}
