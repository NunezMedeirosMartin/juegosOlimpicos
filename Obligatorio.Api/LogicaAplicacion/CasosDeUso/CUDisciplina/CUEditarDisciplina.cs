using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.UsuarioDTO;
using DTOs.Mappers;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUEditarDisciplina : ICUEditarDisciplina
    {
      

            private IRepositorioDisciplina _repoDisciplinas;
            private IRepositorioAuditoria _repoAudtoria;

        public CUEditarDisciplina(IRepositorioDisciplina repoDisciplinas, IRepositorioAuditoria repoAuditoria)
            {
                _repoDisciplinas = repoDisciplinas;
                _repoAudtoria = repoAuditoria;
            }


      

        public bool EditarDisciplina(int id, DTOAltaDisciplina dto)
        {

            
            Disciplina disciplinaExistente = _repoDisciplinas.FindById(id);
            if (disciplinaExistente == null)
            {
                return false; 
            }
            disciplinaExistente.Nombre = dto.Nombre;
            disciplinaExistente.Codigo= dto.Codigo;
            disciplinaExistente.AnioIntegracion = dto.AnioIntegracion;

           
            _repoDisciplinas.Update(disciplinaExistente);

            return true;
        }

        public bool EditarDisciplinaApi(int id, DTOAltaDisciplina dto, string email)
        {
            if(dto.Codigo == "" || dto.Nombre == "" || dto.AnioIntegracion < 1900)
            {
                throw new DatosInvalidosException("Los datos ingresados no son admitibles, reviselos.");
            }
            Disciplina disciplinaExistente = _repoDisciplinas.FindById(id);

            if (disciplinaExistente == null)
            {
                return false;
            }
            disciplinaExistente.Nombre = dto.Nombre;
            disciplinaExistente.Codigo = dto.Codigo;
            disciplinaExistente.AnioIntegracion = dto.AnioIntegracion;
            


            _repoDisciplinas.Update(disciplinaExistente);

            Auditoria log = new Auditoria("Modificado", disciplinaExistente.GetType().Name, id, email, DateOnly.FromDateTime(DateTime.Now));

            _repoAudtoria.Add(log);

            return true;
        }
    }
    
}
