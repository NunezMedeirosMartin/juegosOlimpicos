using DTOs.DTOs.EventoDTO;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.WebAPI.Filtros;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Obligatorio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {

        private static ICUListadoEvento _CUListadoEvento;


        public EventoController(ICUListadoEvento cUListadoEvento)
        {
            _CUListadoEvento = cUListadoEvento;
        }


        // POST api/<EventoController>
        [HttpGet]
        public IActionResult Get(int idAtleta)
        {
            try
            {
                // Validar si el idAtleta es válido
                if (idAtleta <= 0)
                {
                    return BadRequest("El id del atleta debe ser mayor a cero.");
                }

                List<DTOEventoSimple> le = _CUListadoEvento.ObtenerEventosAtleta(idAtleta);

                // Validar si no se encontraron eventos
                if (le == null || le.Count == 0)
                {
                    return NotFound("No se encontraron eventos para el atleta especificado.");
                }

                return Ok(le);
            }                                                                                   
            catch (Exception ex)
            {
                // Retornar un error genérico con un código de estado 500
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }


        [HttpGet("filtrar")]
        
        public IActionResult FiltrarEventos([FromQuery] int? disciplinaId,
                                    [FromQuery] DateTime? fechaInicio,
                                    [FromQuery] DateTime? fechaFin,
                                    [FromQuery] string? nombreEvento,
                                    [FromQuery] int? puntajeMin,
                                    [FromQuery] int? puntajeMax)
        {
            try
            {
                // Validar fechas
                if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value > fechaFin.Value)
                {
                    return BadRequest("La fecha de inicio no puede ser mayor que la fecha de fin.");
                }

                // Llamar al servicio para filtrar eventos
                var eventos = _CUListadoEvento.FiltrarEventos(disciplinaId, fechaInicio, fechaFin, nombreEvento, puntajeMin, puntajeMax);

                if (eventos == null || eventos.Count() == 0)
                {
                    return NotFound("No se encontraron eventos con los criterios especificados.");
                }

                return Ok(eventos);
            }
            catch (ArgumentException ex)
            {
                return BadRequest("Debe proporcionar al menos un dato.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }


        // PUT api/<EventoController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<EventoController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }



    }
}
