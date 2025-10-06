using System;
using System.Collections.Generic;
using System.IO;

namespace Cadeteria
{
    public class AccesoADatosCSV : IAccesoADatos
    {
        public List<Cadete> LeerCadetes(string archivo)
        {
            var lista = new List<Cadete>();
            try
            {
                string[] lineas = File.ReadAllLines(archivo);
                for (int i = 1; i < lineas.Length; i++)
                {
                    var datos = lineas[i].Split(',');
                    int id = int.Parse(datos[0]);
                    string nombre = datos[1];
                    string direccion = datos[2];
                    string telefono = datos[3];
                    lista.Add(new Cadete(id, nombre, direccion, telefono));
                }
            }
            catch
            { }
            return lista;
        }

        public CadeteriaClass LeerCadeteria(string archivo)
        {
            try
            {
                string[] lineas = File.ReadAllLines(archivo);
                if (lineas.Length > 1)
                {
                    var datos = lineas[1].Split(',');
                    return new CadeteriaClass(datos[0], datos[1]);
                }
            }
            catch { }
            return null;
        }

        public void GuardarCadetes(List<Cadete> cadetes, string archivo)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(archivo))
                {
                    sw.WriteLine("Id,Nombre,Direccion,Telefono");
                    foreach (var c in cadetes)
                        sw.WriteLine($"{c.Id},{c.Nombre},{c.Direccion},{c.Telefono}");
                }
            }
            catch { }
        }

        public void GuardarCadeteria(CadeteriaClass cadeteria, string archivo)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(archivo))
                {
                    sw.WriteLine("Nombre,Telefono");
                    sw.WriteLine($"{cadeteria.Nombre},{cadeteria.Telefono}");
                }
            }
            catch { }
        }
    }
}