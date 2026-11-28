using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Subdivisions
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string CountryCode { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("parent")]
        public string? ParentCode { get; set; }

        [JsonIgnore]
        public Countries? Country { get; set; }

        [JsonIgnore]
        public Subdivisions? Parent { get; set; }

        [JsonIgnore]
        public List<Subdivisions> Children { get; set; } = new();

        [JsonIgnore]
        public List<Cities> Cities { get; set; } = new();
    }
}
