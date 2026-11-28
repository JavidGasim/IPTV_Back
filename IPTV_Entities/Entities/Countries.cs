using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Countries
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("languages")]
        public string[] LanguageCodes { get; set; } = Array.Empty<string>();

        [JsonPropertyName("flag")]
        public string? Flag { get; set; }

        [JsonIgnore]
        public List<Languages> Languages { get; set; } = new();

        [JsonIgnore]
        public List<Subdivisions> Subdivisions { get; set; } = new();

        [JsonIgnore]
        public List<Cities> Cities { get; set; } = new();

        [JsonIgnore]
        public List<Channels> Channels { get; set; } = new();

        [JsonIgnore]
        public List<Regions> Regions { get; set; } = new();

        [JsonIgnore]
        public List<Timezones> Timezones { get; set; } = new();
    }
}
