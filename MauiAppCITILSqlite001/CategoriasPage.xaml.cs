using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001;

public partial class CategoriasPage : ContentPage
{
    private const string NombreBdd = "inventario.db";

    private readonly Categorias categorias = new(NombreBdd);
    private readonly Productos productos = new(NombreBdd);

    // Categoría cargada actualmente en pantalla (null = ninguna)
    private int? categoriaActualId;

    public CategoriasPage()
    {
        InitializeComponent();
    }

    // Se ejecuta cada vez que la página se muestra, incluso al volver de ProductosPage
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarProductos();
    }

    private void CargarProductos()
    {
        lstProductos.ItemsSource = categoriaActualId is int id
            ? productos.LeerPorCategoria(id)
            : null;
    }

    private bool LeerId(out int id) =>
        int.TryParse(txtId.Text?.Trim(), out id) && id > 0;

    private Task Alerta(string titulo, string mensaje) =>
        DisplayAlertAsync(titulo, mensaje, "OK");

    private void LimpiarFormulario()
    {
        txtId.Text = string.Empty;
        txtNombre.Text = string.Empty;
        txtDescripcion.Text = string.Empty;
        categoriaActualId = null;
        CargarProductos();
    }

    private async void cmdConsultar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!LeerId(out var id))
            {
                await Alerta("Validación", "Ingrese un Id válido.");
                return;
            }

            var categoria = categorias.LeerPorId(id);
            if (categoria is null)
            {
                categoriaActualId = null;
                CargarProductos();
                await Alerta("Error", "Categoría no encontrada.");
                return;
            }

            txtNombre.Text = categoria.Nombre;
            txtDescripcion.Text = categoria.Descripcion;
            categoriaActualId = categoria.Id;
            CargarProductos();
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
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await Alerta("Validación", "El nombre es obligatorio.");
                return;
            }

            var nueva = categorias.Crear(txtNombre.Text.Trim(), txtDescripcion.Text?.Trim());
            txtId.Text = nueva.Id.ToString();
            categoriaActualId = nueva.Id;
            CargarProductos();
            await Alerta("Proceso OK", "Categoría insertada correctamente.");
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
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await Alerta("Validación", "El nombre es obligatorio.");
                return;
            }

            if (categorias.Actualizar(id, txtNombre.Text.Trim(), txtDescripcion.Text?.Trim()))
                await Alerta("Proceso OK", "Categoría actualizada correctamente.");
            else
                await Alerta("Error", "Categoría no encontrada.");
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

            // Evita dejar productos huérfanos
            if (categorias.TieneProductos(id))
            {
                await Alerta("No permitido",
                    "La categoría tiene productos. Elimínelos o cámbielos de categoría primero.");
                return;
            }

            var confirmar = await DisplayAlertAsync("Confirmar",
                "¿Desea eliminar esta categoría?", "Sí", "No");
            if (!confirmar)
                return;

            if (categorias.Eliminar(id))
            {
                LimpiarFormulario();
                await Alerta("Proceso OK", "Categoría eliminada correctamente.");
            }
            else
            {
                await Alerta("Error", "Categoría no encontrada.");
            }
        }
        catch (Exception ex)
        {
            await Alerta("Error", ex.Message);
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e) => LimpiarFormulario();

    private async void lstProductos_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Al limpiar la selección el evento vuelve a dispararse sin elemento: se ignora
        if (e.CurrentSelection.FirstOrDefault() is not Producto producto)
            return;

        // Reinicia la selección para poder tocar el mismo producto otra vez
        lstProductos.SelectedItem = null;
        await Navigation.PushAsync(new ProductosPage(producto, NombreBdd));
    }

    private async void cmdNuevoProducto_Clicked(object? sender, EventArgs e)
    {
        // Si hay una categoría cargada, se preselecciona en el nuevo producto
        await Navigation.PushAsync(new ProductosPage(null, NombreBdd, categoriaActualId));
    }
}
