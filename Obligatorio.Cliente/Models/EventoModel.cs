namespace WebApp.Models
{
    public class EventoModel
    {
        public int id { get; set; }

        public DisciplinaModel disciplina { get; set; }
        public string nombre { get; set; }
        //public List<Atleta> Atletas { get; set; }
        public DateTime fechaInicio { get; set; }

        public DateTime fechaFin { get; set; }


    }
}
