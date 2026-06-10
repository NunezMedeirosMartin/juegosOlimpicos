using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class DisciplinaModel
    {
   
        public int id { get; set; }

        public string codigo { get; set; }
        public string nombre { get; set; }
        public int anioIntegracion { get; set; }

    }
}
