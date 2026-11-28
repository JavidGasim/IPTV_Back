using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Timezones
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("utc_offset")]
        public string UtcOffset { get; set; } = string.Empty;

        [JsonPropertyName("countries")]
        public string[] CountryCodes { get; set; } = Array.Empty<string>();

        [JsonIgnore]
        public List<Countries> Countries { get; set; } = new();

        [JsonIgnore]
        public List<Feeds> Feeds { get; set; } = new();
    }
}
