using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Practica7
{
    /// <summary>
    /// Lógica de interacción para VentanaPreparacion.xaml
    /// </summary>
    public partial class VentanaPreparacion : Window
    {
        public VentanaPreparacion(Pedido pedido)
        {
            InitializeComponent();
            this.DataContext = pedido;
        }

    private void btnConfirmar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }

    private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
}
