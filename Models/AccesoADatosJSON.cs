using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Cadeteria
{
    public class AccesoADatosJSON : IAccesoADatos
    {
        public List<Cadete> LeerCadetes(string archivo)
        {
            try
            {
                string json = File.ReadAllText(archivo);
                return JsonSerializer.Deserialize<List<Cadete>>(json);
            }
            catch 
            {
             
                return new List<Cadete>();
            }
        }

        public CadeteriaClass LeerCadeteria(string archivo)
        {
            try
            {
                string json = File.ReadAllText(archivo);
                return JsonSerializer.Deserialize<CadeteriaClass>(json);
            }
            catch 
            {
            
                return null;
            }
        }

        public void GuardarCadetes(List<Cadete> cadetes, string archivo)
        {
            try
            {
                string json = JsonSerializer.Serialize(cadetes, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(archivo, json);
            }
            catch { }
        
        }

        public void GuardarCadeteria(CadeteriaClass cadeteria, string archivo)
        {
            try
            {
                string json = JsonSerializer.Serialize(cadeteria, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(archivo, json);
            }
            catch { }
        }
    }
}
