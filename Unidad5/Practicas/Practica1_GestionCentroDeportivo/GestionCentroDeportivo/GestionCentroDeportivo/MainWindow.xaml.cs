using GestionCentroDeportivo.Componentes;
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

namespace GestionCentroDeportivo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Configuración de la segunda actividad.

            actividad2.NombreActividad = "Pilates";
            actividad2.Horario = "Martes y jueves, 18:30";
            actividad2.TextoBoton = "Seleccionar";

            // Configuración de la segunda instalación.

            instalacion2.NombreInstalacion = "Pista de pádel";
            instalacion2.Disponible = false;

            // Suscripción a los eventos de las actividades.

            actividad1.ActividadSeleccionada += Actividad_Seleccionada;

            actividad2.ActividadSeleccionada += Actividad_Seleccionada;

            // Suscripción a los eventos de las instalaciones.

            instalacion1.CambioEstadoSolicitado += Instalacion_CambioEstadoSolicitado;

            instalacion2.CambioEstadoSolicitado += Instalacion_CambioEstadoSolicitado;
        }

        private void Actividad_Seleccionada(object? sender, EventArgs e)
        {
            if (sender is TarjetaActividad actividad)
            {
                txtActividadSeleccionada.Text = actividad.NombreActividad;

                actividad1.HabilitarSeleccion(true);
                actividad2.HabilitarSeleccion(true);

                actividad.HabilitarSeleccion(false);

                txtUltimaAccion.Text = $"Actividad seleccionada: {actividad.NombreActividad}";
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            actividad1.HabilitarSeleccion(true);
            actividad2.HabilitarSeleccion(true);

            txtActividadSeleccionada.Text = "Ninguna actividad";

            txtUltimaAccion.Text = "Selección cancelada";
        }

        private void Instalacion_CambioEstadoSolicitado(object? sender, EventArgs e)
        {
            if (sender is PanelInstalacion instalacion)
            {
                if (instalacion.Disponible)
                {
                    instalacion.EstablecerDisponibilidad(false);
                }
                else
                {
                    instalacion.EstablecerDisponibilidad(true);
                }

                string estado;

                if (instalacion.Disponible)
                {
                    estado = "Disponible";
                }
                else
                {
                    estado = "No disponible";
                }

                txtUltimaAccion.Text = $"{instalacion.NombreInstalacion}: {estado}";
            }
        }
    }
}