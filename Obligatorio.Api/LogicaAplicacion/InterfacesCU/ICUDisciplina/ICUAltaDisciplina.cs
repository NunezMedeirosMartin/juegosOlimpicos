using DTOs.DTOs.DisciplinaDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUAltaDisciplina
    {
        void AltaDisciplina(DTOAltaDisciplina dto);

        void AltaDisciplinaApi(DTOAltaDisciplina dto, string email);
    }
}
