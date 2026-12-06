

namespace DealerMotos.Modelos;

public interface IFinanciable   
{
    decimal CalcularMontoFinanciado(decimal inicial);

    decimal CalcularCuotaMensual(decimal inicial, int meses);


}
