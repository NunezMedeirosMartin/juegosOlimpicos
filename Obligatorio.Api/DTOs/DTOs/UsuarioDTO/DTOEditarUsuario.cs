using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.UsuarioDTO
{
    public class DTOEditarUsuario
    {
        public int Id { get; set; }
        public string Contrasenia { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }

        public string AdminRegistro { get; set; }

        public DTOEditarUsuario()
        {

        }

        public DTOEditarUsuario(int id, string contrasenia, string email, string rol, string adminRegistro )
        {
            Id = id;
            Contrasenia = contrasenia;
            Email = email;
            Rol = rol;
            AdminRegistro = adminRegistro;
        }
    }
}
