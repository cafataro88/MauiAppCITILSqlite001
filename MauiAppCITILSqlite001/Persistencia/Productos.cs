using Dapper;
using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Productos
    {
        private readonly string _rutaBdd;

        public Productos(string nombreBdd)
        {
            _rutaBdd = BaseDatos.ObtenerRuta(nombreBdd);
            using var conexion = BaseDatos.Abrir(_rutaBdd);   // crea las tablas si no existen
        }

        public Producto Crear(string nombre, string? descripcion, decimal precio, int stock, int categoriaId)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            var nuevoId = conexion.ExecuteScalar<int>(
                "INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, CategoriaId) " +
                "VALUES (@Nombre, @Descripcion, @Precio, @Stock, @CategoriaId);" +
                "SELECT last_insert_rowid();",
                new { Nombre = nombre, Descripcion = descripcion, Precio = precio, Stock = stock, CategoriaId = categoriaId });

            return new Producto
            {
                Id = nuevoId,
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                Stock = stock,
                CategoriaId = categoriaId
            };
        }

        public List<Producto> Leer()
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Query<Producto>("SELECT * FROM Productos ORDER BY Nombre").AsList();
        }

        public Producto? LeerPorId(int id)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.QueryFirstOrDefault<Producto>(
                "SELECT * FROM Productos WHERE Id = @Id", new { Id = id });
        }

        public List<Producto> LeerPorCategoria(int categoriaId)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Query<Producto>(
                "SELECT * FROM Productos WHERE CategoriaId = @CategoriaId ORDER BY Nombre",
                new { CategoriaId = categoriaId }).AsList();
        }

        public bool Actualizar(int id, string nombre, string? descripcion, decimal precio, int stock, int categoriaId)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Execute(
                "UPDATE Productos SET Nombre = @Nombre, Descripcion = @Descripcion, " +
                "Precio = @Precio, Stock = @Stock, CategoriaId = @CategoriaId WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Descripcion = descripcion, Precio = precio, Stock = stock, CategoriaId = categoriaId }) > 0;
        }

        public bool Eliminar(int id)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Execute(
                "DELETE FROM Productos WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
