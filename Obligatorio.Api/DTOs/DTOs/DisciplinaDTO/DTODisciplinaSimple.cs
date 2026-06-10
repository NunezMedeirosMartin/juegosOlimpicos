using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.DisciplinaDTO
{
    public class DTODisciplinaSimple
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int AnioIntegracion { get; set; }

        public DTODisciplinaSimple() { }

        public DTODisciplinaSimple(int id, string codigo, string nombre, int anioIntegracion)
        {
            this.Id = id;
            this.Codigo = codigo;
            this.Nombre = nombre;
            this.AnioIntegracion = anioIntegracion;
        }
    }
}
