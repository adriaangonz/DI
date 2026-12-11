using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SimulacroExamenDI
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Reparacion> listaPendientes = new ObservableCollection<Reparacion>();
        private readonly ObservableCollection<Reparacion> listaFinalizadas = new ObservableCollection<Reparacion>();

        public MainWindow()
        {
            InitializeComponent();
            lvPendientes.ItemsSource = listaPendientes;
            lvFinalizadas.ItemsSource = listaFinalizadas;
        }

        // --- PARTE 2: Eventos de controles y protección inicial ---

        private void slUrgencia_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Se dispara durante InitializeComponent() antes de crear pbUrgencia y lblUrgencia
            if (pbUrgencia == null || lblUrgencia == null) return;

            int nivel = (int)slUrgencia.Value;
            pbUrgencia.Value = nivel;
            lblUrgencia.Content = $"Nivel: {nivel} / 5";
        }

        private void TipoReparacion_Checked(object sender, RoutedEventArgs e)
        {
            if (lblAvisoGarantia == null) return;

            lblAvisoGarantia.Visibility = (rbGarantia.IsChecked == true)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // --- PARTE 3: Validación y Alta en ListView ---

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("El nombre del cliente no puede estar vacío.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbDispositivo.SelectedItem is not ComboBoxItem dispositivoItem)
            {
                MessageBox.Show("Debes seleccionar un dispositivo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpFecha.SelectedDate == null || dpFecha.SelectedDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Debes elegir una fecha válida (no puede ser mayor que hoy).", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (rbNormal.IsChecked != true && rbGarantia.IsChecked != true)
            {
                MessageBox.Show("Debes seleccionar si la reparación es Normal o Garantía.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Reparacion nueva = new Reparacion
            {
                Cliente = txtCliente.Text.Trim(),
                Dispositivo = dispositivoItem.Content?.ToString() ?? "",
                FechaEntrada = dpFecha.SelectedDate.Value.Date,
                Urgencia = (int)slUrgencia.Value,
                EsGarantia = rbGarantia.IsChecked == true
            };

            listaPendientes.Add(nueva);
            ActualizarContadores();
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtCliente.Clear();
            cbDispositivo.SelectedIndex = -1;
            dpFecha.SelectedDate = null;
            rbNormal.IsChecked = false;
            rbGarantia.IsChecked = false;
            lblAvisoGarantia.Visibility = Visibility.Collapsed;
            slUrgencia.Value = 1;
        }

        private void ActualizarContadores()
        {
            lblTotalPendientes.Content = listaPendientes.Count.ToString();
            lblTotalFinalizadas.Content = listaFinalizadas.Count.ToString();
        }

        // --- PARTE 4: ListView — Filtrar y Eliminar ---

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            ICollectionView vista = CollectionViewSource.GetDefaultView(lvPendientes.ItemsSource);
            if (vista == null) return;

            string filtro = txtBuscar.Text.Trim();
            vista.Filter = obj =>
            {
                if (string.IsNullOrEmpty(filtro)) return true;
                if (obj is Reparacion r)
                {
                    return r.Cliente.Contains(filtro, StringComparison.OrdinalIgnoreCase);
                }
                return false;
            };
            vista.Refresh();
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lvPendientes.SelectedItem is not Reparacion sel)
            {
                MessageBox.Show("Selecciona una reparación de la lista para eliminarla.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult res = MessageBox.Show(
                $"¿Seguro que quieres eliminar la reparación de {sel.Cliente}?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (res == MessageBoxResult.Yes)
            {
                listaPendientes.Remove(sel);
                ActualizarContadores();
            }
        }

        // --- PARTE 5: Ventana secundaria y mover entre ListViews ---

        private void btnVerEditar_Click(object sender, RoutedEventArgs e)
        {
            if (lvPendientes.SelectedItem is not Reparacion sel)
            {
                MessageBox.Show("Selecciona una reparación para ver o editar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            VentanaDetalle detalle = new VentanaDetalle(sel)
            {
                Owner = this
            };

            if (detalle.ShowDialog() == true)
            {
                lvPendientes.Items.Refresh();
            }
        }

        private void btnFinalizar_Click(object sender, RoutedEventArgs e)
        {
            if (lvPendientes.SelectedItem is not Reparacion sel)
            {
                MessageBox.Show("Selecciona una reparación para finalizar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult res = MessageBox.Show(
                $"¿Marcar como finalizada la reparación de {sel.Cliente}?",
                "Confirmar finalización",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (res == MessageBoxResult.Yes)
            {
                sel.Estado = "Finalizada";
                listaPendientes.Remove(sel);
                listaFinalizadas.Add(sel);
                ActualizarContadores();
            }
        }

        private void btnReabrir_Click(object sender, RoutedEventArgs e)
        {
            if (lvFinalizadas.SelectedItem is not Reparacion sel)
            {
                MessageBox.Show("Selecciona una reparación finalizada para reabrirla.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            sel.Estado = "Pendiente";
            listaFinalizadas.Remove(sel);
            listaPendientes.Add(sel);
            ActualizarContadores();
        }
    }
}
