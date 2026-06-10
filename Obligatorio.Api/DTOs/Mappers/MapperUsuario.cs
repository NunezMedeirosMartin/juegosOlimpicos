using DTOs.DTOs.UsuarioDTO;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Mappers
{
    public class MapperUsuario
    {
        public static Usuario FromDtoAltaUsuarioToUsuario(DTOAltaUsuario dto)
        {
            Usuario ret = new Usuario();

            ret.Contrasenia = dto.Contrasenia;
            ret.Rol = dto.Rol;
            ret.Email = dto.Email;

            return ret;
        }



        public static List<DTOUsuarioSimple> FromListUsuarioToListUsuarioSimple(List<Usuario> l)
        {
            List<DTOUsuarioSimple> ret = new List<DTOUsuarioSimple>();

            foreach (Usuario u in l)
            {
                DTOUsuarioSimple dto = new DTOUsuarioSimple(u.Id, u.Email, u.Rol, u.FechaRegistro, u.AdminRegistro);
                ret.Add(dto);
            }

            return ret;
        }


        public static DTOLoginUsuario FromUsuarioToDtoUsuario(Usuario u)
        {
            DTOLoginUsuario ret = new DTOLoginUsuario();

            
            ret.Contrasenia = u.Contrasenia;
          
            ret.Email = u.Email;

            ret.Rol = u.Rol;

            return ret;
        }

        public static DTOEditarUsuario FromUsuarioToDtoEditarUsuario(Usuario u)
        {
            DTOEditarUsuario ret = new DTOEditarUsuario();

            ret.Id = u.Id;
            ret.Email = u.Email;
            ret.Contrasenia = u.Contrasenia;
            ret.Rol = u.Rol;
            ret.AdminRegistro = u.AdminRegistro;
            

            return ret;
        }

        public static Usuario FromDTOEditarUsuarioToUsuario(DTOEditarUsuario dto)
        {
            Usuario ret = new Usuario();

            ret.Id = dto.Id;
            ret.Email = dto.Email;
            ret.Contrasenia = dto.Contrasenia;
            ret.Rol = dto.Rol;
            ret.AdminRegistro = dto.AdminRegistro;

            return ret;


        }
    }
}
