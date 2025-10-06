using System;

namespace Cadeteria
{
    public class Pedido
    {
         public int Numero { get; set; }
        public string Obs { get; set; }
        public Cliente Cliente { get; set; }
        public string Estado { get; set; }
        public Cadete CadeteAsignado { get; set; }

        public Pedido()
        {
            
        }

        public Pedido(int numero, string obs, Cliente cliente, string estado)
        {
            Numero = numero;
            Obs = obs;
            Cliente = cliente;
            Estado = estado;
            CadeteAsignado = null;
        }
    }
}
   
