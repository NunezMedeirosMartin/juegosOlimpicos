using DTOs.DTOs.EventoDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Mappers
{
    public class MapperEvento
    {
        public static Evento FromDtoAltaEventoToEvento(DTOAltaEvento dto)
        {
            Evento ret = new Evento();
            ret.Nombre = dto.Nombre;
            ret.FechaInicio = dto.FechaInicio;
            ret.FechaFin = dto.FechaFin;
            //ret.Disciplina = dto.Disciplina;
            //ret.AtletasParticipantes = dto.Atletas;
            return ret;
        }

        public static List<DTOEventoSimple> FromListEventoToListEventoSimple(List<Evento> l)
        {
            List<DTOEventoSimple> ret = new List<DTOEventoSimple>();

            foreach (Evento e in l)
            {
                DTOEventoSimple dto = new DTOEventoSimple(e.Id,e.Disciplina, e.Nombre, e.FechaInicio, e.FechaFin/*, e.AtletasParticipantes*/);
                ret.Add(dto);
            }

            return ret;
        }


        public static List<DTOEventoApi> FromListEventoToListEventoApi(List<Evento> l)
        {
            List<DTOEventoApi> ret = new List<DTOEventoApi>();

            foreach (Evento e in l)
            {
                DateOnly fechaInicio = DateOnly.FromDateTime(e.FechaInicio);
                DateOnly fechaFin = DateOnly.FromDateTime(e.FechaFin);
                DTOEventoApi dto = new DTOEventoApi(e.Id, e.Nombre, fechaInicio, fechaFin, e.Disciplina.Id, e.Puntajes);
                ret.Add(dto);
            }

            return ret;
        }
    }
}
