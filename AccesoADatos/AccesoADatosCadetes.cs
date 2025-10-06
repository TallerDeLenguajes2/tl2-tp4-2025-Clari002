using System.Text.Json;
using Cadeteria;

namespace Cadeteria.Data
{
    public class AccesoADatosCadetes
    {
        private const string FilePath = "Data/Cadetes.json";
        private static readonly object _lock = new();

        public List<Cadete> Obtener()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Cadete>();
            }
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>();
        }
        //List<cadete>Obtener()
    }

}