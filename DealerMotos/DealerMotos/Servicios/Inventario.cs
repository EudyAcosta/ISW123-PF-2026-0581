using System.Collections;
using DealerMotos.Modelos;
using DealerMotos.Utilidades;

namespace DealerMotos.Servicios;

public class Inventario : IEnumerable<Motocicleta>
{
    private readonly Repositorio<Motocicleta> _repositorio;
    public Inventario()
    {
        _repositorio = new Repositorio<Motocicleta>();
    }
    public void AgregarMoto(Motocicleta moto)
    {
        _repositorio.Agregar(moto);
    }

    public List<Motocicleta> BuscarPorTexto(string texto)
    {
        return _repositorio.Buscar(m => m.Marca.ContieneSinMayusculas(texto) || m.Modelo.ContieneSinMayusculas(texto));
    }

    public List<Motocicleta> ObtenerOrdenadasPorPrecio()
    {
        var copia = new List<Motocicleta>(_repositorio.ObtenerTodos());
        copia.Sort();
        return copia;
    }

    public Dictionary<string, int> ContarPorMarca()
    {
        var conteo = new Dictionary<string, int>();

        foreach (var moto in this)
        {
            if (conteo.ContainsKey(moto.Marca))
            {
                conteo[moto.Marca]++;
            }
            else
            {
                conteo[moto.Marca] = 1;
            }

        }

        return conteo;
    }

    public IEnumerator<Motocicleta> GetEnumerator()
    {
        return _repositorio.ObtenerTodos().GetEnumerator(); 
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}