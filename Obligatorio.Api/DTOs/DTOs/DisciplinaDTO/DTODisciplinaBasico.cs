using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.DisciplinaDTO
{
    public class DTODisciplinaBasico
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public DTODisciplinaBasico()
        {

        }

        public DTODisciplinaBasico(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }
}
