namespace DealerMotos.Servicios;

public class RegistroAvisos
{
    private readonly List<string> _mensajes = new();

    public IReadOnlyList<string> Mensajes => _mensajes;

    public void Suscribir(ServicioVentas ventas)

    {
        ventas.StockBajo += AlStockBajo;

    }

    private void AlStockBajo(object? sender, StockBajoEventArgs e)
    {
        string mensaje = $" Aviso: El stock de motos disponibles es bajo. Quedan {e.Disponibles} unidades.";
        _mensajes.Add(mensaje);
    }


}