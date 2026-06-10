using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUEliminarUsuario : ICUEliminarUsuario
    {
        private IRepositorioUsuario _repositorioUsuario;

        public CUEliminarUsuario(IRepositorioUsuario repoUsuario)
        {
            _repositorioUsuario = repoUsuario;
        }
        public void EliminarUsuario(int id)
        {
            _repositorioUsuario.Remove(id);
        }
    }
}
