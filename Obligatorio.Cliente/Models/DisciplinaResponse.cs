using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class DisciplinaResponse
    {
        [JsonPropertyName("$id")]
        public string Id { get; set; }

        [JsonPropertyName("$values")]
        public List<DisciplinaModel> Values { get; set; }
    }
}
