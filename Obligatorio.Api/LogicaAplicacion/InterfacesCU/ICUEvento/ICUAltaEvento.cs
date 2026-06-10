using DTOs.DTOs.EventoDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUEvento
{
    public interface ICUAltaEvento
    {
        void AltaEvento(DTOAltaEvento dto);
    }
}
