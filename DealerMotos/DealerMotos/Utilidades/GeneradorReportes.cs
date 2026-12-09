using System.Globalization;
using System.Reflection;
using System.Text;
using DealerMotos.Modelos;


namespace DealerMotos.Utilidades;

public static class GeneradorReportes
{
    public static string Generar(IEnumerable<Motocicleta> motos)
    {
        var sb = new StringBuilder();
        sb.AppendLine("REPORTE DE INVENTARIO");
        sb.AppendLine(DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("es-DO")));
        sb.AppendLine();



        foreach (var moto in motos)
        {
            sb.AppendLine($"{moto.Describir()} ({Clasificador.ClasificarPorPrecio(moto.Precio)})");

            foreach (PropertyInfo prop in moto.GetType().GetProperties())
            {
                var atributo = prop.GetCustomAttribute<ColumnaAttribute>();
                if (atributo is null) continue;

                object? valor = prop.GetValue(moto);
                sb.AppendLine($"  {atributo.Titulo}: {Formatear(valor)}");
            }
            sb.AppendLine();


        }

        var conteo = new Dictionary<string, int>();
        foreach (var moto in motos)
        {
            if (conteo.ContainsKey(moto.Marca))
                conteo[moto.Marca]++;
            else
                conteo[moto.Marca] = 1;
        }

        sb.AppendLine("RESUMEN POR MARCA");
        foreach (KeyValuePair<string, int> par in conteo)
            sb.AppendLine($"  {par.Key}: {par.Value}");

        return sb.ToString();
    }


    private static string Formatear(object? valor)
    {
        if (valor is decimal d) return d.ARd();
        return valor?.ToString() ?? "";
    }
}

