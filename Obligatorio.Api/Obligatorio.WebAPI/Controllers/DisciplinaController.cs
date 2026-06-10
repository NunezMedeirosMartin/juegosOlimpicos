using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.EventoDTO;
using LogicaAplicacion.CasosDeUso.CUDisciplina;
using LogicaAplicacion.CasosDeUso.CUUsuario;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.NewFolder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.WebAPI.Filtros;
using System.Security.Claims;

namespace Obligatorio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisciplinaController : Controller
    {
        private ICUListadoAtleta _CUListadoAtleta;
        private ICUObtenerDisciplina _CUObtenerDisciplina;
        private ICUListadoDisciplina _CUListadoDisciplina;
        private ICUAltaDisciplina _CUAltaDisciplina;
        private ICUEditarDisciplina _CUEditarDisciplina;
        private ICUEliminarDisciplina _CUEliminarDisciplina;
        

        public DisciplinaController(ICUListadoAtleta cUListadoAtleta, ICUObtenerDisciplina cUObtenerDisciplina, ICUListadoDisciplina cUListadoDisciplina, ICUAltaDisciplina cUAltaDisciplina, ICUEditarDisciplina cUEditarDisciplina, ICUEliminarDisciplina cUEliminarDisciplina)
        {
            _CUListadoAtleta = cUListadoAtleta;
            _CUObtenerDisciplina = cUObtenerDisciplina;
            _CUListadoDisciplina = cUListadoDisciplina;
            _CUAltaDisciplina = cUAltaDisciplina;
            _CUEditarDisciplina = cUEditarDisciplina;
            _CUEliminarDisciplina = cUEliminarDisciplina;
            
        }


        [HttpGet("atletas/{DisciplinaId}")]
        public IActionResult Get(int DisciplinaId)
        {
            try
            {
                if (DisciplinaId <= 0)
                {
                    return BadRequest("El id de disciplina debe ser mayor a cero.");
                }

                List<DTOAtletaApi> la = _CUListadoAtleta.ObtenerAtletasDadaDisciplina(DisciplinaId);

                
                if (la == null || la.Count == 0)
                {
                    return NotFound("No se encontraron atletas para la disciplina especificada.");
                }

                return Ok(la);
            }
            catch (DisciplinaNotFoundException ex)
            {
               
                return NotFound(ex.Message);
            }
            catch (NoAtletasAssignedException ex)
            {
               
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
             
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }


        ////////////////////////////////////////////////////
        ///


        [HttpGet("{id}")]
        [Authorize]
        [DigitAuthorize]
        public IActionResult GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El ID de la disciplina debe ser mayor a cero.");
                }

                DTOAltaDisciplina disciplina = _CUObtenerDisciplina.ObtenerDisciplinaPorId(id);

                if (disciplina == null)
                {
                    return NotFound("No se encontró la disciplina con el ID especificado.");
                }

                return Ok(disciplina);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }

        // get: api/disciplinas/nombre/{nombre} - obtener disciplina por nombre
        [HttpGet("nombre/{nombre}")]
        [DigitAuthorize]
        [Authorize]
        
        public IActionResult GetByName(string nombre)
        {
            try
            {
                if (string.IsNullOrEmpty(nombre))
                {
                    return BadRequest("El nombre de la disciplina no puede estar vacío.");
                }

                var disciplina = _CUObtenerDisciplina.ObtenerDisciplinaPorNombre(nombre);
    
            if (disciplina == null)
                {
                    return NotFound("No se encontró la disciplina con el nombre especificado.");
                }

                return Ok(disciplina);
            }
            catch (DisciplinaNotFoundException ex)
            {

                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }


        // GET: api/disciplinas - Obtener todas las disciplinas
        [HttpGet]
        [Authorize]
        [DigitAuthorize]
        public IActionResult GetAll()
        {
            try
            {
                
                List<DTODisciplinaSimple> disciplinas = _CUListadoDisciplina.ObtenerDisciplinas();

                if (disciplinas == null || !disciplinas.Any())
                {
                    return NotFound("No se encontraron disciplinas.");
                }

                return Ok(disciplinas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }

        // POST: api/disciplinas - Agregar nueva disciplina
        [HttpPost]
        [Authorize]
        [DigitAuthorize]
        public IActionResult Add([FromBody] DTOAltaDisciplina nuevaDisciplina)
        {
            try
            {
                if (nuevaDisciplina == null || string.IsNullOrEmpty(nuevaDisciplina.Nombre))
                {
                    return BadRequest("La disciplina debe tener un nombre válido.");
                }

                string email = EmailUser();
                string rol = RolUser();

                _CUAltaDisciplina.AltaDisciplinaApi(nuevaDisciplina, email);   

                return Ok("Disciplina creada correctamente.");                      

                
            }
            catch (CodigoYaExiste ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DisciplinaYaExiste ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }

        private string EmailUser()
        {
            string email = null;

            var claimsIdentity = User.Identity as ClaimsIdentity;

            if (claimsIdentity != null)
            {
                var emailClaim = claimsIdentity.Claims
                    .FirstOrDefault(claim => claim.Type == ClaimTypes.Email);

                email = emailClaim.Value;
            }

            return email;

        }

        private string RolUser()
        {

            string rol = null;

            var claimsIdentity = User.Identity as ClaimsIdentity;

            if(claimsIdentity == null )
            {
                var roleClaim = claimsIdentity.Claims
                    .FirstOrDefault(claim => claim.Type == ClaimTypes.Role);

                rol = roleClaim.Value;
            }

            return rol;
            
        }



        // PUT: api/disciplinas/{id} - Modificar disciplina
        [HttpPut("{id}")]
        [Authorize]
        [DigitAuthorize]
        public IActionResult Update(int id, [FromBody] DTOAltaDisciplina disciplinaAmodificar)
        {
            try
            {
                if (id <= 0 || disciplinaAmodificar == null)
                {
                    return BadRequest("Datos inválidos.");
                }

                string email = EmailUser();
                string rol = RolUser();

                var disciplinaExistente = _CUEditarDisciplina.EditarDisciplinaApi(id , disciplinaAmodificar, email);

                if (disciplinaExistente == false)
                {
                    return NotFound("No se encontró la disciplina con el ID especificado.");
                }                                                                                            

                return Ok("Disciplina modificada correctamente.");
            }
            catch (DatosInvalidosException ex)
            {

                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }

        // DELETE: api/disciplinas/{id} - Eliminar disciplina
        [HttpDelete("{id}")]
        [Authorize]
        [DigitAuthorize]
        public IActionResult Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El ID de la disciplina debe ser mayor a cero.");
                }

                string email = EmailUser();
                string rol = RolUser();

                _CUEliminarDisciplina.EliminarDisciplinaApi(id, email);

                return Ok("Disciplina eliminada correctamente.");  
            }
            catch (DisciplinaNotFoundException ex)
            {

                return NotFound(ex.Message);
            }
            catch (DisciplinaTieneAtletas ex)
            {

                return BadRequest(ex.Message);
            }
            catch (DisciplinaTieneEventos ex)
            {

                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error en el servidor: {ex.Message}");
            }
        }

    }



    
}



