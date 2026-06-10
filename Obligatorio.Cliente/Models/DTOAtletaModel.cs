using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class DTOAtletaModel
    {
        [JsonPropertyName("id")]
        public int id { get; set; }

        [JsonPropertyName("nombre")]
        public string nombre { get; set; }

        [JsonPropertyName("apellido")]
        public string apellido { get; set; }

        [JsonPropertyName("pais")]
        public string pais { get; set; }
    }
}
