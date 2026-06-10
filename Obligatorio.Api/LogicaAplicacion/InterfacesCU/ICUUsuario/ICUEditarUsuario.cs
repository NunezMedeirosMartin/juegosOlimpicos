using DTOs.DTOs.UsuarioDTO;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUUsuario
{
    public interface ICUEditarUsuario
    {
        DTOEditarUsuario ObtenerUsuarioParaEdicion(int id);
        bool EditarUsuario(DTOEditarUsuario dto);
    }
}
