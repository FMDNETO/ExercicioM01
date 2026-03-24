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

namespace Ex006
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int.TryParse(txtAnonascimento.Text, out int anonascimento);

            if (anonascimento == 0)
            {
                MessageBox.Show("Digite um ano de nascimento válido.");
                return;
            }
            else
            {
                lblAnoatual.Visibility = Visibility.Visible;
                lblIdade.Visibility = Visibility.Visible;
                int anoatual = System.DateTime.Now.Year;
                int idade = anoatual - anonascimento;

                lblAnoatual.Content = $"Estamos no ano de {anoatual}";
                lblIdade.Content = $"Quem nasceu no ano de {anonascimento} tem {idade} anos.";

            }
                

        }
    }
}