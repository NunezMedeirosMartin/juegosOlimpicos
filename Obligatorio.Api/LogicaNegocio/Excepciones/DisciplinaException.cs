using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.NewFolder
{
    public class DisciplinaNotFoundException : Exception
    {
        public DisciplinaNotFoundException(string message) : base(message) { }
    }

    public class NoAtletasAssignedException : Exception
    {
        public NoAtletasAssignedException(string message) : base(message) { }
    }

    public class DisciplinaYaExiste : Exception
    {
        public DisciplinaYaExiste(string message) : base(message) { }
    }
    public class CodigoYaExiste : Exception
    {
        public CodigoYaExiste(string message) : base(message) { }
    }
    public class DisciplinaTieneEventos : Exception
    {
        public DisciplinaTieneEventos(string message) : base(message) { }
    }
    public class DisciplinaTieneAtletas : Exception
    {
        public DisciplinaTieneAtletas(string message) : base(message) { }
    }
}
