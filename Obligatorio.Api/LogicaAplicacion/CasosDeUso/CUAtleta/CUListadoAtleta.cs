using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.UsuarioDTO;
using DTOs.Mappers;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUAtleta
{
    public class CUListadoAtleta : ICUListadoAtleta
    {
        IRepositorioAtleta _repoAtletas;
        IRepositorioDisciplina _repoDisciplinas;
        IRepositorioEvento _repositorioEvento;

        public CUListadoAtleta(IRepositorioAtleta repoAtletas, IRepositorioDisciplina repoDisciplinas, IRepositorioEvento repositorioEvento)
        {
            _repoAtletas = repoAtletas;
            _repoDisciplinas = repoDisciplinas;
            _repositorioEvento = repositorioEvento;
        }

        public List<DTOAtletaSimple> ObtenerAtletas()
        {
            List<Atleta> todosLosAtletas = _repoAtletas.FindAll();

            List<DTOAtletaSimple> listaRetorno = MapperAtleta.FromListAtletaToListAtletaSimple(todosLosAtletas);

            return listaRetorno;

        }

        public List<DTOAtletaSimple> ObtenerAtletasDelEvento(int EventoId)
        {
            Evento evento = _repositorioEvento.FindById(EventoId);

            List<Atleta> atletasEvento = _repositorioEvento.FindAtletasDelEvento(EventoId).ToList();

            List<DTOAtletaSimple> listaRetorno = MapperAtleta.FromListAtletaToListAtletaSimple(atletasEvento);

            return listaRetorno;

        }

        public List<DTOAtletaApi> ObtenerAtletasDadaDisciplina(int DisciplinaId)
        {
            Disciplina disciplina = _repoDisciplinas.FindById(DisciplinaId);

            if (disciplina == null)
            {
                throw new DisciplinaNotFoundException("No existe una disciplina con esa id");
            }

            List<Atleta> atletasDisciplina = _repoDisciplinas.FindAtletasEnDisciplina(DisciplinaId);

            if (atletasDisciplina == null || atletasDisciplina.Count == 0)
            {
                throw new NoAtletasAssignedException("Esta disciplina no tiene atletas asignados");
            }

            List<DTOAtletaApi> listaRetorno = MapperAtleta.FromListAtletaToListAtletaApi(atletasDisciplina).ToList();

            return listaRetorno;
        }


    }
}
