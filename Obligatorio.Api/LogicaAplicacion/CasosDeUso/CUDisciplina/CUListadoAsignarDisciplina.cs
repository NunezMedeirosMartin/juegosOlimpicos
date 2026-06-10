using DTOs.DTOs.DisciplinaDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUListadoAsignarDisciplina : ICUListadoAsignarDisciplina
    {
        IRepositorioDisciplina _repoDisciplinas;
        IRepositorioAtleta _repoAtletas;

        public CUListadoAsignarDisciplina(IRepositorioDisciplina repoDisciplinas, IRepositorioAtleta repoAtletas)
        {
            _repoDisciplinas = repoDisciplinas;
            _repoAtletas = repoAtletas;
        }

      

        public List<DTODisciplinaBasico> ObtenerDisciplinasParaAsignar(int id)
        {
            // Obtiene todas las disciplinas disponibles
            List<Disciplina> todasLasDisciplinas = _repoDisciplinas.FindAll();

            // Busca el atleta por ID
            Atleta atleta = _repoAtletas.FindById(id);

            // Si el atleta no se encuentra, puedes manejarlo según tu lógica de negocio
            if (atleta == null)
            {
                // Puedes lanzar una excepción, devolver un valor vacío, etc.
                return new List<DTODisciplinaBasico>();
            }

            // Asegúrate de que Disciplinas no sea null, inicialízalo si es necesario
            List<Disciplina> disciplinasDelAtleta = atleta.Disciplinas;

            // Filtra las disciplinas que no están asignadas al atleta
            List<Disciplina> disciplinasParaAsignar = todasLasDisciplinas
                .Where(d => !disciplinasDelAtleta.Any(ad => ad.Id == d.Id))
                .ToList();

            // Convierte la lista de disciplinas a DTOs
            List<DTODisciplinaBasico> listaRetorno = MapperDisciplina.FromListDisciplinaToListDisciplinaBasico(disciplinasParaAsignar);

            return listaRetorno;
        }
    }
}


