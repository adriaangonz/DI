using System;

namespace SimulacroExamenDI
{
    public class Reparacion
    {
        public string Cliente { get; set; } = "";
        public string Dispositivo { get; set; } = "";
        public DateTime FechaEntrada { get; set; }
        public int Urgencia { get; set; }
        public bool EsGarantia { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string NotasTecnicas { get; set; } = "";
    }
}
