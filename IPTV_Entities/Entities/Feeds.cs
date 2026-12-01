using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Feeds
    {
        [JsonPropertyName("channel")]
        public string ChannelId { get; set; } = string.Empty;

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("alt_names")]
        public string[] AltNames { get; set; } = Array.Empty<string>();

        [JsonPropertyName("is_main")]
        public bool IsMain { get; set; }

        [JsonPropertyName("broadcast_area")]
        public string[] BroadcastArea { get; set; } = Array.Empty<string>();

        [JsonPropertyName("timezones")]
        public string[] TimezoneIds { get; set; } = Array.Empty<string>();

        [JsonPropertyName("languages")]
        public string[] LanguageCodes { get; set; } = Array.Empty<string>();

        [JsonPropertyName("format")]
        public string? Format { get; set; }

        [JsonIgnore]
        public Channels? Channel { get; set; }

        [JsonIgnore]
        public List<Timezones> Timezones { get; set; } = new();

        [JsonIgnore]
        public List<Languages> Languages { get; set; } = new();

        [JsonIgnore] public List<Regions> BroadcastRegions { get; set; } = new();
        [JsonIgnore]
        public List<Countries> BroadcastCountries { get; set; } = new();

        [JsonIgnore]
        public List<Subdivisions> BroadcastSubdivisions { get; set; } = new();

        [JsonIgnore]
        public List<Cities> BroadcastCities { get; set; } = new();

        [JsonIgnore]
        public List<Logos> Logos { get; set; } = new();

        [JsonIgnore]
        public List<Streams> Streams { get; set; } = new();

        [JsonIgnore]
        public List<Guides> Guides { get; set; } = new();
    }
}
