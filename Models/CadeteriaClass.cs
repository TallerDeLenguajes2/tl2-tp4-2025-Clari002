

using System.Collections.Generic;
using System.Linq;

namespace Cadeteria
{
    public class CadeteriaClass
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public List<Cadete> ListadoCadetes { get; set; }
        public List<Pedido> ListadoPedidos { get; set; }

        public CadeteriaClass(string nombre, string telefono)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
        }


        public void AgregarCadete(Cadete cadete)
        {
            ListadoCadetes.Add(cadete);
        }

        public string AsignarCadeteAPedido(int idCadete, int numeroPedido)
        {
            Pedido? pedido = ListadoPedidos.Find(p => p.Numero == numeroPedido);
            Cadete ?cadete = ListadoCadetes.Find(c => c.Id == idCadete);

            if (pedido != null && cadete != null)
            {
                pedido.CadeteAsignado = cadete;
                return $"Pedido {numeroPedido} asignado a {cadete.Nombre}";

            }
            else
            {
                return "Pedido o cadete no encontrado";
            }
        }

        public double JornalACobrar(int idCadete)
        {
            Cadete? cadete = ListadoCadetes.Find(c => c.Id == idCadete);
            if (cadete is null)
            {
                return 0;
            }
            int cantPedidos = ListadoPedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == idCadete);
            return cantPedidos * 500;
        }


        public List<string> Informe()
        {
            List<string> reporte = new List<string>();
            double total = 0;

            foreach (var c in ListadoCadetes)
            {
                double jornal = JornalACobrar(c.Id);
                int pedidos = ListadoPedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == c.Id);
                reporte.Add($"{c.Nombre} hizo {pedidos} pedidos. Jornal: ${jornal}");
                total += jornal;
            }
            reporte.Add($"Total a pagar: ${total}");
            return reporte;
        }

        public void AgregarListaCadetes(List<Cadete> listaCadetes)
        {
            ListadoCadetes.AddRange(listaCadetes);
        }
        public void AgregarListaPedidos(List<Pedido> listaPedidos)
        {
            ListadoPedidos.AddRange(listaPedidos);
        }
        public void DarAltaPedido(Pedido nuevoPedido)
        {
            if (nuevoPedido != null)
            {
                //autoincremento el numero del pedido
                int nuevoNumero = ListadoPedidos.Count > 0 ? ListadoPedidos.Max(p => p.Numero) + 1 : 1;
                nuevoPedido.Numero = nuevoNumero;

        
                ListadoPedidos.Add(nuevoPedido);
            }
        }
    }
}
