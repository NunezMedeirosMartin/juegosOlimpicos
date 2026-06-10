using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioEvento : IRepositorioEvento
    {

        private ApplicationDbContext _context;

        public RepositorioEvento(ApplicationDbContext context)
        {
            _context = context;
        }

      
        public void Add(Evento nuevo)
        {
            _context.Eventos.Add(nuevo);
            _context.SaveChanges();
        }

        public List<Evento> FindAll()
        {
            return _context.Eventos.ToList();
        }

     
        
        public Evento FindById(int? id)
        {
            return _context.Eventos.Include(x => x.AtletasParticipantes).Where(x => x.Id == id).SingleOrDefault();
        }



        public Evento FindByNombre(string nombreMin)
        {
            return _context.Eventos.FirstOrDefault(e => e.Nombre.ToLower().Contains(nombreMin.ToLower()));
        }

        public List<Evento> FindPorFecha(DateOnly fecha)
        {
                 return _context.Eventos.Include(e => e.AtletasParticipantes).Where(e => DateOnly.FromDateTime(e.FechaInicio) == fecha).ToList();
        }

        public List<Atleta> FindAtletasDelEvento(int idEvento)
        {
            var evento = _context.Eventos.Include(e => e.AtletasParticipantes).ThenInclude(a => a.Pais).SingleOrDefault(e => e.Id == idEvento);

            return evento?.AtletasParticipantes.ToList();
        }


        public List<Evento> FiltrarEventos(int? disciplinaId, DateTime? fechaInicio, DateTime? fechaFin, string? nombreEvento, int? puntajeMin, int? puntajeMax)
        {
            var query = _context.Eventos.AsQueryable();

            if (disciplinaId.HasValue)
            {
                query = query.Include(e => e.Disciplina).Where(e => e.Disciplina.Id == disciplinaId.Value);
            }

            if (fechaInicio.HasValue)
            {
                query = query.Include(e => e.Disciplina).Where(e => e.FechaInicio >= fechaInicio.Value.Date);
            }

            if (fechaFin.HasValue)
            {
                query = query.Include(e => e.Disciplina).Where(e => e.FechaFin <= fechaFin.Value.Date);
            }

            //if (!string.IsNullOrEmpty(nombreEvento))
            //{
            //    query = query.Where(e => e.Nombre.Contains(nombreEvento, StringComparison.OrdinalIgnoreCase));
            //}

            if (!string.IsNullOrEmpty(nombreEvento))
            {
                query = query.Include(e => e.Disciplina).Where(e => e.Nombre.ToLower().Contains(nombreEvento.ToLower()));
            }

            //if (puntajeMin.HasValue || puntajeMax.HasValue)
            //{
            //    query = query.Where(e => e.AtletasParticipantes.Any(a =>
            //        (!puntajeMin.HasValue || a.Puntaje >= puntajeMin.Value) &&
            //        (!puntajeMax.HasValue || a.Puntaje <= puntajeMax.Value)
            //    ));
            //}

            return query.ToList();
        }

        public Evento FindEventoDeDisciplina(int idDisciplina)
        {
            
            Evento evento = _context.Eventos
                                  .FirstOrDefault(e => e.Disciplina.Id == idDisciplina);

            
            return evento;
        }
        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Evento obj)
        {
            throw new NotImplementedException();
        }

       
    }
}
