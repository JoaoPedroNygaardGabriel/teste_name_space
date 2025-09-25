using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeiculoSenai;

namespace CarroSenai
{
     public class Carro : Veiculo
     {
        public string marca;
        public string preco;
        public int ano;

        public void ExibirCarro()
        {
            Console.WriteLine($"O nome da marca do carro é {marca} o seu ano de fabricação é {ano} e seu preço é {preco} sua quantidade de roda é {QuatDeRoda} e sua potencia de motor é {pontecial} km");
        }
     }
}
