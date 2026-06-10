using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioDisciplina : IRepositorio<Disciplina>
    {
        Disciplina FindByCodigo(string codigo);

        List<Atleta> FindAtletasEnDisciplina(int idDisciplina);

        Disciplina FindByNombre(string nombre);

        public int AddApi(Disciplina nuevo);
    }
}
