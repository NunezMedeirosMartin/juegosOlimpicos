using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioPais : IRepositorioPais
    {

        private ApplicationDbContext _context;

        public RepositorioPais(ApplicationDbContext context)
        {
            _context = context;
        }


        //IMPLEMENTADAS
        public void Add(Pais nuevo)
        {
            _context.Paises.Add(nuevo);
            _context.SaveChanges();//Importante! SaveChanges() impacta la base de datos.
        }                                

        public List<Pais> FindAll()
        {
            return _context.Paises.ToList();
        }




        //NO IMPLEMENTADAS

        public Pais FindById(int? id)
        {
            return _context.Paises.Where(x => x.Id == id).SingleOrDefault();
        }

        //public Pais FindById(int? id)
        //{
        //    throw new NotImplementedException();
        //}

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Pais obj)
        {
            throw new NotImplementedException();
        }
    }
}
