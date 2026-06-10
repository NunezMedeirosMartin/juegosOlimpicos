using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioEvento : IRepositorio<Evento>
    {
        Evento FindByNombre(string nombreMin);
        List<Evento> FindPorFecha(DateOnly fecha);

        List<Atleta> FindAtletasDelEvento(int idEvento);

        List<Evento> FiltrarEventos(int? disciplinaId, DateTime? fechaInicio, DateTime? fechaFin, string? nombreEvento, int? puntajeMin, int? puntajeMax);
        Evento FindEventoDeDisciplina(int idDisciplina);


    }
}
