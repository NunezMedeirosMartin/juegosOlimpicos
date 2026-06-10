using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioPuntajeAtletas : IRepositorio<PuntajeAtletas>
    {
        bool ExistePuntajeAtleta(int atletaId, int eventoId, int? sessionId);
        //PuntajeAtleta FindByAtletaAndEvento(int atletaId, int eventoId, int? sessionId);
        void EliminarPuntajesPorDisciplina(int disciplinaId);
    }
}
