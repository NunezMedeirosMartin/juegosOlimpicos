using DTOs.DTOs.EventoDTO;
using DTOs.Mappers;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUEvento
{
    public class CUAltaEvento : ICUAltaEvento
    {
        private IRepositorioEvento _repositorioEvento;
        private IRepositorioDisciplina _repositorioDisciplina;
        private IRepositorioAtleta _repositorioAtleta;

        public CUAltaEvento(IRepositorioEvento repoEvento, IRepositorioDisciplina repoDisciplina, IRepositorioAtleta repoAtletas)
        {
            _repositorioEvento = repoEvento;
            _repositorioDisciplina = repoDisciplina;
            _repositorioAtleta = repoAtletas;
        }
        public void AltaEvento(DTOAltaEvento dto)
        {
           
            var existe = _repositorioEvento.FindByNombre(dto.Nombre);
            if(existe != null)
            {
                throw new Exception("Ya existe un evento con ese nombre.");
            }else if(dto.Atletas.Count < 3)
            {
                throw new Exception("Debes inscribir al menos 3 atletas para crear el evento.");
            }
            Disciplina d = _repositorioDisciplina.FindById(dto.Disciplina);
            List<Atleta> atletas = _repositorioAtleta.FindAtletasById(dto.Atletas);

            foreach (var atleta in atletas)
            {
                bool estaInscripto = false; 
                if (atleta.Disciplinas != null)
                {
                    foreach (var disciplina in atleta.Disciplinas)
                    {
                        if (disciplina.Id == d.Id) 
                        {
                            estaInscripto = true;
                            break; 
                        }
                    }

                    if (!estaInscripto)
                    {
                        throw new Exception($"El atleta con ID {atleta.Id} no está inscrito en la disciplina.");
                    }
                }
                else
                {
                    throw new Exception($"El atleta con ID {atleta.Id} no tiene ninguna disciplina registrada.");
                }
            }
           
                Evento nuevo = MapperEvento.FromDtoAltaEventoToEvento(dto);
                nuevo.Disciplina = d;
                nuevo.AtletasParticipantes = atletas;
                _repositorioEvento.Add(nuevo);
            
           
        }
    }
}
