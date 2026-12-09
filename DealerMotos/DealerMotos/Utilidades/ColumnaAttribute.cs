namespace DealerMotos.Utilidades;

[AttributeUsage(AttributeTargets.Property)]
public class ColumnaAttribute : Attribute
{
    public string Titulo { get; }

    public ColumnaAttribute(string titulo)
    {
        Titulo = titulo;
    }



}