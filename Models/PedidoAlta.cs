namespace Cadeteria.Models
{
    public class PedidoAlta
    {
        /// <summary>
        /// Observaciones del pedido (ej: "Sin mayones")
        /// </summary>
        public string Obs { get; set; }

        /// <summary>
        /// Estado incial del pedido (ej: "Pendiente")
        /// </summary>
        public string Estado { get; set; }

        /// <summary>
        /// Nombre del cliente
        /// </summary>
        public string NombreCliente { get; set; }

        /// <summary>
        /// Direccion del cliente
        /// </summary>
        public string DireccionCliente { get; set; }

        /// <summary>
        /// Telefono dell cliente
        /// </summary>
        public string TelefonoCliente { get; set; }

        /// <summary>
        /// Datos de referencia de la direccion del cliente
        /// </summary>
        public string DatosReferenciaDireccion { get; set; }

        //datos pedidos del cadete asignado
        /// <summary>
        /// Id del cadete asignado
        /// </summary>
        public int IdCadeteAsignado { get; set; }

        /// <summary>
        /// Nombre del cadete asignado
        /// </summary>
        public string NombreCadete { get; set; }

        /// <summary>
        /// Direccion del cadete asignado
        /// </summary>
        public string DireccionCadete { get; set; }

        /// <summary>
        /// Telefono del cadete asignado
        /// </summary>
        public string TelefonoCadete { get; set; }
    }
}