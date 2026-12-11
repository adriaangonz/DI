using System.Windows.Controls;

namespace GestionBiblioteca.Componentes
{
    /// <summary>
    /// Componente visual reutilizable para encabezar una sección de la interfaz.
    /// </summary>
    public partial class EncabezadoSeccion : UserControl
    {
        /// <summary>
        /// Título mostrado en el encabezado de la sección.
        /// </summary>
        public string TituloSeccion
        {
            get { return txtTituloSeccion.Text; }
            set { txtTituloSeccion.Text = string.IsNullOrWhiteSpace(value) ? "Sección" : value; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="EncabezadoSeccion"/>.
        /// </summary>
        public EncabezadoSeccion()
        {
            InitializeComponent();
        }
    }
}
