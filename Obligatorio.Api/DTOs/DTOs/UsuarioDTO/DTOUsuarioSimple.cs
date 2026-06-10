using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.UsuarioDTO
{
    public class DTOUsuarioSimple
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public DateTime? FechaRegistro { get; set; }

        public string AdminRegistro { get; set; }
        public DTOUsuarioSimple() 
        { 
            
        }

        public DTOUsuarioSimple(int id, string email, string rol, DateTime fechaRegistro, string adminRegistro)
        {
            Id = id;
            Email = email;
            Rol = rol;
            FechaRegistro = fechaRegistro;
            AdminRegistro = adminRegistro;
        }
    }
}
