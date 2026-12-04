using System.Globalization;
using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001;

public partial class ProductosPage : ContentPage
{
    private readonly Productos productos;
    private readonly List<Categoria> listaCategorias;

    /// <param name="producto">Producto a editar, o null para uno nuevo.</param>
    /// <param name="categoriaId">Categoría a preseleccionar en un producto nuevo (opcional).</param>
    public ProductosPage(Producto? producto, string nombreBdd, int? categoriaId = null)
    {
        InitializeComponent();

        productos = new Productos(nombreBdd);
        listaCategorias = new Categorias(nombreBdd).Leer();
        pickerCategoria.ItemsSource = listaCategorias;

        if (producto is not null)
            MostrarProducto(producto);                   // modo edición
        else
            SeleccionarCategoria(categoriaId);           // modo nuevo registro
    }

    // ---------- utilidades ----------

    private void MostrarProducto(Producto p)
    {
        txtId.Text = p.Id.ToString();
        txtNombre.Text = p.Nombre;
        txtDescripcion.Text = p.Descripcion;
        txtPrecio.Text = p.Precio.ToString("0.00", CultureInfo.InvariantCulture);
        txtStock.Text = p.Stock.ToString();
        SeleccionarCategoria(p.CategoriaId);
    }

    private void SeleccionarCategoria(int? categoriaId) =>
        pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == categoriaId);

    private void LimpiarFormulario()
    {
        txtId.Text = string.Empty;
        txtNombre.Text = string.Empty;
        txtDescripcion.Text = string.Empty;
        txtPrecio.Text = string.Empty;
        txtStock.Text = string.Empty;
        pickerCategoria.SelectedItem = null;
    }

    private bool LeerId(out int id) =>
        int.TryParse(txtId.Text?.Trim(), out id) && id > 0;

    // Acepta "1.75" o "1,75" sin importar la configuración regional del celular
    private static bool LeerPrecio(string? texto, out decimal precio)
    {
        var normalizado = texto?.Trim().Replace(',', '.');
        return decimal.TryParse(normalizado, NumberStyles.AllowDecimalPoint,
                                CultureInfo.InvariantCulture, out precio);
    }

    private Task Alerta(string titulo, string mensaje) =>
        DisplayAlertAsync(titulo, mensaje, "OK");

    /// <summary>Valida el formulario. Devuelve un mensaje de error o null si todo está bien.</summary>
    private string? Validar(out decimal precio, out int stock, out Categoria? categoria)
    {
        precio = 0;
        stock = 0;
        categoria = pickerCategoria.SelectedItem as Categoria;

        if (string.IsNullOrWhiteSpace(txtNombre.Text))
            return "El nombre es obligatorio.";
        if (!LeerPrecio(txtPrecio.Text, out precio) || precio < 0)
            return "Ingrese un precio válido (ej.: 1.75).";
        if (!int.TryParse(txtStock.Text?.Trim(), out stock) || stock < 0)
            return "Ingrese un stock válido (entero, 0 o mayor).";
        if (categoria is null)
            return "Seleccione una categoría.";
        return null;
    }

    // ---------- eventos ----------

    private async void cmdConsultar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!LeerId(out var id))
            {
                await Alerta("Validación", "Ingrese un Id válido.");
                return;
            }

            var producto = productos.LeerPorId(id);
            if (producto is null)
                await Alerta("Error", "Producto no encontrado.");
            else
                MostrarProducto(producto);
        }
        catch (Exception ex)
        {
            await Alerta("Error", ex.Message);
        }
    }

    private async void cmdInsertar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            var error = Validar(out var precio, out var stock, out var categoria);
            if (error is not null)
            {
                await Alerta("Validación", error);
                return;
            }

            var nuevo = productos.Crear(txtNombre.Text.Trim(), txtDescripcion.Text?.Trim(),
                                        precio, stock, categoria!.Id);
            txtId.Text = nuevo.Id.ToString();
            await Alerta("Proceso OK", "Producto insertado correctamente.");
        }
        catch (Exception ex)
        {
            await Alerta("Error", ex.Message);
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!LeerId(out var id))
            {
                await Alerta("Validación", "Ingrese un Id válido.");
                return;
            }

            var error = Validar(out var precio, out var stock, out var categoria);
            if (error is not null)
            {
                await Alerta("Validación", error);
                return;
            }

            if (productos.Actualizar(id, txtNombre.Text.Trim(), txtDescripcion.Text?.Trim(),
                                     precio, stock, categoria!.Id))
                await Alerta("Proceso OK", "Producto actualizado correctamente.");
            else
                await Alerta("Error", "Producto no encontrado.");
        }
        catch (Exception ex)
        {
            await Alerta("Error", ex.Message);
        }
    }

    private async void cmdEliminar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!LeerId(out var id))
            {
                await Alerta("Validación", "Ingrese un Id válido.");
                return;
            }

            var confirmar = await DisplayAlertAsync("Confirmar",
                "¿Desea eliminar este producto?", "Sí", "No");
            if (!confirmar)
                return;

            if (productos.Eliminar(id))
            {
                LimpiarFormulario();
                await Alerta("Proceso OK", "Producto eliminado correctamente.");
            }
            else
            {
                await Alerta("Error", "Producto no encontrado.");
            }
        }
        catch (Exception ex)
        {
            await Alerta("Error", ex.Message);
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        // Al volver, CategoriasPage.OnAppearing recarga la lista automáticamente
        await Navigation.PopAsync();
    }
}
