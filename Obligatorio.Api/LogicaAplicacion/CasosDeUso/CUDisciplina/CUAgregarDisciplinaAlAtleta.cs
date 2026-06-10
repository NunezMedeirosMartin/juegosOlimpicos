using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUDisciplina
{
    public class CUAgregarDisciplinaAlAtleta : ICUAgregarDisciplinaAlAtleta
    {

        IRepositorioDisciplina _repoDisciplinas;
        IRepositorioAtleta _repoAtletas;

        public CUAgregarDisciplinaAlAtleta(IRepositorioDisciplina repoDisciplinas, IRepositorioAtleta repoAtletas)
        {
            _repoDisciplinas = repoDisciplinas;
            _repoAtletas = repoAtletas;
        }


        public void AgregarDisciplinaAlAtleta(int idAtleta, int idDisciplina)
        {

            Atleta atleta = _repoAtletas.FindById(idAtleta);

            Disciplina disciplina = _repoDisciplinas.FindById(idDisciplina);


            atleta.Disciplinas.Add(disciplina);
            _repoAtletas.Update(atleta);



            disciplina.Atletas.Add(atleta);
            atleta.Disciplinas.Add(disciplina);
            _repoAtletas.Update(atleta);


        }

    }
}
