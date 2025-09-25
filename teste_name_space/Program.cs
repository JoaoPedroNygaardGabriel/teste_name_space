using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using alunosenai;
using ProfessorSenai;
using EscolaSenai;

namespace senai
{
    internal class Program
    {
        static void Main(string[] args)
        {
           AlunoS alu = new AlunoS ();
            Console.ForegroundColor = ConsoleColor.Green;
           ProfessorS prof = new ProfessorS {nome = "Gabriel", idade = 27, materia = "CS:GO", cidade = "São João da boa vista", numero = 592};
            prof.alunos = alu;
            alu.Nome = "André";
            alu.Idade = 28;
            alu.especialidade = "Banco de dados";
            prof.ExibirP();           
        }

    }
}
