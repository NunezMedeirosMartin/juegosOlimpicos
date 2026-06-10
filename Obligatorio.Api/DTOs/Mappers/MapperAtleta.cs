using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Mappers
{
    public class MapperAtleta
    {
        public static List<DTOAtletaSimple> FromListAtletaToListAtletaSimple(List<Atleta> l)
        {
            List<DTOAtletaSimple> ret = new List<DTOAtletaSimple>();

            foreach (Atleta a in l)
            {
               
                DTOAtletaSimple dto = new DTOAtletaSimple(a.Id, a.NombreCompleto.Nombre, a.NombreCompleto.Apellido, a.Pais ,  a.Disciplinas, a.EventosDelAtleta);
                ret.Add(dto);
            }

            return ret;
        }

        public static List<DTOAtletaBasico> FromListAtletaToListAtletaBasico(List<Atleta> l)
        {
            List<DTOAtletaBasico> ret = new List<DTOAtletaBasico>();

            foreach (Atleta a in l)
            {

                DTOAtletaBasico dto = new DTOAtletaBasico(a.Id, a.NombreCompleto.Nombre, a.NombreCompleto.Apellido);
                ret.Add(dto);
            }

            return ret;
        }

        public static List<DTOAtletaApi> FromListAtletaToListAtletaApi(List<Atleta> l)
        {
            List<DTOAtletaApi> ret = new List<DTOAtletaApi>();

            foreach (Atleta a in l)
            {

                DTOAtletaApi dto = new DTOAtletaApi(a.Id, a.NombreCompleto.Nombre, a.NombreCompleto.Apellido, a.Pais.Nombre);
                ret.Add(dto);
            }

            return ret;
        }

    }
}
