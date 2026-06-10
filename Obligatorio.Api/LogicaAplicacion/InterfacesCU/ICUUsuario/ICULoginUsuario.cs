using DTOs.DTOs.UsuarioDTO;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUUsuario
{
    public interface ICULoginUsuario
    {
        DTOLoginUsuario Login(DTOLoginUsuario dto);
    }
}
