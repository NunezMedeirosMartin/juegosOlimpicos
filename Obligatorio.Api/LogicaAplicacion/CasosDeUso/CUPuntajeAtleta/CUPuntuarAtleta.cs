using DTOs.DTOs.PuntajeAtletaDTO;
using DTOs.Mappers;
using LogicaAplicacion.InterfacesCU.ICUPuntajeAtleta;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUPuntajeAtleta
{
    public class CUPuntuarAtleta : ICUPuntuarAtleta
    {
        IRepositorioAtleta _repoAtletas;
        IRepositorioEvento _repositorioEvento;
        IRepositorioPuntajeAtletas _repoPuntajeAtletas;
        IRepositorioUsuario _repoUsuario;

        public CUPuntuarAtleta(IRepositorioAtleta repoAtletas, IRepositorioEvento repositorioEvento, IRepositorioPuntajeAtletas repoPuntajeAtletas, IRepositorioUsuario repositorioUsuario)
        {
            _repoAtletas = repoAtletas;
            _repositorioEvento = repositorioEvento;
            _repoPuntajeAtletas = repoPuntajeAtletas;
            _repoUsuario = repositorioUsuario;

        }

        public void AsignarPuntaje(double puntuacion, int IdEvento, int atletaId, int? idSession)
        {
            Evento evento = _repositorioEvento.FindById(IdEvento);
            Atleta atleta = _repoAtletas.FindById(atletaId);

            if (puntuacion < 0)
            {
                throw new Exception("El puntaje no puede ser un valor negativo");
            }
            if (atleta == null)
            {
                throw new Exception("No se encontró el atleta");
            }
            else if (evento == null)
            {
                throw new Exception("No se encontró el evento");
            }
            else
            {


                // Verificar si ya existe un puntaje para este atleta en este evento
               // var puntajeExistente = _repoPuntajeAtletas.FindByAtletaAndEvento(atletaId, IdEvento, idSession);

                if(!_repoPuntajeAtletas.ExistePuntajeAtleta(atletaId, IdEvento, idSession))
                {
                    DTOPuntajeAtletas nuevoDto = new DTOPuntajeAtletas(puntuacion, atleta);
                    PuntajeAtletas nuevo = MapperPuntajeAtleta.FromDTOPuntajeAtletaToPuntajeAtleta(nuevoDto);
                    nuevo.EventoId = IdEvento; // Asignar el evento al nuevo puntaje
                    
                    Usuario usuario = _repoUsuario.FindById(idSession);
                    nuevo.puntuador = usuario;

                    // Agregar el nuevo puntaje
                    _repoPuntajeAtletas.Add(nuevo);

                }
                else
                {
                    throw new Exception("Este atleta ya tiene un puntaje asignado por este usuario para este evento");
                }
                                                                                   
            }
        }
    }
}
