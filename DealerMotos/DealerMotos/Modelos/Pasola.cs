using DealerMotos.Utilidades;
namespace DealerMotos.Modelos;

public class Pasola : Motocicleta
{
    [Columna("Baul (L)")]   
    public int CapacidadBaul { get; set; }

    public Pasola(string marca, string modelo, decimal precio, int capacidadBaul)
        : base(marca, modelo, precio)
    {
        CapacidadBaul = capacidadBaul;
    }

    public override string Describir()
    {
        return $"Pasola {Marca} {Modelo} con capacidad de baul {CapacidadBaul}L";
    }


}