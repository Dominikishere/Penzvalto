using System.Windows;
using System.Windows.Controls;

namespace Penzvalto
{
    public partial class MainWindow : Window
    {
        private double osszeg = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void atvaltas_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(osszegMezo.Text, out var atvaltando))
            {
                eredmeny.Text = "HIBA! CSAK SZÁMOT ADJON MEG!";
                return;
            }

            if (valutak.SelectedItem is ComboBoxItem selected)
            {
                var valasztott = selected.Content.ToString();

                switch (valasztott)
                {
                    case "EUR":
                        eredmeny.Text = $"{atvaltando / 400:F2}";
                        break;
                    case "USD":
                        eredmeny.Text = $"{atvaltando / 380:F2}";
                        break;
                    case "GBP":
                        eredmeny.Text = $"{atvaltando / 450:F2}";
                        break;
                    default:
                        eredmeny.Text = "VÁLASSZON VALUTÁT!";
                        break;
                }
            }
            else
            {
                eredmeny.Text = "NINCS KIVÁLASZTVA VALUTA!";
            }

        }

        private void torles_Click(object sender, RoutedEventArgs e)
        {
            eredmeny.Text = "";
            osszegMezo.Text = "";
            valutak.SelectedIndex = -1;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (visszavaltas.IsChecked == true)
            {
                eredmeny.Text = osszegMezo.Text;
            }
        }
    }
}