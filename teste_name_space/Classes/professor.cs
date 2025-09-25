using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EscolaSenai;
using alunosenai;
namespace ProfessorSenai
{
    public class ProfessorS : EscolaS
    {
        public string nome;
        public int idade;
        public string materia;
        public AlunoS alunos;

        public void ExibirP()
        {
            Console.WriteLine($"Nome: {nome} - idade {idade} - matéria: {materia}");
            alunos.ixibirAluno();
            ExibirEscola();
            
        }

       
    }

}
