using DTOs.DTOs.UsuarioDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUEditarUsuario : ICUEditarUsuario
    {
        private IRepositorioUsuario _repositorioUsuario;

        public CUEditarUsuario(IRepositorioUsuario repoUsuario)
        {
            _repositorioUsuario = repoUsuario;
        }

       

        public DTOEditarUsuario ObtenerUsuarioParaEdicion(int id)
        {
            Usuario usuario = _repositorioUsuario.FindById(id);
            DTOEditarUsuario dto = MapperUsuario.FromUsuarioToDtoEditarUsuario(usuario);
            return dto;

        }

        public bool EditarUsuario(DTOEditarUsuario dto)
        {                   
            Usuario usuario = MapperUsuario.FromDTOEditarUsuarioToUsuario(dto);
                                                          
            _repositorioUsuario.Update(usuario);
            return true;
        }


    }
}
