using DTOs.DTOs.UsuarioDTO;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ObligatorioWebMVC.Controllers
{
    public class UsuarioController : Controller
    {

        private static ICUAltaUsuario _CUAltaUsuario;
        private static ICULoginUsuario _CULoginUsuario;
        private static ICUListadoUsuario _CUListadoUsuario;
        private static ICUEliminarUsuario _CUEliminarUsuario;
        private static ICUEditarUsuario _CUEditarUsuario;

        public UsuarioController(ICUAltaUsuario cUAltaUsuario, ICULoginUsuario cULoginUsuario, ICUListadoUsuario cUListadoUsuario, ICUEliminarUsuario cUEliminarUsuario, ICUEditarUsuario cUEditarUsuario)
        {
            _CUAltaUsuario = cUAltaUsuario;
            _CULoginUsuario = cULoginUsuario;
            _CUListadoUsuario = cUListadoUsuario;
            _CUEliminarUsuario = cUEliminarUsuario;
            _CUEditarUsuario = cUEditarUsuario;
        }

        // GET: UsuarioController
        public ActionResult Index()
        {
            return View(_CUListadoUsuario.ObtenerUsuarios());
        }

        // GET: UsuarioController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuarioController/Create
        public ActionResult Create()
        {
            var idLogueado = HttpContext.Session.GetInt32("LogueadoID");

            if (idLogueado == null)
            {
                return RedirectToAction("Login", "Usuario");
            }
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOAltaUsuario dto)
        {
            try
            {
                int? idSession = HttpContext.Session.GetInt32("LogueadoID");


                _CUAltaUsuario.AltaUsuario(dto, idSession);

                ViewBag.Message = "Registro exitoso";

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "El usuario ya existe";

                dto.Email = string.Empty;
                dto.Contrasenia = string.Empty;

                return View(dto);
            }
        }

        // GET: UsuarioController/Create
        public ActionResult Login()
        {
            return View();
        }


        //LOGIN

        [HttpPost]
        public IActionResult Login(DTOLoginUsuario dto)
        {

            DTOLoginUsuario buscado = _CULoginUsuario.Login(dto);
            if (buscado != null)
            {
                //HttpContext.Session.SetInt32("LogueadoID", buscado.Id);
                //HttpContext.Session.SetString("LogueadoRol", buscado.Rol);
                return RedirectToAction("Index", "Home");


            }
            else
            {
                ViewBag.ErrorMessage = "Credenciales incorrectas";

                dto.Email = string.Empty;
                dto.Contrasenia = string.Empty;

                return View(dto);
            }
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }


        public ActionResult Listar()
        {
            var id = HttpContext.Session.GetInt32("LogueadoID");

            if (id == null || HttpContext.Session.GetString("LogueadoRol") != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            var usuarios = _CUListadoUsuario.ObtenerUsuarios();
            return View(usuarios);
        }


        public IActionResult Delete(int id)
        {

            try
            {
                _CUEliminarUsuario.EliminarUsuario(id);
                return RedirectToAction("Listar", "Usuario");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
            }

        }



        public IActionResult Edit(int id)
        {
            DTOEditarUsuario dto = _CUEditarUsuario.ObtenerUsuarioParaEdicion(id);
            return View(dto);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DTOEditarUsuario dto)
        {
            try
            {
                _CUEditarUsuario.EditarUsuario(dto);
                return RedirectToAction("Listar", "Usuario");

            } catch (Exception ex) {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
            }

        }




    }
}


