using System.Numerics;
using DealerMotos.Utilidades;

namespace DealerMotos.Modelos;

    public abstract class Motocicleta : IFinanciable, IComparable <Motocicleta>
{

    private const decimal PorcentajeInicialMinimo = 0.20m;
    private const int PlazoMaximoMeses = 36;
    private const decimal TasaAnual = 0.12m;

    public override string ToString() => Describir();
    
    private decimal _precio;

       [Columna("Marca")]
        public string Marca { get; set; }
        [Columna("Modelo")]
        public string Modelo { get; set; }
        [Columna("Estado")] 
        public EstadoMoto Estado { get; set; }

         [Columna("Precio")]
        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Precio), "El precio debe ser mayor que cero.");

                _precio = value;
            }
        }


    public Motocicleta(string marca, string modelo, decimal precio)
    {


        Marca = marca;
        Modelo = modelo;
        Precio = precio;
        Estado = EstadoMoto.Disponible;
    }
    
    public decimal CalcularMontoFinanciado(decimal inicial)
    {
        if (inicial < Precio * PorcentajeInicialMinimo)
            throw new InicialInsuficienteException("La inicial debe ser al menos el 20% del precio.");

        if (inicial >= Precio)
            throw new ArgumentOutOfRangeException(nameof(inicial),"La inicial no puede ser mayor o igual al precio de la motocicleta.");

        return Precio - inicial;
    }

    public decimal CalcularCuotaMensual(decimal inicial, int meses)
    {
        if (meses < 1 || meses > PlazoMaximoMeses)
            throw new ArgumentOutOfRangeException(nameof(meses), "El plazo debe estar entre 1 y 36 meses");

        decimal montoFinanciado = CalcularMontoFinanciado(inicial);
        decimal interes = montoFinanciado * TasaAnual * (meses / 12m);
        decimal total = montoFinanciado + interes;

        return total / meses;
    }

    public int CompareTo(Motocicleta? otra)
    {
        if (otra is null)
            return 1;
        return Precio.CompareTo(otra.Precio);
    }

    public abstract string Describir();
}