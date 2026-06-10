using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class PuntajeAtletas
    {
        public int Id { get; set; }

        public Usuario puntuador { get; set; }
        public double Puntaje { get; set; }
        public Atleta Atleta { get; set; }

        public int EventoId { get; set; }
    }
}
