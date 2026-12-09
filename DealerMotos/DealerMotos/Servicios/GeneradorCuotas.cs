using DealerMotos.Modelos;

namespace DealerMotos.Servicios;

public static class  GeneradorCuotas
{
    public static async Task<List<CuotaFinanciamiento>> GenerarAsync(
        Motocicleta moto,
        decimal inicial,
        int meses,
        IProgress<int>? progreso,
        CancellationToken cancelacion)
    {
        decimal cuota = moto.CalcularCuotaMensual(inicial, meses);
        var lista = new List<CuotaFinanciamiento>();
        for (int i = 1; i <= meses; i++)
        {
            cancelacion.ThrowIfCancellationRequested();
            await Task.Delay(100, cancelacion);
            lista.Add(new CuotaFinanciamiento(i, cuota));
            progreso?.Report(i * 100 / meses);
        }

        return lista;
    }
}