using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IPTV_Entities.Entities
{
    public class Cities
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("country")] 
        public string CountryCode { get; set; } = string.Empty;
        
        [JsonPropertyName("subdivision")] 
        public string? SubdivisionCode { get; set; }
        
        [JsonPropertyName("name")] 
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;
        
        [JsonPropertyName("wikidata_id")]
        public string? WikidataId { get; set; }

        [JsonIgnore]
        public Countries? Country { get; set; }
        
        [JsonIgnore] 
        public Subdivisions? Subdivision { get; set; }
    }
}
