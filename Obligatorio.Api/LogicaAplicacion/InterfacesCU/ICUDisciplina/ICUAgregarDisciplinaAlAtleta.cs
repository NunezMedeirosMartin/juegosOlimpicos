using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUAgregarDisciplinaAlAtleta
    {
        void AgregarDisciplinaAlAtleta(int idAtleta, int idDisciplina);
    }
}
