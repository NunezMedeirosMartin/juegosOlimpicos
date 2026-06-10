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
    public class CUListadoUsuario : ICUListadoUsuario
    {
        IRepositorioUsuario _repoUsuarios;

        public CUListadoUsuario(IRepositorioUsuario repoUsuarios)
        {
            _repoUsuarios = repoUsuarios;
        }



        public List<DTOUsuarioSimple> ObtenerUsuarios()
        {
            List<Usuario> todosLosUsuarios = _repoUsuarios.FindAll();

            List<DTOUsuarioSimple> listaRetorno = MapperUsuario.FromListUsuarioToListUsuarioSimple(todosLosUsuarios);

            return listaRetorno;

        }
    }
}
