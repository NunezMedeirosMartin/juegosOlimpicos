using DTOs.DTOs.UsuarioDTO;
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
    public class RepositorioUsuario : IRepositorioUsuario
    {
        private ApplicationDbContext _context;

        public RepositorioUsuario(ApplicationDbContext context)
        {
            _context = context;
        }

       
        public List<Usuario> FindAll()
        {
            return _context.Usuarios.ToList();
        }

        public void Add(Usuario nuevo)
        {                 
            _context.Usuarios.Add(nuevo);
            _context.SaveChanges();
        }
                                                        
        public Usuario FindByEmail(string email)
        {
            Usuario encontrado = _context.Usuarios.Where(x => x.Email == email).SingleOrDefault();
            return encontrado;
        }

       

        public Usuario FindById(int? id)
        {
            return _context.Usuarios.Where(x => x.Id == id).SingleOrDefault();
        }

        public void Remove(int id)
        {
            Usuario usuario = FindById(id);
            if (usuario == null)
            {
                throw new Exception("Usuario no encontrado");
            }

            // Remover el usuario de la base de datos
            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
        }

        public void Update(Usuario u)
        {
            _context.Usuarios.Update(u);

            _context.SaveChanges();
        }
    }


}
