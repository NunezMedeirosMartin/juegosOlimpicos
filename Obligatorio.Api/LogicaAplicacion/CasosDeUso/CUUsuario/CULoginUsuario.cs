using DTOs.DTOs.UsuarioDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CULoginUsuario : ICULoginUsuario
    {


        private IRepositorioUsuario _repositorioUsuario;

        public CULoginUsuario(IRepositorioUsuario repoUsuario)
        {
            _repositorioUsuario = repoUsuario;
        }

        public DTOLoginUsuario Login(DTOLoginUsuario dto)
        {
            Usuario buscado = _repositorioUsuario.FindByEmail(dto.Email);

            // MapperUsuario.FromDtoLoginUsuarioToUsuario(dto);

            if (buscado == null || buscado.Contrasenia != dto.Contrasenia)
            {

                return null;
            }

            DTOLoginUsuario dtoUsuario = MapperUsuario.FromUsuarioToDtoUsuario(buscado);

            return dtoUsuario;

        }

        //NUEVO

        public DTOLoginUsuario LoginApi(DTOLoginUsuario dto)
        {
            Usuario buscado = _repositorioUsuario.FindByEmail(dto.Email);

             if(buscado != null)
            {
                 bool PasswordCoincide = Utilidades.Hashing.VerifyPassword(dto.Contrasenia, buscado.Contrasenia);

                if (PasswordCoincide)
                {
                    return new DTOLoginUsuario { Email = buscado.Email, Contrasenia = buscado.Contrasenia, Rol = buscado.Rol};
                }
            }

            return null;
        }


    }
}
