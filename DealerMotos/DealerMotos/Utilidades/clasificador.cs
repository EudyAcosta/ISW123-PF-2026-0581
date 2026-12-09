using DealerMotos.Modelos;

namespace DealerMotos.Utilidades;

public static class Clasificador
{
    public static string ClasificarPorPrecio(decimal precio)
    {
        return precio switch
        {
            < 100000m => "Económica",
            >= 100000m and < 180000m => "Gama media",
            >= 180000m => "Premium"

        };
    }

    public static string TextoEstado(EstadoMoto estado)
    {
        return estado switch
        {
            EstadoMoto.Disponible => "En venta",
            EstadoMoto.Vendida => "Ya vendida",
            EstadoMoto.Reservada => "Apartada por un cliente",
            _ => "desconocido"

        };




    }
   }




