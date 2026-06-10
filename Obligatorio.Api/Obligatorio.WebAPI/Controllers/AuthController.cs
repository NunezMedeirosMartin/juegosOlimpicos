using DTOs.DTOs.UsuarioDTO;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Obligatorio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private ICULoginUsuario _CULogin;

        public AuthController(ICULoginUsuario cULogin)
        {
            _CULogin = cULogin;

        }


        [HttpPost("login")]
        public IActionResult Login([FromBody] DTOLoginUsuario login)
        {
            try
            {
                
                DTOLoginUsuario udto = _CULogin.Login(login);

                // Clave secreta para firmar el token (guardarla en un lugar seguro, no hardcodeada)
                var claveDificil = "UTzl^7yPl$5xrT6&{7RZCSG&O42MEK-89$CW1XXRrN(>XqIp{W4s2S5$>KT$6CG!2M]'ZlrqH-t%eI4.X9W~u#qO+oX£+[?7QDAa";
                var claveDificilEncriptada = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveDificil));

               
                List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, udto.Email),
                    new Claim(ClaimTypes.Role, udto.Rol)  
                };

               
                var credenciales = new SigningCredentials(claveDificilEncriptada, SecurityAlgorithms.HmacSha512Signature);

               
                var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: credenciales
                );

                
                var jwt = new JwtSecurityTokenHandler().WriteToken(token);

             
                return Ok(new { Token = jwt });
            }
            catch (Exception ex)
            {
                
                return Unauthorized(new { message = "Error de autenticación", error = ex.Message });
            }
        }


        


    }





   
}
