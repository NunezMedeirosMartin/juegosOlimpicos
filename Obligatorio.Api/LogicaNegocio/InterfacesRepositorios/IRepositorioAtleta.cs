using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioAtleta : IRepositorio<Atleta>
    {
        List<Atleta> FindAtletasById(List<int> a);
        List<Evento> GetEventosDelAtleta(int idAtleta);

        Atleta FindAtletasEnDisciplina(int DisciplinaId);
    }
}
