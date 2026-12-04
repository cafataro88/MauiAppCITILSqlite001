using Dapper;
using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Categorias
    {
        private readonly string _rutaBdd;

        public Categorias(string nombreBdd)
        {
            _rutaBdd = BaseDatos.ObtenerRuta(nombreBdd);
            using var conexion = BaseDatos.Abrir(_rutaBdd);   // crea las tablas si no existen
        }

        public Categoria Crear(string nombre, string? descripcion)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            var nuevoId = conexion.ExecuteScalar<int>(
                "INSERT INTO Categorias (Nombre, Descripcion) VALUES (@Nombre, @Descripcion);" +
                "SELECT last_insert_rowid();",
                new { Nombre = nombre, Descripcion = descripcion });

            return new Categoria { Id = nuevoId, Nombre = nombre, Descripcion = descripcion };
        }

        public List<Categoria> Leer()
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Query<Categoria>("SELECT * FROM Categorias ORDER BY Nombre").AsList();
        }

        public Categoria? LeerPorId(int id)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.QueryFirstOrDefault<Categoria>(
                "SELECT * FROM Categorias WHERE Id = @Id", new { Id = id });
        }

        public bool Actualizar(int id, string nombre, string? descripcion)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Execute(
                "UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Descripcion = descripcion }) > 0;
        }

        /// <summary>Indica si la categoría tiene productos asociados.</summary>
        public bool TieneProductos(int id)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Productos WHERE CategoriaId = @Id", new { Id = id }) > 0;
        }

        public bool Eliminar(int id)
        {
            using var conexion = BaseDatos.Abrir(_rutaBdd);
            return conexion.Execute(
                "DELETE FROM Categorias WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
