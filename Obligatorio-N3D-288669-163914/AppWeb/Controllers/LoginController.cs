using AppWeb.Models.User;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace AppWeb.Controllers.Login;

public class LoginController : Controller
{
    private readonly HttpClient _httpClient;

    public LoginController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("WebApi");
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
    public async Task<IActionResult> Login(VMLogin user)
    {
        try
        {
            var body = new StringContent(
                JsonSerializer.Serialize(new { username = user.Username, password = user.Password }),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("api/v1/Login", body);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View(user);
            }

            var json = await response.Content.ReadAsStringAsync();
            var token = JsonDocument.Parse(json).RootElement.GetProperty("token").GetString()!;

            // Decodificar payload del JWT (sin validar firma, solo para leer claims)
            var payloadBase64 = token.Split('.')[1];
            payloadBase64 = payloadBase64.PadRight(payloadBase64.Length + (4 - payloadBase64.Length % 4) % 4, '=')
                                         .Replace('-', '+').Replace('_', '/');
            var payloadJson = Encoding.UTF8.GetString(Convert.FromBase64String(payloadBase64));
            var payload = JsonDocument.Parse(payloadJson).RootElement;

            HttpContext.Session.SetString("Token", token);
            HttpContext.Session.SetString("User", payload.GetProperty("unique_name").GetString()!);
            HttpContext.Session.SetString("Role", payload.GetProperty("role").GetString()!);

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(user);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}