using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GestionBiblioteca.Componentes
{
    /// <summary>
    /// Componente visual reutilizable que muestra la ficha detallada de un libro y permite solicitar préstamos o devoluciones.
    /// </summary>
    public partial class FichaLibro : UserControl
    {
        private const string TituloInicial = "Ningún libro seleccionado";
        private const string AutorInicial = "—";
        private const string GeneroInicial = "—";
        private const string DescripcionInicial = "Selecciona un libro del catálogo para consultar su información y gestionar préstamos o devoluciones.";

        private bool _disponible = true;

        /// <summary>
        /// Título del libro mostrado en la ficha.
        /// </summary>
        public string TituloLibro
        {
            get { return txtTitulo.Text; }
            set { txtTitulo.Text = string.IsNullOrWhiteSpace(value) ? TituloInicial : value; }
        }

        /// <summary>
        /// Autor del libro mostrado en la ficha.
        /// </summary>
        public string Autor
        {
            get { return txtAutor.Text; }
            set { txtAutor.Text = string.IsNullOrWhiteSpace(value) ? AutorInicial : value; }
        }

        /// <summary>
        /// Género literario mostrado en la ficha.
        /// </summary>
        public string Genero
        {
            get { return txtGenero.Text; }
            set { txtGenero.Text = string.IsNullOrWhiteSpace(value) ? GeneroInicial : value; }
        }

        /// <summary>
        /// Descripción detallada mostrada en la ficha.
        /// </summary>
        public string Descripcion
        {
            get { return txtDescripcion.Text; }
            set { txtDescripcion.Text = string.IsNullOrWhiteSpace(value) ? DescripcionInicial : value; }
        }

        /// <summary>
        /// Estado de disponibilidad del libro consultado (<c>true</c> si está disponible, <c>false</c> si está prestado).
        /// </summary>
        public bool Disponible
        {
            get { return _disponible; }
            set
            {
                _disponible = value;
                txtEstado.Visibility = Visibility.Visible;

                if (_disponible)
                {
                    txtEstado.Text = "Disponible";
                    txtEstado.Foreground = new SolidColorBrush(Color.FromRgb(21, 128, 61));
                }
                else
                {
                    txtEstado.Text = "Prestado";
                    txtEstado.Foreground = new SolidColorBrush(Color.FromRgb(185, 28, 28));
                }
            }
        }

        /// <summary>
        /// Evento generado al pulsar el botón "Prestar libro".
        /// </summary>
        public event EventHandler? PrestamoSolicitado;

        /// <summary>
        /// Evento generado al pulsar el botón "Devolver libro".
        /// </summary>
        public event EventHandler? DevolucionSolicitada;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FichaLibro"/> en su estado inicial neutro.
        /// </summary>
        public FichaLibro()
        {
            InitializeComponent();
            LimpiarFicha();
        }

        /// <summary>
        /// Restablece los textos iniciales, oculta la información de estado y deshabilita ambos botones.
        /// </summary>
        public void LimpiarFicha()
        {
            txtTitulo.Text = TituloInicial;
            txtAutor.Text = AutorInicial;
            txtGenero.Text = GeneroInicial;
            txtDescripcion.Text = DescripcionInicial;
            txtEstado.Visibility = Visibility.Collapsed;
            HabilitarPrestamo(false);
            HabilitarDevolucion(false);
        }

        /// <summary>
        /// Habilita o deshabilita el botón de préstamo.
        /// </summary>
        /// <param name="habilitado"><c>true</c> para habilitar el botón; <c>false</c> para deshabilitarlo.</param>
        public void HabilitarPrestamo(bool habilitado)
        {
            btnPrestar.IsEnabled = habilitado;
        }

        /// <summary>
        /// Habilita o deshabilita el botón de devolución.
        /// </summary>
        /// <param name="habilitado"><c>true</c> para habilitar el botón; <c>false</c> para deshabilitarlo.</param>
        public void HabilitarDevolucion(bool habilitado)
        {
            btnDevolver.IsEnabled = habilitado;
        }

        private void btnPrestar_Click(object sender, RoutedEventArgs e)
        {
            PrestamoSolicitado?.Invoke(this, EventArgs.Empty);
        }

        private void btnDevolver_Click(object sender, RoutedEventArgs e)
        {
            DevolucionSolicitada?.Invoke(this, EventArgs.Empty);
        }
    }
}
