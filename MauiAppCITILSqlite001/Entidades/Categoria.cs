namespace MauiAppCITILSqlite001.Entidades
{
    public class Categoria
    {
        public int Id { get; set; }                         // PK
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
