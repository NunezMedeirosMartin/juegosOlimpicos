using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.EventoDTO
{
    public class DTOEventoSimple
    {
        public int Id { get; set; }

        public Disciplina Disciplina { get; set; }
        public string Nombre { get; set; }
        //public List<Atleta> Atletas { get; set; }
        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public DTOEventoSimple()
        {

        }

        public DTOEventoSimple(int id, Disciplina disciplina, string nombre, DateTime fechaInicio, DateTime fechaFin/*,  List<Atleta> atletas*/)
        {
            Id = id;
            Disciplina = disciplina;
            Nombre = nombre;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            //Atletas = atletas;
        }
    }
}
