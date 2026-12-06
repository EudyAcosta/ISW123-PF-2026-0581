

namespace DealerMotos.Servicios;

public class Repositorio <T> where T : class
{
    private readonly List<T> _elementos = new();

    public void Agregar(T elemento)
    {
        _elementos.Add(elemento);
    }
    public bool Eliminar(T elemento)
    {
        return _elementos.Remove(elemento);
    }
    public IReadOnlyList<T> ObtenerTodos()
    {
        return _elementos.AsReadOnly();
    }
    public List<T> Buscar(Func<T, bool> criterio)
    {
        return _elementos.Where(criterio).ToList();
    }

}
