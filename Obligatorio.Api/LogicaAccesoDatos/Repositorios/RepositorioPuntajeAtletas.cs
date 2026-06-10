using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioPuntajeAtletas : IRepositorioPuntajeAtletas
    {

        private ApplicationDbContext _context;

        public RepositorioPuntajeAtletas(ApplicationDbContext context)
        {
            _context = context;
        }

        //IMPLEMENTADAS
        public void Add(PuntajeAtletas nuevo)
        {
            _context.PuntajeAtletas.Add(nuevo); 
            _context.SaveChanges();

        }

        public List<PuntajeAtletas> FindAll()
        {
            return _context.PuntajeAtletas.ToList();
        }

        public bool ExistePuntajeAtleta(int atletaId, int eventoId, int? sessionId)
        {
            var puntajeAtleta = _context.PuntajeAtletas
                .Where(p => p.Atleta != null && p.puntuador != null) // Verifica que Atleta y puntuador no sean nulos
                .Where(p => p.Atleta.Id == atletaId && p.EventoId == eventoId && p.puntuador.Id == sessionId)
            .FirstOrDefault(); // Busca el primer resultado o null si no lo encuentra

            if (puntajeAtleta != null)
            {
                return true; // Existe el puntaje con las condiciones dadas
            }

            return false;
            //try
            //{
            //    return _context.PuntajeAtletas
            //        .Any(p => p.Atleta.Id == atletaId && p.EventoId == eventoId && p.puntuador.Id == sessionId);
            //}
            //catch (Exception ex)
            //{
            //    // Log the exception details for debugging
            //    throw new Exception($"Error al verificar el puntaje del atleta. Detalles: {ex.Message}", ex);
            //}
        }

        //public PuntajeAtleta FindByAtletaAndEvento(int atletaId, int eventoId, int? sessionId)
        //{
        //    return _context.PuntajeAtletas
        //        .FirstOrDefault(p => p.Atleta.Id == atletaId && p.EventoId == eventoId && p.puntuador.Id == sessionId);
        //}

        //NO IMPLEMENTADAS
        public PuntajeAtletas FindById(int id)
        {
            throw new NotImplementedException();
        }

        public PuntajeAtletas FindById(int? id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(PuntajeAtletas obj)
        {
            throw new NotImplementedException();
        }

        public void EliminarPuntajesPorDisciplina(int disciplinaId)
        {
            // Obtener los eventos asociados a la disciplina
            var eventos = _context.Eventos.Where(e => e.Disciplina.Id == disciplinaId).ToList();

            // Eliminar los puntajes asociados a esos eventos
            foreach (var evento in eventos)
            {
                var puntajes = _context.PuntajeAtletas.Where(p => p.EventoId == evento.Id).ToList();
                _context.PuntajeAtletas.RemoveRange(puntajes); // Elimina todos los puntajes asociados al evento
            }

            // Guardar cambios
            _context.SaveChanges();
        }
    }
}
