using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace DTOs.DTOs.UsuarioDTO
{
    public class DTOAltaUsuario
    {
        public string Email { get; set; }
        public string Contrasenia { get; set; }
        public string Rol { get; set; }                                                                              
        public DateTime FechaRegistro { get; set; }  = DateTime.Now;
    }
}
