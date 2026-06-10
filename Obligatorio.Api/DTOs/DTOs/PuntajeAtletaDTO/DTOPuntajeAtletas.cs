using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.PuntajeAtletaDTO
{
    public class DTOPuntajeAtletas
    {
        public int Id { get; set; }
        public double Puntaje { get; set; }
        public Atleta Atleta { get; set; }

       

        public DTOPuntajeAtletas() { }

        public DTOPuntajeAtletas(double puntaje, Atleta atleta)
        {                           
            Puntaje = puntaje;
            Atleta = atleta;
        }
    }
}
