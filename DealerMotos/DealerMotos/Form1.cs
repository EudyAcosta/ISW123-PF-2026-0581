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

            cmbPago.DataSource = Enum.GetValues(typeof(TipoPago));
            _ventas.StockBajo += (s, e) => lblAviso.Text = $"Stock bajo: quedan {e.Disponibles}";
            CargarDisponibles();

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

        private void CargarDisponibles()
        {
            cmbMotos.DataSource = _inventario.Where(m => m.Estado == EstadoMoto.Disponible).ToList();
            cmbMotosFin.DataSource = _inventario.Where(m => m.Estado == EstadoMoto.Disponible).ToList();
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (cmbMotos.SelectedItem is not Motocicleta moto)
            {
                MessageBox.Show("Seleccione una moto.");
                return;


            }
            var tipo = (TipoPago)cmbPago.SelectedItem!;

            try
            {
                decimal total = _ventas.Vender(moto, tipo);
                lblTotal.Text = $"Total: {total.ARd()}";
                CargarDisponibles(); MostrarMotos(_inventario);
            }

            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo vender");


            }
        }

        private CancellationTokenSource? _cts;
        private async void btnGenerar_Click(object sener, EventArgs e)
        {
            if (cmbMotosFin.SelectedItem is not Motocicleta moto)
            {
                MessageBox.Show("Seleccione una moto.");
                return;
            }

            _cts = new CancellationTokenSource();
            btnGenerar.Enabled = false;
            btnCancelar.Enabled = true;
            pbCuotas.Value = 0;

            var progreso = new Progress<int>(p => pbCuotas.Value = p);

            try
            {
                var cuotas = await GeneradorCuotas.GenerarAsync(moto, nudInicial.Value, (int)nudMeses.Value, progreso, _cts.Token);
                dgvCuotas.DataSource = cuotas;
                lblCuota.Text = $"Cutoa mensual: {cuotas[0].Monto.ARd()}";

            }

            catch (InicialInsuficienteException ex)
            {
                MessageBox.Show(ex.Message, "Inicial insuficiente");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message.Split(" (Parameter")[0], "Dato inválido");
            }
            catch (OperationCanceledException)
            {
                lblCuota.Text = "Operación cancelada.";
            }
            finally
            {
                btnGenerar.Enabled = true;
                btnCancelar.Enabled = false;
                _cts.Dispose();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();


        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            txtReporte.Text = GeneradorReportes.Generar(_inventario);
        }
    }
}
