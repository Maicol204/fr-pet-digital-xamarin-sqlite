using SQLite;
using Xamarin.Forms;
using FRPetDigital.Core.Models;
using FRPetDigital.Core.Services;

namespace FRPetDigital.Core.Repositories
{
    public class BaseDatosLocal
    {
        private static SQLiteAsyncConnection _instancia;

        public static SQLiteAsyncConnection ObtenerConexion()
        {
            if (_instancia == null)
            {
                string ruta = DependencyService.Get<IRutaBaseDatosService>().ObtenerRutaArchivo("frpetdigital.db3");
                _instancia = new SQLiteAsyncConnection(ruta);
                InicializarEsquemaAsync(_instancia).Wait();
            }
            return _instancia;
        }

        private static async System.Threading.Tasks.Task InicializarEsquemaAsync(SQLiteAsyncConnection db)
        {
            await db.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS CategoriaProducto (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL UNIQUE
            );");

            await db.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS PedidoDomicilio (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ClienteNombre TEXT NOT NULL,
                CategoriaId INTEGER NOT NULL,
                Subtotal REAL NOT NULL CHECK(Subtotal >= 0),
                DistanciaKm REAL NOT NULL CHECK(DistanciaKm >= 0 AND DistanciaKm <= 30),
                EsNocturno INTEGER NOT NULL CHECK(EsNocturno IN (0,1)),
                Domicilio REAL NOT NULL,
                TotalPedido REAL NOT NULL,
                FechaRegistro TEXT NOT NULL,
                FOREIGN KEY (CategoriaId) REFERENCES CategoriaProducto(Id)
            );");

            try
            {
                await db.ExecuteAsync("ALTER TABLE PedidoDomicilio ADD COLUMN NotasEntrega TEXT NOT NULL DEFAULT '';");
            }
            catch { /* Columna ya existe tras migración v1 -> v2 */ }
        }
    }
}
