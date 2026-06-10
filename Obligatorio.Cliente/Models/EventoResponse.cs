using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class EventoResponse
    {
    
            // Usamos JsonPropertyName para personalizar los nombres de las propiedades en el JSON
            [JsonPropertyName("$id")]
            public string Id { get; set; } 

            [JsonPropertyName("$values")]
            public List<EventoModel> Values { get; set; }  // Aquí está la lista de eventos
       
    }
}