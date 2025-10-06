
using System.Text.Json;
using Cadeteria;

namespace Cadeteria.Data
{
    public class AccesoADatosPedidos
    {
        private const string FilePath = "Data/Pedidos.json";
        private static readonly object _lock = new();
        //List<Productos>Obtener()
        public List<Pedido> Obtener()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Pedido>();
            }
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
        }
        //void Guardar(List<Pedidos> Pedidos)
        public void Guardar(List<Pedido> pedidos)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(pedidos, options);
            File.WriteAllText(FilePath, json);
        }
    }

}