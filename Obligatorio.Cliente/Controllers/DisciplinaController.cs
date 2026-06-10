using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using WebApp.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.Http.Json;

namespace WebApp.Controllers
{
    public class DisciplinaController : Controller
    {
        private readonly HttpClient _httpClient;


        public DisciplinaController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<IActionResult> GetDisciplinas()
        {
            // Recuperar el token de la sesión
            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login"); // Redirige al login si no hay token
            }

            // Configurar el encabezado Authorization con el token
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);              //error

            // Realizar la solicitud GET al endpoint
            var response = await _httpClient.GetAsync("http://localhost:5207/api/Disciplina");

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();


                    // Deserializar el JSON en la clase DisciplinaResponse
                    var responseObj = JsonSerializer.Deserialize<DisciplinaResponse>(jsonResponse);

                    // Acceder a la lista de disciplinas a través de 'Values'
                    var disciplinas = responseObj?.Values;



                    return View(disciplinas); // Pasar la lista de disciplinas a la vista

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "No hay disciplinas.";
                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar dato: {response.StatusCode}";
                    return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult GetDisciplinaPorId()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDisciplinaPorId(int id)
        {

            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


            var response = await _httpClient.GetAsync("http://localhost:5207/api/Disciplina/" + id);

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    DisciplinaModel disciplina = JsonSerializer.Deserialize<DisciplinaModel>(jsonResponse);
                    return View(disciplina);

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "La disciplina no fue encontrada.";
                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar dato: el campo no puede ser nulo.";
                    return RedirectToAction("Index", "Home");
            }

        }

        public IActionResult GetDisciplinaPorNombre()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDisciplinaPorNombre(string nombre)
        {

            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }


            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


            var response = await _httpClient.GetAsync("http://localhost:5207/api/Disciplina/nombre/" + nombre);

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    DisciplinaModel disciplina = JsonSerializer.Deserialize<DisciplinaModel>(jsonResponse);
                    return View(disciplina);

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "La disciplina no fue encontrada.";
                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar dato: el campo no puede ser nulo.";
                    return RedirectToAction("Index", "Home");
            }
        }


        public IActionResult CrearDisciplina()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CrearDisciplina(DisciplinaCrudModel nuevaDisciplina)
        {
            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var jsonContent = new StringContent(JsonSerializer.Serialize(nuevaDisciplina), Encoding.UTF8, "application/json");
            string jsonString = await jsonContent.ReadAsStringAsync();
            Console.WriteLine("JSON enviado: " + jsonString);
            var response = await _httpClient.PostAsync("http://localhost:5207/api/Disciplina/", jsonContent);

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    DisciplinaModel disciplina = JsonSerializer.Deserialize<DisciplinaModel>(jsonResponse);
                    return RedirectToAction("GetDisciplinas");

                case System.Net.HttpStatusCode.BadRequest:
                    var errorMessage = await response.Content.ReadAsStringAsync();

                    if (errorMessage.Contains("El codigo de la disciplina ya existe"))
                    {
                        TempData["ErrorMessage"] = "El codigo de la disciplina ya existe";
                    }
                    else if (errorMessage.Contains("El nombre de la disciplina ya existe"))
                    {
                        TempData["ErrorMessage"] = "El nombre de la disciplina ya existe";
                    }

                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar datos: ya existe una disciplina para los datos ingresados.";
                    return RedirectToAction("Index", "Home");
            }

        }

        public async Task<IActionResult> EditarDisciplina(int id)
        {
            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"http://localhost:5207/api/Disciplina/{id}");

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var disciplina = JsonSerializer.Deserialize<DisciplinaModel>(jsonResponse);
                    return View(disciplina);

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "La disciplina no fue encontrada.";
                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar datos: {response.StatusCode}";
                    return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditarDisciplina(DisciplinaModel disciplinaEditada)
        {
            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var jsonContent = new StringContent(JsonSerializer.Serialize(disciplinaEditada), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"http://localhost:5207/api/Disciplina/{disciplinaEditada.id}", jsonContent);

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    return RedirectToAction("GetDisciplinas");

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "La disciplina no fue encontrada.";
                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar datos: {response.StatusCode}";
                    return RedirectToAction("Index", "Home");
            }


        }


        [HttpPost]
        public async Task<IActionResult> EliminarDisciplina(int id)
        {
            var token = HttpContext.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"http://localhost:5207/api/Disciplina/{id}");

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    return RedirectToAction("GetDisciplinas");

                case System.Net.HttpStatusCode.NotFound: // Código 404
                    TempData["ErrorMessage"] = "La disciplina no fue encontrada.";
                    return RedirectToAction("Index", "Home");
                case System.Net.HttpStatusCode.BadRequest:
                    var errorMessage = await response.Content.ReadAsStringAsync();

                    if (errorMessage.Contains("La disciplina tiene eventos asociados y no se puede eliminar"))
                    {
                        TempData["ErrorMessage"] = "La disciplina tiene eventos asociados y no se puede eliminar";
                    }
                    else if (errorMessage.Contains("La disciplina tiene atletas asociados y no se puede eliminar"))
                    {
                        TempData["ErrorMessage"] = "La disciplina tiene atletas asociados y no se puede eliminar";
                    }

                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar datos: {response.StatusCode}";
                    return RedirectToAction("Index", "Home");
            }


        }



        public IActionResult ObtenerAtletasPorDisciplina()
        {
            return View();
        }

        //ADMIN Y DIGITADOR

        [HttpPost]
        public async Task<IActionResult> ObtenerAtletasPorDisciplina(int disciplinaId)
        {

            var response = await _httpClient.GetAsync($"http://localhost:5207/api/Disciplina/atletas/{disciplinaId}");

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK: // Código 200
                    var jsonResponse = await response.Content.ReadAsStringAsync();


                    var responseObj = JsonSerializer.Deserialize<AtletaResponse>(jsonResponse);


                    var atletas = responseObj?.Atletas;

                    return View(atletas);


                case System.Net.HttpStatusCode.NotFound: // Código 404
                    var errorMessage = await response.Content.ReadAsStringAsync();

                    if (errorMessage.Contains("No existe una disciplina con esa id"))
                    {
                        TempData["ErrorMessage"] = "La disciplina especificada no existe.";
                    }
                    else if (errorMessage.Contains("Esta disciplina no tiene atletas asignados"))
                    {
                        TempData["ErrorMessage"] = "La disciplina no tiene atletas asignados.";
                    }

                    return RedirectToAction("Index", "Home");

                case System.Net.HttpStatusCode.Unauthorized: // Código 401
                    TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                    return RedirectToAction("Index", "Login");

                case System.Net.HttpStatusCode.Forbidden: // Código 403
                    TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                    return RedirectToAction("Index", "Home");

                default: // Otros códigos de estado
                    TempData["ErrorMessage"] = $"Error al ingresar datos: {response.StatusCode}";
                    return RedirectToAction("Index", "Home");
            }

        }

        public IActionResult BusquedaEventosConFiltro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BusquedaEventosConFiltro(int? disciplinaId, DateTime? fechaInicio, DateTime? fechaFin, string? nombreEvento, int? puntajeMin, int? puntajeMax)
        {
            try
            {
                // Construir la URL para la llamada GET con los parámetros de filtro, asegurándose de que los valores nulos no se incluyan
                var queryParams = new List<string>();

                if (disciplinaId.HasValue)
                    queryParams.Add($"disciplinaId={disciplinaId.Value}");

                if (fechaInicio.HasValue)
                    queryParams.Add($"fechaInicio={fechaInicio.Value.ToString("yyyy-MM-dd")}");

                if (fechaFin.HasValue)
                    queryParams.Add($"fechaFin={fechaFin.Value.ToString("yyyy-MM-dd")}");

                if (!string.IsNullOrEmpty(nombreEvento))
                    queryParams.Add($"nombreEvento={Uri.EscapeDataString(nombreEvento)}");

                if (puntajeMin.HasValue)
                    queryParams.Add($"puntajeMin={puntajeMin.Value}");

                if (puntajeMax.HasValue)
                    queryParams.Add($"puntajeMax={puntajeMax.Value}");

                // Si no hay parámetros, omitir la parte de los filtros
                var queryString = string.Join("&", queryParams);
                var url = $"http://localhost:5207/api/Evento/filtrar?{queryString}";

                // Realizar la solicitud HTTP GET
                var response = await _httpClient.GetAsync(url);

                // Manejo de la respuesta
                switch (response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK: // Código 200
                        var jsonResponse = await response.Content.ReadAsStringAsync();

                        // Deserializar la respuesta en un EventoResponse
                        var eventoResponse = JsonSerializer.Deserialize<EventoResponse>(jsonResponse);

                        // Comprobar si no hay eventos
                        if (eventoResponse == null || eventoResponse.Values == null || eventoResponse.Values.Count == 0)
                        {
                            TempData["ErrorMessage"] = "No se encontraron eventos con los criterios especificados.";
                            return View("Error");  // O redirigir según tu flujo
                        }

                        // Retornar la vista con la lista de eventos
                        return View(eventoResponse.Values);  // Pasar los eventos a la vista

                    case System.Net.HttpStatusCode.NotFound: // Código 404
                        var errorMessage = await response.Content.ReadAsStringAsync();
                        TempData["ErrorMessage"] = errorMessage;  // Mostrar mensaje de error específico
                        return RedirectToAction("Index", "Home");
                    case System.Net.HttpStatusCode.BadRequest: // Código 400
                        var badRequestMessage = await response.Content.ReadAsStringAsync();
                        TempData["ErrorMessage"] = "Debe proporcionar al menos un filtro de busqueda.";
                        return RedirectToAction("Index", "Home");

                    case System.Net.HttpStatusCode.Unauthorized: // Código 401
                        TempData["ErrorMessage"] = "No tienes autorización para realizar esta acción.";
                        return RedirectToAction("Index", "Login");

                    case System.Net.HttpStatusCode.Forbidden: // Código 403
                        TempData["ErrorMessage"] = "Acceso denegado. No tienes permisos suficientes.";
                        return RedirectToAction("Index", "Home");

                    default: // Otros códigos de estado
                        TempData["ErrorMessage"] = $"Error al ingresar datos: {response.StatusCode}";
                        return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ocurrió un error inesperado: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }



    }
}
