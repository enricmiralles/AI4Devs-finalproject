using System.Text.Json.Serialization;

namespace IrregularVerbs.DTO.MSGraph
{
    public class TokenResponseDTO
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
    }
}
