using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUUsuario
{
    public interface ICUAltaUsuario
    {
        void AltaUsuario(DTOAltaUsuario dto, int? idSession);
    }
}
