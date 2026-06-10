using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.EventoDTO
{
    public class DTOAltaEvento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public int Disciplina { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin {  get; set; }
        public List<int> Atletas { get; set; }
    }
}
