using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsuarioController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel lm)
        {
            var loginData = new
            {
                email = lm.email,
                contrasenia = lm.contrasenia, 
                rol = lm.rol
            };
            
            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("http://localhost:5207/api/Auth/Login", content);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<TokenReponse>(jsonResponse);

                if (tokenResponse != null)
                {
                    HttpContext.Session.SetString("AuthToken", tokenResponse.token);
                    return RedirectToAction("Index", "Home");
                }
            }
            
            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Usuario");
        }
    }
}
