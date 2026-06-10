using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUPuntajeAtleta
{
    public interface ICUPuntuarAtleta
    {
        void AsignarPuntaje(double puntuacion, int IdEvento, int atletaId, int? SessionId);
    }
}
