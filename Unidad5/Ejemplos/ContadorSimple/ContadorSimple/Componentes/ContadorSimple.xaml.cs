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

namespace ContadorSimple.Componentes
{
    /// <summary>
    /// Lógica de interacción para ContadorSimple.xaml
    /// </summary>
    public partial class ContadorSimple : UserControl
    {
        // Campo privado
        private int _valor = 0;


        // Propiedades públicas
        public int Valor
        {
            get
            {
                return _valor;
            }

            set
            {
                int nuevoValor = Math.Max(0, value);

                if (_valor == nuevoValor) return;

                _valor = nuevoValor;

                RefrescarUI();

                ValorCambiado?.Invoke(this, EventArgs.Empty);
            }
        }

        public int Incremento { get; set; } = 1;


        // Evento personalizado
        public event EventHandler? ValorCambiado;


        // Constructor
        public ContadorSimple()
        {
            InitializeComponent();

            RefrescarUI();
        }


        // Método privado
        private void RefrescarUI()
        {
            txtValor.Text = _valor.ToString();
        }


        // Métodos públicos
        public void Incrementar()
        {
            Valor += Incremento;
        }

        public void Decrementar()
        {
            Valor -= Incremento;
        }

        public void Reiniciar()
        {
            Valor = 0;
        }


        // Eventos internos
        private void btnMas_Click(object sender,
                                  RoutedEventArgs e)
        {
            Incrementar();
        }

        private void btnMenos_Click(object sender,
                                    RoutedEventArgs e)
        {
            Decrementar();
        }
    }
}
