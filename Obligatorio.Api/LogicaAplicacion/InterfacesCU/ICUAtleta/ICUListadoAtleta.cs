using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUAtleta
{
    public interface ICUListadoAtleta
    {
        List<DTOAtletaSimple> ObtenerAtletas();
        
        List<DTOAtletaSimple> ObtenerAtletasDelEvento(int EventoId);
        List<DTOAtletaApi> ObtenerAtletasDadaDisciplina(int DisciplinaId);
    }
}
