namespace DealerMotos.Servicios;

public class StockBajoEventArgs : EventArgs
{
    public int Disponibles { get; }

    public StockBajoEventArgs(int disponibles)
    {
        Disponibles = disponibles;
    }   
}