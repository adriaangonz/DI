using System.Windows;
using GestionBiblioteca.Componentes;

namespace GestionBiblioteca
{
    /// <summary>
    /// Ventana principal de la aplicación de gestión de biblioteca.
    /// </summary>
    public partial class MainWindow : Window
    {
        private TarjetaLibro? _libroSeleccionado;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MainWindow"/> y configura los componentes.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Configuración mediante código C# de componentes de presentación y catálogo.
            encabezadoFicha.TituloSeccion = "Ficha del libro";
            pie.TextoPie = "Biblioteca municipal";
            pie.Version = "Versión 1.0";

            libro3.TituloLibro = "La sombra del viento";
            libro3.Autor = "Carlos Ruiz Zafón";
            libro3.Genero = "Misterio";
            libro3.Descripcion = "En la Barcelona de posguerra, un joven descubre un libro maldito en el Cementerio de los Libros Olvidados que cambiará su vida.";
            libro3.Disponible = false;

            // Suscripción a un mismo manejador para consultar la ficha de cualquier libro.
            libro1.FichaSolicitada += TarjetaLibro_FichaSolicitada;
            libro2.FichaSolicitada += TarjetaLibro_FichaSolicitada;
            libro3.FichaSolicitada += TarjetaLibro_FichaSolicitada;

            // Suscripción a los eventos de préstamo y devolución de la ficha.
            fichaLibro.PrestamoSolicitado += FichaLibro_PrestamoSolicitado;
            fichaLibro.DevolucionSolicitada += FichaLibro_DevolucionSolicitada;
        }

        private void TarjetaLibro_FichaSolicitada(object? sender, EventArgs e)
        {
            if (sender is TarjetaLibro tarjeta)
            {
                _libroSeleccionado = tarjeta;

                fichaLibro.TituloLibro = tarjeta.TituloLibro;
                fichaLibro.Autor = tarjeta.Autor;
                fichaLibro.Genero = tarjeta.Genero;
                fichaLibro.Descripcion = tarjeta.Descripcion;
                fichaLibro.Disponible = tarjeta.Disponible;

                fichaLibro.HabilitarPrestamo(tarjeta.Disponible);
                fichaLibro.HabilitarDevolucion(!tarjeta.Disponible);

                txtUltimaAccion.Text = $"Consultada la ficha de \"{tarjeta.TituloLibro}\".";
            }
        }

        private void FichaLibro_PrestamoSolicitado(object? sender, EventArgs e)
        {
            if (_libroSeleccionado != null && _libroSeleccionado.Disponible)
            {
                _libroSeleccionado.EstablecerDisponibilidad(false);
                fichaLibro.Disponible = false;
                fichaLibro.HabilitarPrestamo(false);
                fichaLibro.HabilitarDevolucion(true);

                txtUltimaAccion.Text = $"Libro prestado: \"{_libroSeleccionado.TituloLibro}\".";
            }
        }

        private void FichaLibro_DevolucionSolicitada(object? sender, EventArgs e)
        {
            if (_libroSeleccionado != null && !_libroSeleccionado.Disponible)
            {
                _libroSeleccionado.EstablecerDisponibilidad(true);
                fichaLibro.Disponible = true;
                fichaLibro.HabilitarPrestamo(true);
                fichaLibro.HabilitarDevolucion(false);

                txtUltimaAccion.Text = $"Libro devuelto: \"{_libroSeleccionado.TituloLibro}\".";
            }
        }

        private void btnLimpiarFicha_Click(object sender, RoutedEventArgs e)
        {
            fichaLibro.LimpiarFicha();
            _libroSeleccionado = null;
            txtUltimaAccion.Text = "Ficha limpiada.";
        }
    }
}
