//using System;
//using System.Collections.Generic;
//using System.Text;
using System.Text.Json.Serialization;

namespace IdeaCenterExamPrep2026.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("ideaId")]
        public string? IdeaId { get; set; }
    }
}
