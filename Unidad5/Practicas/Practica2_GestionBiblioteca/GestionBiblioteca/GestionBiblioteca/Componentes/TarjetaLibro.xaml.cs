using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GestionBiblioteca.Componentes
{
    /// <summary>
    /// Componente visual reutilizable que representa un libro dentro del catálogo.
    /// </summary>
    public partial class TarjetaLibro : UserControl
    {
        private bool _disponible = true;
        private string _genero = "Sin especificar";
        private string _descripcion = "Sin descripción disponible.";

        /// <summary>
        /// Título del libro mostrado en la tarjeta.
        /// </summary>
        public string TituloLibro
        {
            get { return txtTitulo.Text; }
            set { txtTitulo.Text = string.IsNullOrWhiteSpace(value) ? "Título sin especificar" : value; }
        }

        /// <summary>
        /// Autor del libro mostrado en la tarjeta.
        /// </summary>
        public string Autor
        {
            get { return txtAutor.Text; }
            set { txtAutor.Text = string.IsNullOrWhiteSpace(value) ? "Autor desconocido" : value; }
        }

        /// <summary>
        /// Género literario del libro.
        /// </summary>
        public string Genero
        {
            get { return _genero; }
            set { _genero = string.IsNullOrWhiteSpace(value) ? "Sin especificar" : value; }
        }

        /// <summary>
        /// Breve descripción del libro.
        /// </summary>
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = string.IsNullOrWhiteSpace(value) ? "Sin descripción disponible." : value; }
        }

        /// <summary>
        /// Indica si el libro está disponible (<c>true</c>) o prestado (<c>false</c>).
        /// </summary>
        public bool Disponible
        {
            get { return _disponible; }
            set
            {
                _disponible = value;
                ActualizarEstadoVisual();
            }
        }

        /// <summary>
        /// Evento generado cuando el usuario pulsa el botón "Ver ficha".
        /// </summary>
        public event EventHandler? FichaSolicitada;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="TarjetaLibro"/>.
        /// </summary>
        public TarjetaLibro()
        {
            InitializeComponent();
            ActualizarEstadoVisual();
        }

        /// <summary>
        /// Modifica la disponibilidad del libro a través de la propiedad <see cref="Disponible"/>.
        /// </summary>
        /// <param name="disponible">Nuevo estado de disponibilidad del libro.</param>
        public void EstablecerDisponibilidad(bool disponible)
        {
            Disponible = disponible;
        }

        private void ActualizarEstadoVisual()
        {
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

        private void btnVerFicha_Click(object sender, RoutedEventArgs e)
        {
            FichaSolicitada?.Invoke(this, EventArgs.Empty);
        }
    }
}
