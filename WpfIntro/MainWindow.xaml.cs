// Librería básica de C#
using System;

// Librería para trabajar texto eficientemente
using System.Text;

// Librerías principales de WPF
using System.Windows;

// Librerías de controles visuales
using System.Windows.Controls;

// Librería para trabajar imágenes
using System.Windows.Media.Imaging;

// Namespace del proyecto
namespace WpfIntro;

// partial indica que esta clase se complementa
// con el archivo XAML.
public partial class MainWindow : Window
{
    // Constructor principal de la ventana
    public MainWindow()
    {
        // Carga todos los controles definidos en XAML
        InitializeComponent();
    }

    // Método que se ejecuta al hacer clic en el botón
    private void BtnGenerar_Click(object sender, RoutedEventArgs e)
    {
        // Obtiene el texto escrito por el usuario
        string nombre = txtNombre.Text;

        // Obtiene el elemento seleccionado del ComboBox
        ComboBoxItem item =
            (ComboBoxItem)cmbClase.SelectedItem;

        // Convierte el contenido del ComboBox a string
        string clase = item.Content.ToString();

        // StringBuilder permite construir texto
        // de forma eficiente
        StringBuilder habilidades =
            new StringBuilder();

        // Verifica si el CheckBox está activado
        if (chkEspada.IsChecked == true)

            // Agrega texto al StringBuilder
            habilidades.AppendLine("- Espada");

        // Verifica si Magia está activado
        if (chkMagia.IsChecked == true)

            // Agrega Magia al texto
            habilidades.AppendLine("- Magia");

        // switch permite ejecutar lógica diferente
        // según la clase seleccionada
        switch (clase)
        {
            case "Guerrero":
                // Cambia la imagen del Image control
                imgPersonaje.Source =
                    // BitmapImage carga una imagen
                    new BitmapImage(
                        // Uri representa la ruta del archivo
                        new Uri("Images/Guerrero.png",
                        // Ruta relativa al proyecto
                        UriKind.Relative));

                break;

            case "Mago":
                imgPersonaje.Source =
                    new BitmapImage(
                        new Uri("Images/Mago.jpeg",
                        UriKind.Relative));

                break;
            default:
                imgPersonaje.Source = new BitmapImage(
                    new Uri("https://i.scdn.co/image/ab67616d00001e02e27ec71c111b88de91a51600", 
                    UriKind.Absolute));
                MessageBox.Show("Clase no reconocida. Mostrando imagen por defecto.");
                break;
        }

        // Muestra el resultado final en pantalla
        txtResultado.Text =

            // Interpolación de strings
            $"Nombre: {nombre}\n" +

            $"Clase: {clase}\n" +

            $"Habilidades:\n{habilidades}";
    }
}
