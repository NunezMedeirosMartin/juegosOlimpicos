using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.DisciplinaDTO;
using LogicaAplicacion.CasosDeUso.CUUsuario;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaAplicacion.InterfacesCU.ICUPuntajeAtleta;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ObligatorioWebMVC.Controllers
{
    
    public class AtletaController : Controller
    {
        private static ICUListadoAtleta _CUListadoAtleta;
        private static ICUListadoAsignarDisciplina _CUListadoAsignarDisciplina;
        private static ICUAgregarDisciplinaAlAtleta _CUAgregarDisciplinaAlAtleta;
        private static ICUPuntuarAtleta _CUPuntuarAtleta;
        public AtletaController( ICUListadoAtleta cUListadoAtleta, ICUListadoAsignarDisciplina cUListadoAsignarDisciplina, ICUAgregarDisciplinaAlAtleta cUAgregarDisciplinaAlAtleta, ICUPuntuarAtleta cUPuntuarAtleta)
        {  
            _CUListadoAtleta = cUListadoAtleta;
            _CUListadoAsignarDisciplina = cUListadoAsignarDisciplina;
            _CUAgregarDisciplinaAlAtleta = cUAgregarDisciplinaAlAtleta;
            _CUPuntuarAtleta = cUPuntuarAtleta;
        }
        public ActionResult Listar()
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null || HttpContext.Session.GetString("LogueadoRol") != "Digitador")
            {
                return RedirectToAction("Login", "Usuario");
            }

            var atletas = _CUListadoAtleta.ObtenerAtletas();
            return View(atletas);
        }


        public ActionResult AgregarDisciplinaAlAtleta(int id)
        {

            List<DTODisciplinaBasico> disciplinas = _CUListadoAsignarDisciplina.ObtenerDisciplinasParaAsignar(id);
            ViewBag.idAtleta = id;

            return View(disciplinas);
        }


        public ActionResult AgregarDisciplinaAlAtletaBoton(int idAtleta, int idDisciplina)
        {

            _CUAgregarDisciplinaAlAtleta.AgregarDisciplinaAlAtleta(idAtleta, idDisciplina);


            return RedirectToAction("Listar", "Atleta");
        }


        public ActionResult Puntuar(int Id)
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null || HttpContext.Session.GetString("LogueadoRol") != "Digitador")
            {
                return RedirectToAction("Login", "Usuario");
            }
            List<DTOAtletaSimple> atletasEvento = _CUListadoAtleta.ObtenerAtletasDelEvento(Id);
            ViewBag.IdEvento = Id;
            return View(atletasEvento);
            
            
        }

        [HttpPost]
        public ActionResult Puntuar(int puntuacion, int IdEvento, int atletaId)
        {
            try
            {
                var idSession = HttpContext.Session.GetInt32("LogueadoID");

                _CUPuntuarAtleta.AsignarPuntaje(puntuacion, IdEvento, atletaId, idSession);

                TempData["Message"] = "Puntaje asignado correctamente";

            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Puntuar", new { Id = IdEvento });
        }

        // GET: AtletaController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AtletaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AtletaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AtletaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: AtletaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AtletaController/Edit/5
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

        // GET: AtletaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AtletaController/Delete/5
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
