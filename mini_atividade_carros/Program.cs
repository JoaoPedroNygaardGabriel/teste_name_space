using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarroSenai;
using MotoSenai;
using VeiculoSenai;



namespace mini_atividade_carros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White; 

            Carro carro = new Carro { marca = "Eliica 8- wheeler EV", ano = 2023, preco = "R$ 2.300.000,00", QuatDeRoda = 8, pontecial = 402 };
            Moto moto = new Moto { marca = "Yamaha Niken GT", ano = 2023, preco = "R$ 73.000", QuatDeRoda = 3, pontecial = 200 };
            Veiculo veiculo = new Veiculo();
            veiculo.motinha = moto;
            veiculo.carrinhosenai = carro;
            
            veiculo.VeiculoExibir();

        }
    }
}
