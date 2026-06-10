using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.AtletaDTO
{
 
        public class DTOAtletaApi
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Pais { get; set; }
            
            public DTOAtletaApi()
            {

            }

            public DTOAtletaApi(int id, string nombre, string apellido, string pais)
            {
                Id = id;
                Nombre = nombre;
                Apellido = apellido;
                Pais = pais;
 
            }
        }
    }

