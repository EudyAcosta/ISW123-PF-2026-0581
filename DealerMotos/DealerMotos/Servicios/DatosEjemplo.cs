using DealerMotos.Modelos;

namespace DealerMotos.Servicios;

public static class DatosEjemplo
{
    public static void Cargar(Inventario inventario)
    {
        inventario.AgregarMoto(new Moto("Honda", "CB190", 185000m, 190));
        inventario.AgregarMoto(new Moto("Honda", "CB125", 110000m, 125));
        inventario.AgregarMoto(new Moto("Yamaha", "FZ", 120000m, 150));
        inventario.AgregarMoto(new Moto("Suzuki", "GN125", 95000m, 125));
        inventario.AgregarMoto(new Pasola("Yamaha", "NMAX", 150000m, 25));

    }
}