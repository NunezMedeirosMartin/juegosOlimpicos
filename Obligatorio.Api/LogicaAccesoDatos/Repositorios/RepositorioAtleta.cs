using DTOs.DTOs.EventoDTO;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioAtleta : IRepositorioAtleta
    {

        private ApplicationDbContext _context;

        public RepositorioAtleta(ApplicationDbContext context)
        {
            _context = context;
        }

        //IMPLEMENTADAS

        public void Add(Atleta nuevo)
        {
            _context.Atletas.Add(nuevo);
            _context.SaveChanges();
        }

        public List<Atleta> FindAll()
        {
            return _context.Atletas
         .Include(a => a.Pais)
         .Include(a => a.Disciplinas)
         .OrderBy(a => a.Pais.Nombre)
         .ThenBy(a => a.NombreCompleto.Apellido)
         .ThenBy(a => a.NombreCompleto.Nombre)
         .ToList();
        }


        public Atleta FindAtletasEnDisciplina(int DisciplinaId)
        {
            return _context.Atletas
                .Include(a => a.Disciplinas)
                .FirstOrDefault(a => a.Disciplinas.Any(d => d.Id == DisciplinaId)); // Retornar el primer atleta que coincida o null
        }



        public List<Evento> GetEventosDelAtleta(int atletaId)
        {
            
            var atleta = _context.Atletas
                .Include(a => a.EventosDelAtleta)  
                .ThenInclude(e => e.Disciplina)    
                .FirstOrDefault(a => a.Id == atletaId);

            if (atleta == null)
            {
                throw new Exception("Atleta no encontrado.");
            }

            // Devolver la lista de eventos ordenados por disciplina (nulos primero)
            return atleta.EventosDelAtleta
                .OrderBy(e => e.Disciplina == null ? string.Empty : e.Disciplina.Nombre)  // Ordenar por disciplina (nulos primero)
                .ToList();
        }



        public Atleta FindById(int? id)
        {
            return _context.Atletas.Include(a => a.Disciplinas).Where(x => x.Id == id).SingleOrDefault();
        }

        public Atleta FindById(int id)
        {
            //return _context.Atletas.Include(a=>a.Disciplinas).FirstOrDefault(a => a.Id == id);
            return _context.Atletas.Include(a => a.Disciplinas).Where(x => x.Id == id).SingleOrDefault();
        }

        public List<Atleta> FindAtletasById(List<int> a)
        {
           
            return _context.Atletas.Include(a => a.Disciplinas).Where(atleta => a.Contains(atleta.Id)).ToList();
        }

        

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Atleta obj)
        {
            _context.SaveChanges();
        }


    }
}
