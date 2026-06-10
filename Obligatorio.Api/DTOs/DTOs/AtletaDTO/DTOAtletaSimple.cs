using LogicaNegocio.VO.AtletaVO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.DTOs.AtletaDTO
{
    public class DTOAtletaSimple
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public Pais Pais { get; set; }
        public List<Disciplina> Disciplinas { get; set; }
        public List<Evento> EventosDelAtleta { get; set; }
        public DTOAtletaSimple()
        {

        }

        public DTOAtletaSimple(int id, string nombre, string apellido, Pais pais, List<Disciplina> disciplinas, List<Evento> eventosDelAtleta)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Pais = pais;
            Disciplinas = disciplinas;
            EventosDelAtleta = eventosDelAtleta;
        }
    }
}
