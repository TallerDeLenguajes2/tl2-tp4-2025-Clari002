using System.Text.Json;
using Cadeteria;

namespace Cadeteria.Data
{
    public class AccesoADatosCadeteria
    {
        private const string FilePath = "Data/Cadeteria.json";
        private static readonly object _lock = new();


        //Cadeteria Obtener()
        public CadeteriaClass Obtener()
        {
            if (!File.Exists(FilePath))
            {
                return new CadeteriaClass("Sin nombre", "Sin telefono");
            }
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<CadeteriaClass>(json) ?? new CadeteriaClass("Sin nombre", "Sin telefono");
        }


    }

}