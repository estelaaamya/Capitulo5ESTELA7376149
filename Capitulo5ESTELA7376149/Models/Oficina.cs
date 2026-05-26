namespace Capitulo5ESTELA7376149.Models
{
    public class Oficina
    {
        public int id { get; set; }
        public string ubicacion { get; set; } = string.Empty;
        public int cantidadMaximaEmpleados { get; set; }
        public bool atencionClientes { get; set; }
    }
}
