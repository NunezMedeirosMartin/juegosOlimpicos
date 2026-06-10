using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.UsuarioDTO;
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
    public class CUListadoDisciplina : ICUListadoDisciplina
    {
        IRepositorioDisciplina _repoDisciplina;

         public CUListadoDisciplina(IRepositorioDisciplina repoDisciplina)
        {
            _repoDisciplina = repoDisciplina;
        }



        public List<DTODisciplinaSimple> ObtenerDisciplinas()
        {
            List<Disciplina> todasLasDisciplinas = _repoDisciplina.FindAll();

            List<DTODisciplinaSimple> listaRetorno = MapperDisciplina.FromListDisciplinaToListDisciplinaSimple(todasLasDisciplinas); 

            return listaRetorno;
        }

        public List<DTODisciplinaBasico> ObtenerDisciplinasNombre()
        {
            List<Disciplina> todasLasDisciplinas = _repoDisciplina.FindAll();

            List<DTODisciplinaBasico> listaRetorno = MapperDisciplina.FromListDisciplinaToListDisciplinaBasico(todasLasDisciplinas);

            return listaRetorno;
        }
    }
}
