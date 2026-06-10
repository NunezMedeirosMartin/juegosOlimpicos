using DTOs.DTOs.UsuarioDTO;
using DTOs.Mappers;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsuario
    {

        private IRepositorioUsuario _repositorioUsuario;

        public CUAltaUsuario(IRepositorioUsuario repoUsuario)
        {
            _repositorioUsuario = repoUsuario;
        }


        public void AltaUsuario(DTOAltaUsuario dto, int? idSession)
        {                               
            Usuario nuevo = MapperUsuario.FromDtoAltaUsuarioToUsuario(dto);
          
            if (_repositorioUsuario.FindByEmail(nuevo.Email) != null)
            {
                throw new Exception("El usuario ya existe");
            }
                                                     
            nuevo.FechaRegistro = dto.FechaRegistro;

            Usuario u = _repositorioUsuario.FindById(idSession);

            nuevo.AdminRegistro = u.Email;

            
            _repositorioUsuario.Add(nuevo);
        }

    }
}
