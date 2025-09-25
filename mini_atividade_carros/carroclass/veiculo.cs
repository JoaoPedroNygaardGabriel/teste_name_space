using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarroSenai;
using MotoSenai;

namespace VeiculoSenai
{
    public class Veiculo
    {
        public int QuatDeRoda;
        public int pontecial;
        public Moto motinha;
        public Carro carrinhosenai;
        public void VeiculoExibir()
        {
           carrinhosenai.ExibirCarro();
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            motinha.ExibirMoto();
        }
    }
}
