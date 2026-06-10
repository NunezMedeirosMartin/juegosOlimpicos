using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUListadoDisciplina 
    {
        List<DTODisciplinaSimple> ObtenerDisciplinas();
        List<DTODisciplinaBasico> ObtenerDisciplinasNombre();
    }
}
