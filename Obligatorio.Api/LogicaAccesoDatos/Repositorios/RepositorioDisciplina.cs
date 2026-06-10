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
    public class RepositorioDisciplina : IRepositorioDisciplina
    {

        private ApplicationDbContext _context;

        public RepositorioDisciplina(ApplicationDbContext context)
        {
            _context = context;
        }

        //IMPLEMENTADAS
        public void Add(Disciplina nuevo)
        {                        
            _context.Disciplinas.Add(nuevo);
            _context.SaveChanges();            
            
        }

        public int FindId(Disciplina obtenerId)
        {
            return obtenerId.Id;
        }


        public List<Disciplina> FindAll()
        {
            var disciplinas = _context.Disciplinas
                              .OrderBy(d => d.Nombre)
                              .ToList();
            return disciplinas;
        }
                       

        public Disciplina FindById(int id)
        {
            return _context.Disciplinas.FirstOrDefault(d => d.Id == id);
        }

        public Disciplina FindById(int? id)
        {
            return _context.Disciplinas.Include(d => d.Atletas).ThenInclude(at => at.Pais).FirstOrDefault(d => d.Id == id);
        }

        public Disciplina FindByNombre(string? nombre)
        {
            return _context.Disciplinas.Include(d => d.Atletas).ThenInclude(at => at.Pais).FirstOrDefault(d => d.Nombre.ToLower() == nombre.ToLower());
        }

        public Disciplina FindByCodigo(string cod)
        {
            Disciplina encontrado = _context.Disciplinas.Where(x => x.Codigo == cod).SingleOrDefault();
            return encontrado;
        }


        public void Update(Disciplina d)
        {
            _context.Disciplinas.Update(d);

            _context.SaveChanges();
        }

        public void Remove(int id)
        {
            // Primero desvincula a los atletas
            DesvincularAtletasPorDisciplina(id);

            // Luego, elimina la disciplina
            Disciplina d = FindById(id);
            if (d == null)
            {
                throw new Exception("Disciplina no encontrada");
            }

            _context.Disciplinas.Remove(d);
            _context.SaveChanges();
        }

       

        public void EliminarEventosDeDisciplina(int disciplinaId)
        {
            // Obtener los eventos asociados a la disciplina
            var eventos = _context.Eventos.Where(e => e.Disciplina.Id == disciplinaId).ToList();

            // Eliminar los eventos de la disciplina
            foreach (var evento in eventos)
            {
                _context.Eventos.Remove(evento);
            }

            _context.SaveChanges();
        }

        public void DesvincularAtletasPorDisciplina(int disciplinaId)
        {
            // Obtener los atletas que están asociados a la disciplina
            var atletas = _context.Atletas.Where(a => a.Disciplinas.Any(d => d.Id == disciplinaId)).ToList();

            // Desvincular a los atletas de la disciplina
            foreach (var atleta in atletas)
            {
                atleta.Disciplinas.Remove(atleta.Disciplinas.First(d => d.Id == disciplinaId));
            }

            // Guardar cambios
            _context.SaveChanges();
        }

        public List<Atleta> FindAtletasEnDisciplina(int DisciplinaId)
        {
            Disciplina disciplina = this.FindById(DisciplinaId);
                         
                                
            if(disciplina.Atletas == null)
            {
                return null;
            }
            else
            {
                return disciplina.Atletas.ToList();
            }
        }

        public int AddApi(Disciplina nuevo)
        {
            _context.Disciplinas.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public int UpdateApi(Disciplina nuevo)
        {                 
                _context.Disciplinas.Update(nuevo);

                _context.SaveChanges();
            
            return nuevo.Id;
        }

        //public int EliminarApi(int id)
        //{
        //    // Primero desvincula a los atletas
        //    DesvincularAtletasPorDisciplina(id);

        //    // Luego, elimina la disciplina
        //    Disciplina d = FindById(id);
        //    if (d == null)
        //    {
        //        throw new Exception("Disciplina no encontrada");
        //    }

        //    _context.Disciplinas.Remove(d);
        //    _context.SaveChanges();

        //    return d.Id;
        //}

    }
}
