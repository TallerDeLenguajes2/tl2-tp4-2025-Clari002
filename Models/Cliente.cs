using System;

namespace Cadeteria
{
    public class Cliente
    {
        public int Numero { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string DatosReferenciaDireccion { get; set; }

        public Cliente()
        {
            
        }
        public Cliente(int numero, string nombre, string direccion, string telefono, string datosReferenciaDireccion)
        {
            Numero = numero;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            DatosReferenciaDireccion = datosReferenciaDireccion;
        }

        public string VerDireccionCliente()
        {
            return Direccion;
        }

        public string VerDatosCliente()
        {
            return $"Nombre: {Nombre}, Telefono: {Telefono}, Referencia: {DatosReferenciaDireccion}";

        }
    }
}