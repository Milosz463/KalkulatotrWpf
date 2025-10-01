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

namespace WpfApp4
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
            string listaa = lista.Text;
          
            if (listaa=="Silnia")
            {
                MessageBox.Show(liczSilnie().ToString());
            }
            if (listaa == "SumaCyfr")
            {
                MessageBox.Show(liczSumeCyfr().ToString());
            }
            if (listaa == "CzyPierwsza")
            {
                MessageBox.Show(sprawdzCzyPierwsza().ToString());
            }
        }
        public int liczSilnie()
        {
            int wpisanaLiczba = 0;
            int wynik = 1;
            if (int.TryParse(wpisanyText.Text, out wpisanaLiczba))
            {
                for (int i = 1; i <= wpisanaLiczba; i++)
                {

                    wynik = wynik * i;
                }
                return wynik;
            }
            else
            {
               
                return -1;
            }
        }
        public int liczSumeCyfr()
        {
            int wpisanaLiczba = 0; 
            int wynik = 0;
            if(int.TryParse(wpisanyText.Text, out wpisanaLiczba))
            {
                while (wpisanaLiczba > 0)
                {
                    int cyfra= wpisanaLiczba % 10;
                    wynik = wynik + cyfra;
                    wpisanaLiczba /= 10;                
                }
            }
            return wynik;
        }
        public bool sprawdzCzyPierwsza()
        {
           bool czyJestLiczbaPierwsza = true;
            int wpisanaLiczba;
            if(int.TryParse(wpisanyText.Text,out wpisanaLiczba))
            {
                if (wpisanaLiczba<2)
                {
                    czyJestLiczbaPierwsza = false;
                }
                else
                {
                    for(int i = 2; i <= Math.Sqrt(wpisanaLiczba); i++)
                    {
                        if (wpisanaLiczba % i == 0)
                        {
                            czyJestLiczbaPierwsza = false;
                        }
                    }
                }
            }
            return czyJestLiczbaPierwsza;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
