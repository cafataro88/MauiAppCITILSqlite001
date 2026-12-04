namespace MauiAppCITILSqlite001.Entidades
{
    public class Producto
    {
        public int Id { get; set; }                         // PK
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }                 // decimal: adecuado para dinero
        public int Stock { get; set; }
        public int CategoriaId { get; set; }                // FK -> Categorias.Id
    }
}
