using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

    [Route("api/v1/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ICULogin<LoginDto> _login;

        public LoginController(ICULogin<LoginDto> login)
        {
            _login = login;
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var user = _login.Ejecutar(dto);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

