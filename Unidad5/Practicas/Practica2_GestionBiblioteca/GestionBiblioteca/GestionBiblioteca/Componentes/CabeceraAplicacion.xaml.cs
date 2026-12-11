using System.Windows.Controls;

namespace GestionBiblioteca.Componentes
{
    /// <summary>
    /// Componente visual reutilizable para mostrar la cabecera principal de la aplicación.
    /// </summary>
    public partial class CabeceraAplicacion : UserControl
    {
        /// <summary>
        /// Título principal mostrado en la cabecera.
        /// </summary>
        public string Titulo
        {
            get { return txtTitulo.Text; }
            set { txtTitulo.Text = string.IsNullOrWhiteSpace(value) ? "Aplicación" : value; }
        }

        /// <summary>
        /// Subtítulo descriptivo mostrado debajo del título principal.
        /// </summary>
        public string Subtitulo
        {
            get { return txtSubtitulo.Text; }
            set { txtSubtitulo.Text = string.IsNullOrWhiteSpace(value) ? "Descripción de la aplicación" : value; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="CabeceraAplicacion"/>.
        /// </summary>
        public CabeceraAplicacion()
        {
            InitializeComponent();
        }
    }
}
