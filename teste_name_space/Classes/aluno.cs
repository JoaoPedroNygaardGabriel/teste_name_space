using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alunosenai
{
    public class AlunoS
    {
        public string Nome;
        public int Idade;
        public string especialidade;

        public void ixibirAluno()
        {
            Console.WriteLine($"Nome: {Nome} - Idade: {Idade} - Especialidade: {especialidade}");
        }
    }
}
