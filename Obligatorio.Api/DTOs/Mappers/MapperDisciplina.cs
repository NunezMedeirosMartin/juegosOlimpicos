using DTOs.DTOs.AtletaDTO;
using DTOs.DTOs.DisciplinaDTO;
using DTOs.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Mappers
{
    public class MapperDisciplina
    {
        public static Disciplina FromDTOAltaDisciplinaToDisciplina(DTOAltaDisciplina dto)
        {
            Disciplina ret = new Disciplina();

            ret.Codigo = dto.Codigo;
            ret.AnioIntegracion = dto.AnioIntegracion;
            ret.Nombre = dto.Nombre;
            

            return ret;
        }

        public static DTODisciplinaSimple FromDisciplinaToDTODisciplinaSimple(Disciplina dis)
        {
            DTODisciplinaSimple ret = new DTODisciplinaSimple();

            ret.Codigo = dis.Codigo;
            ret.AnioIntegracion = dis.AnioIntegracion;
            ret.Nombre = dis.Nombre;
            ret.Id = dis.Id;

            return ret;
        }

        public static DTOAltaDisciplina FromDisciplinaToDTOAltaDisciplina(Disciplina dis)
        {
            DTOAltaDisciplina ret = new DTOAltaDisciplina();

            ret.Codigo = dis.Codigo;
            ret.AnioIntegracion = dis.AnioIntegracion;
            ret.Nombre = dis.Nombre;

            return ret;
        }

        public static List<DTODisciplinaSimple> FromListDisciplinaToListDisciplinaSimple(List<Disciplina> l)
        {
            List<DTODisciplinaSimple> ret = new List<DTODisciplinaSimple>();

            foreach (Disciplina d in l)
            {
                DTODisciplinaSimple dto = new DTODisciplinaSimple(d.Id, d.Codigo, d.Nombre, d.AnioIntegracion);

                ret.Add(dto);
            }

            return ret;              
        }

        public static List<DTODisciplinaBasico> FromListDisciplinaToListDisciplinaBasico(List<Disciplina> l)
        {
            List<DTODisciplinaBasico> ret = new List<DTODisciplinaBasico>();

            foreach (Disciplina d in l)
            {

                DTODisciplinaBasico dto = new DTODisciplinaBasico(d.Id, d.Nombre);
                ret.Add(dto);
            }

            return ret;
        }
    }
}
