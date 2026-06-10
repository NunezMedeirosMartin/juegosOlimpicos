using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DTOs.DTOs.AtletaDTO
{
    public class DTOAtletaBasico
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }

        public DTOAtletaBasico()
        {

        }

        public DTOAtletaBasico(int id, string apellido, string nombre)
        {
            Id = id;
            Apellido = apellido;
            Nombre = nombre;
        }
    }

   
}
