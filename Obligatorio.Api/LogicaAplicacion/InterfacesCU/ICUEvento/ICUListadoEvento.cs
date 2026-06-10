using DTOs.DTOs.EventoDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LogicaAplicacion.InterfacesCU.ICUEvento
{
    public interface ICUListadoEvento
    {
        List<DTOEventoSimple> ObtenerEventos(DateOnly fecha);

        List<DTOEventoSimple> ObtenerEventosAtleta(int idAtleta);

        List<DTOEventoApi> FiltrarEventos(int? disciplinaId,
                                            DateTime? fechaInicio,
                                            DateTime? fechaFin,
                                            string? nombreEvento,
                                            int? puntajeMin,
                                            int? puntajeMax);
    }
}
