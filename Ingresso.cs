using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace switch_case___pratica_com_atividades_de_estudo
{
    public class Ingresso
    {
        public string Evento { get; set; }

        public double Preco { get; set;}

        public int Quantidade { get; set;}

        public double TotalCompra()
        {
            return Preco * Quantidade;
        }
    }
}