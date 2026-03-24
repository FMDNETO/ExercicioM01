using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ex008
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random gerador = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            int.TryParse(lblInicio.Text, out int inicio);
            int.TryParse(lblFim.Text, out int fim);
            int numero = gerador.Next(inicio, fim);

            lblResultado.Visibility = Visibility.Visible;
            lblResultado.Content = "Sorteando...";

            await Task.Delay(2000);
            lblResultado.Content = $"O número sorteado foi: {numero}";

        }
    }
}