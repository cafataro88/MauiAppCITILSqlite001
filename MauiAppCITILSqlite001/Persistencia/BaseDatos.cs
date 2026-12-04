using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppCITILSqlite001.Persistencia
{
    /// <summary>
    /// Punto único para abrir conexiones y crear las tablas.
    /// Cada operación abre y cierra su conexión (using); Microsoft.Data.Sqlite
    /// reutiliza las conexiones internamente (pool), así que es eficiente.
    /// </summary>
    internal static class BaseDatos
    {
        private static readonly HashSet<string> _inicializadas = new();
        private static readonly object _candado = new();

        public static string ObtenerRuta(string nombreBdd) =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

        public static SqliteConnection Abrir(string rutaBdd)
        {
            // "Foreign Keys=True" activa la verificación de claves foráneas en SQLite
            var conexion = new SqliteConnection($"Data Source={rutaBdd};Foreign Keys=True");
            conexion.Open();
            Inicializar(conexion, rutaBdd);
            return conexion;
        }

        private static void Inicializar(SqliteConnection conexion, string rutaBdd)
        {
            lock (_candado)
            {
                if (_inicializadas.Contains(rutaBdd))
                    return;

                conexion.Execute(
                    @"CREATE TABLE IF NOT EXISTS Categorias (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre      TEXT NOT NULL,
                        Descripcion TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Productos (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre      TEXT NOT NULL,
                        Descripcion TEXT,
                        Precio      REAL NOT NULL,
                        Stock       INTEGER NOT NULL,
                        CategoriaId INTEGER NOT NULL
                                    REFERENCES Categorias(Id) ON DELETE RESTRICT
                    );");

                _inicializadas.Add(rutaBdd);
            }
        }
    }
}
