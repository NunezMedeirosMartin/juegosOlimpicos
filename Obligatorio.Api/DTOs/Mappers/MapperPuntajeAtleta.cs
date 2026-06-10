using DTOs.DTOs.PuntajeAtletaDTO;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Mappers
{
    public class MapperPuntajeAtleta
    {
        public static PuntajeAtletas FromDTOPuntajeAtletaToPuntajeAtleta(DTOPuntajeAtletas dto)
        {
            PuntajeAtletas retorno = new PuntajeAtletas();

            retorno.Atleta = dto.Atleta;
            retorno.Puntaje = dto.Puntaje;
            
            return retorno;
        }
    }
}
