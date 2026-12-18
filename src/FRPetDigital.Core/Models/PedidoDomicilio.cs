using SQLite;

namespace FRPetDigital.Core.Models
{
    [Table("PedidoDomicilio")]
    public class PedidoDomicilio
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string ClienteNombre { get; set; }
        public int CategoriaId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DistanciaKm { get; set; }
        public bool EsNocturno { get; set; }
        public decimal Domicilio { get; set; }
        public decimal TotalPedido { get; set; }
        public string FechaRegistro { get; set; }
        public string NotasEntrega { get; set; } = string.Empty;
    }

    [Table("CategoriaProducto")]
    public class CategoriaProducto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [Unique]
        public string Nombre { get; set; }
    }

    public class ResumenDia
    {
        public int Cantidad { get; set; }
        public int Gratuitos { get; set; }
        public decimal SumaDomicilios { get; set; }
        public decimal Promedio { get; set; }
    }

    public class PedidoConCategoria
    {
        public int Id { get; set; }
        public string ClienteNombre { get; set; }
        public string Categoria { get; set; }
        public decimal TotalPedido { get; set; }
        public string FechaRegistro { get; set; }
    }
}
