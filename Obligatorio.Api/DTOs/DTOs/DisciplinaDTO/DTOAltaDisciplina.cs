using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.DisciplinaDTO
{
    public class DTOAltaDisciplina
    {                                                     
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int AnioIntegracion {  get; set; }

        public DTOAltaDisciplina() { }

        public DTOAltaDisciplina(string codigo, string nombre, int anioIntegracion)
        {
            Codigo = codigo;
            Nombre = nombre;
            AnioIntegracion = anioIntegracion;
        }
    }
}
