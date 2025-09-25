using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarroSenai;
using VeiculoSenai;

namespace MotoSenai
{
    public class Moto : Veiculo
    {
        public int ano;
        public string marca;
        public string preco;
        public Carro carrinho;
        
        public void ExibirMoto()
        {
            Console.WriteLine($"O nome da marca da moto é {marca} o ano dela de fabricação foi em {ano} e seu preço é {preco} a quantidade de rodas é {QuatDeRoda} e sua poticia de motor é {pontecial} km");
        }
    }
}
