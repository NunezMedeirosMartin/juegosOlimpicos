using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class AtletaResponse
    {
        [JsonPropertyName("$values")]
        public List<DTOAtletaModel> Atletas { get; set; }
    }
}
