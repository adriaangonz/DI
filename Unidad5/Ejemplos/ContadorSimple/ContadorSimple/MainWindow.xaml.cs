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
using ContadorSimple.Componentes;

namespace ContadorSimple
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Configuración de los componentes
            contador1.Valor = 5;

            contador2.Incremento = 2;


            // Suscripción a los eventos personalizados
            contador1.ValorCambiado += Contador_ValorCambiado;

            contador2.ValorCambiado += Contador_ValorCambiado;
        }


        // Manejador del evento personalizado
        private void Contador_ValorCambiado(object? sender,
                                            EventArgs e)
        {
            if (sender is Componentes.ContadorSimple contador)
            {
                txtInfo.Text =
                    $"{contador.Name}: nuevo valor {contador.Valor}";
            }
        }


        // Evento del botón de la ventana
        private void Reiniciar_Click(object sender,
                                     RoutedEventArgs e)
        {
            contador1.Reiniciar();

            contador2.Reiniciar();
        }
    }
}