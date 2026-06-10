using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCU.ICUDisciplina
{
    public interface ICUEliminarDisciplina
    {
        void Eliminar(int idDisciplina);

        void EliminarDisciplinaApi(int idDisciplina, string email);

    }
}
