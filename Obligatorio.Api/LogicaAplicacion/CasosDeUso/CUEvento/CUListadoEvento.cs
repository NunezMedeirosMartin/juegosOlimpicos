using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.EventoDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUEvento
{
    public class CUListadoEvento : ICUListadoEvento
    {
        IRepositorioEvento _repoEventos;
        IRepositorioAtleta _repoAtleta;

        public CUListadoEvento(IRepositorioEvento repoEventos, IRepositorioAtleta repositorioAtleta)
        {
            _repoEventos = repoEventos;
            _repoAtleta = repositorioAtleta;
           
        }

        public List<DTOEventoSimple> ObtenerEventos(DateOnly fecha)
        {
            List<Evento> eventosDeLaFecha = _repoEventos.FindPorFecha(fecha);
            List<DTOEventoSimple> listaRetorno = MapperEvento.FromListEventoToListEventoSimple(eventosDeLaFecha);
            return listaRetorno;
        }

        public List<DTOEventoSimple> ObtenerEventosAtleta(int idAtleta)
        {
            try
            {
                List<Evento> eventosDto = _repoAtleta.GetEventosDelAtleta(idAtleta);

                List<DTOEventoSimple> retorno = MapperEvento.FromListEventoToListEventoSimple(eventosDto);

                return retorno;
            }
            catch (Exception ex)
            {
                throw;
            }

            
        }

        public List<DTOEventoApi> FiltrarEventos(int? disciplinaId,
                                            DateTime? fechaInicio,
                                            DateTime? fechaFin,
                                            string? nombreEvento,
                                            int? puntajeMin,
                                            int? puntajeMax)
        {
            
            
                if (!disciplinaId.HasValue && !fechaInicio.HasValue && !fechaFin.HasValue
           && string.IsNullOrEmpty(nombreEvento) && !puntajeMin.HasValue && !puntajeMax.HasValue)
                {
                    throw new ArgumentException("Debe proporcionar al menos un criterio de búsqueda para filtrar los eventos.");
                }
                // Obtener los eventos filtrados desde el repositorio
                List<Evento> eventos = _repoEventos.FiltrarEventos(disciplinaId, fechaInicio, fechaFin, nombreEvento, puntajeMin, puntajeMax);

                // Mapear los eventos al modelo de DTO
                List<DTOEventoApi> retorno = MapperEvento.FromListEventoToListEventoApi(eventos);

                return retorno;
            
        }

    }
}
