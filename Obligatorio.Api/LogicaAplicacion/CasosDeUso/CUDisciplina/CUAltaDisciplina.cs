using DTOs.DTOs.DisciplinaDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUAltaDisciplina : ICUAltaDisciplina
    {

        private IRepositorioDisciplina _repositorioDisciplina;
        private IRepositorioAuditoria _repoAuditoria;

        public CUAltaDisciplina (IRepositorioDisciplina repoDisciplina, IRepositorioAuditoria repoAuditoria)
        {
            _repositorioDisciplina = repoDisciplina;
            _repoAuditoria = repoAuditoria;
        }

        public void AltaDisciplina(DTOAltaDisciplina dto)
        {

            Disciplina nuevo =  MapperDisciplina.FromDTOAltaDisciplinaToDisciplina(dto);

            if (_repositorioDisciplina.FindByCodigo(nuevo.Codigo) != null)
            {

                throw new Exception ("El codigo de la disciplina ya existe");
            }else if(nuevo.Nombre is null)
            {
                throw new Exception("Debe ingresar un código.");
            }
            else
            {
                _repositorioDisciplina.Add(nuevo);
            }
            
        }

        public void AltaDisciplinaApi(DTOAltaDisciplina dto, string email)
        {

            Disciplina nuevo = MapperDisciplina.FromDTOAltaDisciplinaToDisciplina(dto);

            if (_repositorioDisciplina.FindByCodigo(nuevo.Codigo) != null)
            {

                throw new CodigoYaExiste("El codigo de la disciplina ya existe");
            }else if (_repositorioDisciplina.FindByNombre(nuevo.Nombre) != null)
            {
                throw new DisciplinaYaExiste("El nombre de la disciplina ya existe");
            }
            else if (nuevo.Nombre == "" || nuevo.Codigo == "" || nuevo.AnioIntegracion < 1900)
            {
                throw new DatosInvalidosException("Ingrese datos validos por favor.");
            }
            else
            {
                int idObjGuardado = _repositorioDisciplina.AddApi(nuevo);

                Auditoria log = new Auditoria("Creado", nuevo.GetType().Name, idObjGuardado, email, DateOnly.FromDateTime(DateTime.Now));

                _repoAuditoria.Add(log);
            }
        }
    }
}
