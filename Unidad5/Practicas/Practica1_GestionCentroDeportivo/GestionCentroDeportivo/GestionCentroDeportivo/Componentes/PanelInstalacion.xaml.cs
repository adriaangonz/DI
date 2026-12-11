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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GestionCentroDeportivo.Componentes
{
    public partial class PanelInstalacion : UserControl
    {
        private bool _disponible = true;

        /// <summary>
        /// Nombre de la instalación deportiva.
        /// </summary>
        public string NombreInstalacion
        {
            get { return txtNombre.Text; }
            set { txtNombre.Text = value; }
        }

        /// <summary>
        /// Indica si la instalación está disponible.
        /// </summary>
        public bool Disponible
        {
            get
            {
                return _disponible;
            }

            set
            {
                _disponible = value;

                if (_disponible)
                {
                    txtEstado.Text = "Disponible";
                    txtEstado.Foreground = Brushes.Green;
                }
                else
                {
                    txtEstado.Text = "No disponible";
                    txtEstado.Foreground = Brushes.Red;
                }
            }
        }

        /// <summary>
        /// Notifica que se ha solicitado un cambio
        /// de disponibilidad.
        /// </summary>
        public event EventHandler? CambioEstadoSolicitado;

        public PanelInstalacion()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Modifica la disponibilidad de la instalación.
        /// </summary>
        /// <param name="disponible">Nuevo estado.</param>
        public void EstablecerDisponibilidad(bool disponible)
        {
            Disponible = disponible;
        }

        private void btnCambiarEstado_Click(object sender, RoutedEventArgs e)
        {
            CambioEstadoSolicitado?.Invoke(this, EventArgs.Empty);
        }
    }
}
