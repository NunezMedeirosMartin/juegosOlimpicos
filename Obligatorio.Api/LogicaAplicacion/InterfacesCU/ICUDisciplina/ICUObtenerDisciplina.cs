using DTOs.DTOs.DisciplinaDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUObtenerDisciplina
    {
        DTOAltaDisciplina ObtenerDisciplinaPorId(int id);

        DTODisciplinaSimple ObtenerDisciplinaPorNombre(string nombre);
    }
}
