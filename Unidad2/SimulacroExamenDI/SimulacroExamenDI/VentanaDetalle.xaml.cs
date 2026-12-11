using System.Windows;

namespace SimulacroExamenDI
{
    public partial class VentanaDetalle : Window
    {
        private readonly Reparacion _reparacion;

        public VentanaDetalle(Reparacion reparacion)
        {
            InitializeComponent();
            _reparacion = reparacion;
            this.DataContext = _reparacion;

            // Precargar los controles editables con los valores actuales del objeto
            cbEstado.Text = _reparacion.Estado;
            txtNotas.Text = _reparacion.NotasTecnicas;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string estadoElegido = cbEstado.Text;

            if (estadoElegido == "Esperando pieza" && string.IsNullOrWhiteSpace(txtNotas.Text))
            {
                MessageBox.Show(
                    "Si el estado es 'Esperando pieza', debes indicar qué pieza falta en las notas técnicas.",
                    "Validación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            _reparacion.Estado = estadoElegido;
            _reparacion.NotasTecnicas = txtNotas.Text.Trim();

            this.DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
