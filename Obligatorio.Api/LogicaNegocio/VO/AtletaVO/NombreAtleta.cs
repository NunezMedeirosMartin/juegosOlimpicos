using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.VO.AtletaVO
{
    [ComplexType]
    public record NombreAtleta
    {
        
       

            public string Nombre { get; set; }
            public string Apellido { get; set; }


            public NombreAtleta(string nombre, string apellido)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

                if (string.IsNullOrWhiteSpace(apellido))
                    throw new ArgumentException("El apellido no puede estar vacío.", nameof(apellido));

                Nombre = nombre;
                Apellido = apellido;
            }

            public override string ToString()
            {
                return $"{Nombre} {Apellido}";
            }
            //public void Validar()
            //{
            //    if (Valor.Length < 3)
            //    {
            //        throw NotImplementedException();
            //    }

            //}

            private Exception NotImplementedException()
            {
                throw new NotImplementedException();
            }

            public NombreAtleta()
            {

            }

           
        }
    }

