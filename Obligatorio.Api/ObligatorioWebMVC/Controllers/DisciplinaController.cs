using DTOs.DTOs.DisciplinaDTO;
using LogicaAplicacion.CasosDeUso.CUAtleta;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ObligatorioWebMVC.Controllers
{
    public class DisciplinaController : Controller
    {
        private static ICUAltaDisciplina _CUAltaDisciplina;

        private static ICUListadoDisciplina _CUListadoDisciplina;

        private static ICUEliminarDisciplina _CUEliminarDisciplina;
        

        public DisciplinaController(ICUAltaDisciplina cUAltaDisciplina, ICUListadoDisciplina cUListadoDisciplina, ICUEliminarDisciplina cUEliminarDisciplina)
        {
            _CUAltaDisciplina = cUAltaDisciplina;
            _CUListadoDisciplina = cUListadoDisciplina;
            _CUEliminarDisciplina = cUEliminarDisciplina;
        }

        // GET: DisciplinaController
        public ActionResult Index()
        {
            return View();
        }

        // GET: DisciplinaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DisciplinaController/Create
        public ActionResult Create()
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null || HttpContext.Session.GetString("LogueadoRol") != "Digitador")
            {
                return RedirectToAction("Login", "Usuario");
            }
            ViewBag.Anios = Enumerable.Range(1900, DateTime.Now.Year - 1900 + 1).Select(x => new SelectListItem
            {
                Value = x.ToString(),
                Text = x.ToString()
            }).OrderByDescending(x => x.Value).ToList();

            return View();
        }

        // POST: DisciplinaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOAltaDisciplina dto)
        {
            try
            {
                _CUAltaDisciplina.AltaDisciplina(dto);

                ViewBag.Message = "Registro exitoso";

                ViewBag.Anios = Enumerable.Range(1900, DateTime.Now.Year - 1900 + 1).Select(x => new SelectListItem
                {
                    Value = x.ToString(),
                    Text = x.ToString()
                }).OrderByDescending(x => x.Value).ToList();

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;

                ViewBag.Anios = Enumerable.Range(1900, DateTime.Now.Year - 1900 + 1).Select(x => new SelectListItem
                {
                    Value = x.ToString(),
                    Text = x.ToString()
                }).OrderByDescending(x => x.Value).ToList();

                dto.Nombre = string.Empty;

                return View();
            }
        }

        public ActionResult Listar()
        {
            var id = HttpContext.Session.GetInt32("LogueadoID");

            if (id == null || HttpContext.Session.GetString("LogueadoRol") != "Digitador")
            {
                return RedirectToAction("Index", "Home");
            }

            var discpilinas = _CUListadoDisciplina.ObtenerDisciplinas();

            return View(discpilinas);
        }

        // GET: DisciplinaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DisciplinaController/Edit/5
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

        // GET: DisciplinaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                _CUEliminarDisciplina.Eliminar(id);

                ViewBag.Message = "Disciplina eliminada correctamente";

            }
            catch (Exception ex)
            {

                ViewBag.ErrorMessage = ex.Message;
            }
           
            
            return RedirectToAction("Listar");
        }

      
    }
}
