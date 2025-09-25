using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolaSenai
{
  public class EscolaS
    {
        public string cidade;
        public int numero;

        public void ExibirEscola()
        {
            Console.WriteLine($"Escola: Senai - Cidade: {cidade} - Número: {numero} ");
            
        }
    }
}
