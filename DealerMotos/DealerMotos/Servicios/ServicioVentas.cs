using DealerMotos.Modelos;


namespace DealerMotos.Servicios;

public class ServicioVentas
{
    private const int StockMinimo = 3;
    private const decimal DescuentoContado = 0.05m;

    private readonly Inventario _inventario;

    public event EventHandler<StockBajoEventArgs>? StockBajo;

    public ServicioVentas(Inventario inventario)
    {
        _inventario = inventario;
    }
    public decimal Vender(Motocicleta moto, TipoPago tipoPago)
    {

        if (moto.Estado != EstadoMoto.Disponible)

            throw new InvalidOperationException("La moto no está disponible para la venta.");




        decimal total = moto.Precio;

        if (tipoPago == TipoPago.Contado)
            total = total - total * DescuentoContado;

        moto.Estado = EstadoMoto.Vendida;

        int disponible = _inventario.Count(m => m.Estado == EstadoMoto.Disponible);
        if (disponible < StockMinimo)
        {
            StockBajo?.Invoke(this, new StockBajoEventArgs(disponible));
        }
        
        return total;

    }

}

