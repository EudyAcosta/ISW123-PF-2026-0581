using DealerMotos.Modelos;
using DealerMotos.Servicios;
using DealerMotos.Utilidades;

namespace DealerMotos
{
    public partial class Form1 : Form
    {
        private readonly Inventario _inventario = new();
        private readonly ServicioVentas _ventas;
        private readonly RegistroAvisos _registro = new();

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public Form1()
        {
            InitializeComponent();
            _ventas = new ServicioVentas(_inventario);
            _registro.Suscribir(_ventas);
            DatosEjemplo.Cargar(_inventario);
            MostrarMotos(_inventario);
        }

        private void MostrarMotos(IEnumerable<Motocicleta> motos)
        {
            dvgMotos.DataSource = motos.Select(m => new
            {
                m.Marca,
                m.Modelo,
                Precio = m.Precio.ARd(),
                Categoria = Clasificador.ClasificarPorPrecio(m.Precio),
                Estado = Clasificador.TextoEstado(m.Estado)
            }).ToList();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            MostrarMotos(_inventario.BuscarPorTexto(txtBuscar.Text));
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            MostrarMotos(_inventario.ObtenerOrdenadasPorPrecio());
        }
    }
}