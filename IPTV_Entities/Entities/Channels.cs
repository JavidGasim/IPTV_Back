using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Channels
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("alt_names")]
        public string[] AltNames { get; set; } = Array.Empty<string>();

        [JsonPropertyName("network")]
        public string? Network { get; set; }

        [JsonPropertyName("owners")]
        public string[] Owners { get; set; } = Array.Empty<string>();


        [JsonPropertyName("country")]
        public string CountryCode { get; set; } = string.Empty;

        [JsonPropertyName("categories")]
        public string[] CategoryIds { get; set; } = Array.Empty<string>();

        [JsonPropertyName("is_nsfw")]
        public bool IsNsfw { get; set; }

        [JsonPropertyName("launched")]
        public DateOnly? Launched { get; set; }

        [JsonPropertyName("closed")]
        public DateOnly? Closed { get; set; }

        [JsonPropertyName("replaced_by")]
        public string? ReplacedById { get; set; }

        [JsonPropertyName("website")]
        public string? Website { get; set; }


        [JsonIgnore]
        public Countries? Country { get; set; }

        [JsonIgnore]
        public List<Categories> Categories { get; set; } = new();

        [JsonIgnore]
        public Channels? ReplacedBy { get; set; }

        [JsonIgnore]
        public List<Feeds> Feeds { get; set; } = new();

        [JsonIgnore]
        public List<Logos> Logos { get; set; } = new();

        [JsonIgnore]
        public List<Streams> Streams { get; set; } = new();

        [JsonIgnore]
        public List<Guides> Guides { get; set; } = new();

        [JsonIgnore]
        public List<Blocklist> BlocklistEntries { get; set; } = new();
    }
}
