namespace DealerMotos.Utilidades;

public static class Extensiones
{
    public static string ARd(this decimal valor)
    {
        return "RD$ " + valor.ToString("N2", new System.Globalization.CultureInfo("es-DO"));
    }

    public static bool ContieneSinMayusculas(this string texto, string subcadena)
    {
        return texto.Contains(subcadena, StringComparison.OrdinalIgnoreCase);
    }
}
