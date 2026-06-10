using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.EventoDTO
{
    public class DTOEventoApi
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public DateOnly FechaInicio { get; set; }

        public DateOnly FechaFin { get; set; }

        public int? IdDisciplina { get; set; }

        public List<PuntajeAtletas>? Puntajes { get; set; }


        public DTOEventoApi()
        {

        }

        public DTOEventoApi(int id,  string nombre, DateOnly fechaInicio, DateOnly fechaFin, int? idDisciplina, List<PuntajeAtletas>? puntajes)
        {
            Id = id;      
            Nombre = nombre;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            IdDisciplina = idDisciplina;
            Puntajes = puntajes;
        }
    }
}
