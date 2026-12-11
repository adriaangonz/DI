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
    /// <summary>
    /// Lógica de interacción para TarjetaActividad.xaml
    /// </summary>
    public partial class TarjetaActividad : UserControl
    {
        /// <summary>
        /// Nombre de la actividad deportiva.
        /// </summary>
        public string NombreActividad
        {
            get { return txtNombre.Text; }
            set { txtNombre.Text = value; }
        }

        /// <summary>
        /// Horario de realización de la actividad.
        /// </summary>
        public string Horario
        {
            get { return txtHorario.Text; }
            set { txtHorario.Text = value; }
        }

        /// <summary>
        /// Texto mostrado en el botón de selección.
        /// </summary>
        public string TextoBoton
        {
            get { return btnSeleccionar.Content?.ToString() ?? ""; }
            set { btnSeleccionar.Content = value; }
        }

        /// <summary>
        /// Evento generado al pulsar el botón de selección.
        /// </summary>
        public event EventHandler? ActividadSeleccionada;

        public TarjetaActividad()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Habilita o deshabilita el botón de selección.
        /// </summary>
        /// <param name="habilitado">Estado del botón.</param>
        public void HabilitarSeleccion(bool habilitado)
        {
            btnSeleccionar.IsEnabled = habilitado;
        }

        private void btnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            ActividadSeleccionada?.Invoke(this, EventArgs.Empty);
        }
    }
}

