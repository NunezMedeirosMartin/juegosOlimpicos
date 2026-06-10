using DTOs.DTOs.DisciplinaDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUEditarDisciplina
    {

        bool EditarDisciplina(int id, DTOAltaDisciplina dto);

        bool EditarDisciplinaApi(int id , DTOAltaDisciplina disciplinaAmodificar, string email);
    }
}
