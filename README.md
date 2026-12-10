# 🖥️ DI — Desarrollo de Interfaces (WPF / .NET)

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-XAML-0078D4?style=flat-square&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022%2B-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)

Repositorio de prácticas de la asignatura **Desarrollo de Interfaces (DAM2)**, desarrolladas en **C#** con **WPF (Windows Presentation Foundation)** sobre **.NET (`net10.0-windows`)**.

---

## 📂 Proyectos incluidos

| Carpeta | Descripción | Componentes principales |
| :--- | :--- | :--- |
| [`Practica5/`](Practica5/) | Gestión de incidencias con ventana principal y ventana modal/secundaria de gestión | `MainWindow.xaml`, `VentanaGestion.xaml`, `Incidencia.cs` + enunciado PDF |
| [`Practica6/`](Practica6/) | Gestión de reservas con vista maestro-detalle | `MainWindow.xaml`, `VentanaDetalle.xaml`, `Reserva.cs` |
| [`Practica7/`](Practica7/) | Gestión de pedidos y ventana de preparación | `MainWindow.xaml`, `VentanaPreparacion.xaml`, `Pedido.cs` |
| [`SimulacroExamenDI/`](SimulacroExamenDI/) | Simulacro de examen práctico de Desarrollo de Interfaces | `MainWindow.xaml`, `VentanaDetalle.xaml` |

---

## 🚀 Cómo abrir y ejecutar

### Requisitos
- **Windows 10 / 11**
- **.NET 10 SDK** (con soporte para Windows Desktop / WPF)
- **Visual Studio** (con la carga de trabajo *Desarrollo de escritorio de .NET*)

### Pasos
1. Abre la carpeta de la práctica deseada (por ejemplo, `Practica5/Practica5.slnx`).
2. Haz doble clic en el archivo `.slnx` para abrirlo en Visual Studio, o ejecútalo desde terminal:

```powershell
cd Practica5/Practica5
dotnet run
```
