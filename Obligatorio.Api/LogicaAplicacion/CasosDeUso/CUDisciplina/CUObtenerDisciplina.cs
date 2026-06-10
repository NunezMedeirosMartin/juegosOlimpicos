using DTOs.DTOs.DisciplinaDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUObtenerDisciplina : ICUObtenerDisciplina
    {

        private IRepositorioDisciplina _repositorioDisciplina;

        public CUObtenerDisciplina(IRepositorioDisciplina repoDisciplina)
        {
            _repositorioDisciplina = repoDisciplina;
        }

        public DTOAltaDisciplina ObtenerDisciplinaPorId(int id)
        {
            if(id <= 0)
            {
                throw new Exception("El id ingresado no es válido.");

            }
            Disciplina obtenida = _repositorioDisciplina.FindById(id);

            if (obtenida != null)
            {
                DTOAltaDisciplina ret = MapperDisciplina.FromDisciplinaToDTOAltaDisciplina(obtenida);
                return ret;
            }
            return null;
            
        }

        public DTODisciplinaSimple ObtenerDisciplinaPorNombre(string nombre)
        {
            if (nombre is null)
            {
                throw new Exception("El nombre ingresado no es válido.");

            }
            Disciplina obtenida = _repositorioDisciplina.FindByNombre(nombre);

            if (obtenida == null)
            {

                throw new DisciplinaNotFoundException("No existe una disciplina para el nombre ingresado.");
            }
            DTODisciplinaSimple ret = MapperDisciplina.FromDisciplinaToDTODisciplinaSimple(obtenida);
            return ret;
        }
    }

}

