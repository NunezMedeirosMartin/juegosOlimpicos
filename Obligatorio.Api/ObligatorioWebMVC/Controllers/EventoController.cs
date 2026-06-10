using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.EventoDTO;
using Humanizer;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ObligatorioWebMVC.Controllers
{
    public class EventoController : Controller
    {
        private static ICUAltaEvento _CUAltaEvento;
        private static ICUListadoDisciplina _CUListadoDisciplina;
        private static ICUListadoAtleta _CUListadoAtleta;
        private static ICUListadoEvento _CUListadoEvento;
        

        public EventoController(ICUAltaEvento cUAltaEvento, ICUListadoDisciplina cUListadoDisciplina, ICUListadoAtleta cUListadoAtleta, ICUListadoEvento cUListadoEvento)
        {
            _CUAltaEvento = cUAltaEvento;
            _CUListadoDisciplina = cUListadoDisciplina;
            _CUListadoAtleta = cUListadoAtleta;
            _CUListadoEvento = cUListadoEvento;
        }
        // GET: EventoController
        public ActionResult Index()
        {
            return View();
        }

        // GET: EventoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Evento/Create
        [HttpGet]
        public IActionResult Create()
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null)
            {
                return RedirectToAction("Login", "Usuario");

            }

            ViewBag.Disciplinas = _CUListadoDisciplina.ObtenerDisciplinas();

           ViewBag.Atletas = _CUListadoAtleta.ObtenerAtletas();
            
           
            return View();
        }

       

        [HttpPost]
        public IActionResult Create(DTOAltaEvento dto)
        {
            try
            {
                _CUAltaEvento.AltaEvento(dto);
                ViewBag.Message = "Evento creado correctamente";
                ModelState.Clear(); // Limpiamos el estado del modelo
                dto = new DTOAltaEvento();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al crear el evento: " + ex.Message;
            }

            ViewBag.Disciplinas = _CUListadoDisciplina.ObtenerDisciplinas();
            ViewBag.Atletas = _CUListadoAtleta.ObtenerAtletas();
            return View(dto);
        }





        public ActionResult EventoFecha()
        {
            return View();
        }

        [HttpPost]

        public ActionResult ListarPorFecha(DateOnly fecha)
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null)
            {
                return RedirectToAction("Login", "Usuario");
            }
            List<DTOEventoSimple> eventos = _CUListadoEvento.ObtenerEventos(fecha);
            return View(eventos);
        }






        // GET: EventoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: EventoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EventoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: EventoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

    
    }
}
