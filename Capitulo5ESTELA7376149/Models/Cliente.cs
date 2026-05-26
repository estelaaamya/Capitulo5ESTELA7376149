namespace Capitulo5ESTELA7376149.Models
{
    public class Cliente
    {
        public int id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string telefono { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public int cantidadCompras { get; set; }
    }
}
