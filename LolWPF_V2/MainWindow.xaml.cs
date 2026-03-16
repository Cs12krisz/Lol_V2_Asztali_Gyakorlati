using LolCLI_V2;
using LolCLI_V2.Models;
using Microsoft.Win32;
using System.IO;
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

namespace LolWPF_V2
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Feladat1();
            dtgHosok.ItemsSource = Program.hosok;
        }

        private void btnKereses_Click(object sender, RoutedEventArgs e)
        {
            if (tbxNev.Text != "")
            {

                var talaltHosok = Program.hosok.Where(h => h.Name.ToUpper().Contains(tbxNev.Text.ToUpper()));
                dtgHosok.ItemsSource = talaltHosok;
                
            }
            else
            {
                dtgHosok.ItemsSource = Program.hosok;
            }
            tbxNev.Clear();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                if (tbxNev.Text != "")
                {
                    saveFileDialog.FileName = $"{tbxNev.Text}.txt";
                }
                else
                {
                    saveFileDialog.FileName = "teljes.txt";
                }

                if (saveFileDialog.ShowDialog() == true)
                {
                    StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
                    foreach (var item in dtgHosok.ItemsSource as IEnumerable<Hos>)
                    {
                        streamWriter.WriteLine($"Név: {item.Name},\tHP={item.HP}");
                    }
                    streamWriter.Close();
                    MessageBox.Show("Sikeres mentés");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}