using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Practica7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Pedido> pedidosPendientes = new ObservableCollection<Pedido>();
        private ObservableCollection<Pedido> pedidosPreparados = new ObservableCollection<Pedido>();
        public MainWindow()
        {
            InitializeComponent();

            lvPedidosPendientes.ItemsSource = pedidosPendientes;
            lvPedidosPreparados.ItemsSource = pedidosPreparados;
        }

        private void btnRegistrarPedido_Click(object sender, RoutedEventArgs e)
        {
            if (txtCliente.Text.Trim().IsNullOrWhiteSpace())
            {
                MessageBox.Show("El nombre no puede estar vacio", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (cmbProducto.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un producto", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string producto = ((ComboBoxItem)cmbProdcuto.SelectedItem).Content
            .ToString() ?? "";

            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero positivo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (rbEnLocal.IsChecked == false && rbParaLlevar.IsChecked == false)
            {
                MessageBox.Show("Debe seleccionar un tipo de recogida", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string tipoRecogida = rbEnLocal.IsChecked == true ? "En Local" : "Para Llevar";
            string observaciones = txtObservaciones.Text.Trim();

            Pedido nuevoPedido = new Pedido(
                txtCliente.Text.Trim(), 
                producto, 
                cantidad, 
                tipoRecogida, 
                observaciones);

            pedidosPendientes.Add(nuevoPedido);
        }

        private void btnPreparar_Click(object sender, RoutedEventArgs e)
        {
            if (lvPedidosPendientes.SelectedItem is Pedido pedidoSeleccionado)
            {
                VentanaPreparacion ventanaPreparacion = new VentanaPreparacion(pedidoSeleccionado);
                ventanaPreparacion.owner = this;
                if (ventana.showDialog() == true)
                {
                    pedidosPendientes.remove(pedidoSeleccionado);
                    pedidosPreparados.Add(pedidoSeleccionado);
                } // Establecer la ventana principal como propietario


            } else
            {
                MessageBox.Show("Debe seleccionar un pedido para preparar", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
