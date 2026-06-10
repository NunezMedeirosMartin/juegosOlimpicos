using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.NewFolder;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUEliminarDisciplina : ICUEliminarDisciplina
    {
        private IRepositorioDisciplina _repoDisciplina;
        private IRepositorioAuditoria _repoAudtoria;
         private IRepositorioEvento _repoEvento;
        private IRepositorioPuntajeAtletas _repoPuntajeAtletas;
        private IRepositorioAtleta _repoAtletas;
        public CUEliminarDisciplina(IRepositorioDisciplina repoDisciplina, IRepositorioAuditoria repoAudtoria, IRepositorioEvento repoEvento, IRepositorioPuntajeAtletas repoPuntajes, IRepositorioAtleta repoAtletas)
        {
            _repoDisciplina = repoDisciplina;
            _repoAudtoria = repoAudtoria;
            _repoEvento = repoEvento;
            _repoPuntajeAtletas = repoPuntajes;
            _repoAtletas = repoAtletas;
        }

      
        public void Eliminar(int idDisciplina)
        {
            try
            {
                Disciplina disciplina = _repoDisciplina.FindById(idDisciplina);

                if (disciplina.Codigo != null)
                {
                    _repoDisciplina.Remove(idDisciplina);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se ha podido eliminar la disciplina");
            }             

        }

        public void EliminarDisciplinaApi(int idDisciplina, string email)
        {
            
                Disciplina disciplina = _repoDisciplina.FindById(idDisciplina);

                

                if (disciplina != null)
                {
                    //if (TieneEventosAsignados(idDisciplina))
                    //{
                    //    throw new DisciplinaTieneEventos("La disciplina tiene eventos asociados y no se puede eliminar");
                    //}
                    if (_repoAtletas.FindAtletasEnDisciplina(idDisciplina) != null)
                    {
                        throw new DisciplinaTieneAtletas("La disciplina tiene atletas asociados y no se puede eliminar");
                    }

                    _repoPuntajeAtletas.EliminarPuntajesPorDisciplina(idDisciplina);

                    _repoDisciplina.Remove(idDisciplina);                                 

                    Auditoria log = new Auditoria("Eliminado", disciplina.GetType().Name, idDisciplina, email, DateOnly.FromDateTime(DateTime.Now));

                    _repoAudtoria.Add(log);
                }
                else
                {
                    throw new DisciplinaNotFoundException("No existe la disciplina.");
                }
            
           
        }

        private bool TieneEventosAsignados(int id)
        {
            if(_repoEvento.FindEventoDeDisciplina(id) == null)
            {
                return false;
            }
            return true;
        }
    }
}
