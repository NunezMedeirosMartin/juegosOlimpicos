using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class Auditoria
    {
        public Guid Id { get; set; }

        public string Operacion { get; set; }

        public string Entidad { get; set; }

        public int EntidadId { get; set; }

        public string EmailUsuario { get; set; }

        public DateOnly FechaDeOperacion { get; set; } 

        public Auditoria (string operacion, string entidad, int entidadId, string emailUsuario, DateOnly fechaDeOperacion)
        {
            Operacion = operacion;
            Entidad = entidad;
            EntidadId = entidadId;
            EmailUsuario = emailUsuario;
            FechaDeOperacion = fechaDeOperacion;
        }
    }
}
