using System.Windows.Controls;

namespace GestionBiblioteca.Componentes
{
    /// <summary>
    /// Componente visual reutilizable para mostrar el pie informativo de la aplicación.
    /// </summary>
    public partial class PieAplicacion : UserControl
    {
        /// <summary>
        /// Texto informativo mostrado en la parte izquierda del pie.
        /// </summary>
        public string TextoPie
        {
            get { return txtPie.Text; }
            set { txtPie.Text = string.IsNullOrWhiteSpace(value) ? "Información de la aplicación" : value; }
        }

        /// <summary>
        /// Texto de versión mostrado en la parte derecha del pie.
        /// </summary>
        public string Version
        {
            get { return txtVersion.Text; }
            set { txtVersion.Text = string.IsNullOrWhiteSpace(value) ? "Versión 1.0" : value; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="PieAplicacion"/>.
        /// </summary>
        public PieAplicacion()
        {
            InitializeComponent();
        }
    }
}
