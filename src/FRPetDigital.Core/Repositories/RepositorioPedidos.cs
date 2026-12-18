using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using FRPetDigital.Core.Models;

namespace FRPetDigital.Core.Repositories
{
    public class RepositorioPedidos
    {
        private readonly SQLiteAsyncConnection _db;

        public RepositorioPedidos()
        {
            _db = BaseDatosLocal.ObtenerConexion();
        }

        public Task<int> GuardarAsync(PedidoDomicilio p) => _db.InsertAsync(p);

        public Task<int> ActualizarAsync(PedidoDomicilio p) =>
            _db.ExecuteAsync(
                "UPDATE PedidoDomicilio SET ClienteNombre=?, Subtotal=?, DistanciaKm=?, EsNocturno=?, " +
                "Domicilio=?, TotalPedido=?, NotasEntrega=? WHERE Id=?",
                p.ClienteNombre, p.Subtotal, p.DistanciaKm, p.EsNocturno ? 1 : 0,
                p.Domicilio, p.TotalPedido, p.NotasEntrega, p.Id);

        public Task<int> EliminarAsync(int id) =>
            _db.ExecuteAsync("DELETE FROM PedidoDomicilio WHERE Id = ?", id);

        public Task<List<PedidoConCategoria>> ListarConCategoriaAsync(string filtro = "") =>
            _db.QueryAsync<PedidoConCategoria>(
                "SELECT p.Id, p.ClienteNombre, c.Nombre AS Categoria, p.TotalPedido, p.FechaRegistro " +
                "FROM PedidoDomicilio p INNER JOIN CategoriaProducto c ON p.CategoriaId = c.Id " +
                "WHERE p.ClienteNombre LIKE ? ORDER BY p.FechaRegistro DESC", $"%{filtro}%");

        public Task<int> ContarPedidosAsync() =>
            _db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM PedidoDomicilio");
    }
}
