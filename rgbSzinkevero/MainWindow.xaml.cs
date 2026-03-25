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

namespace rgbSzinkevero
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random rnd = new Random();

        private int lockedR = -1;
        private int lockedG = -1;
        private int lockedB = -1;

        public MainWindow()
        {
            InitializeComponent();
            Frissit();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsInitialized) return;
            Frissit();
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized) return;

            sliderR.IsEnabled = !(piros.IsChecked == true);
            sliderG.IsEnabled = !(zold.IsChecked == true);
            sliderB.IsEnabled = !(kek.IsChecked == true);

            if (piros.IsChecked == true)
                lockedR = (int)sliderR.Value;
            else
                lockedR = -1;
            if (zold.IsChecked == true)
                lockedG = (int)sliderG.Value;
            else
                lockedG = -1;
            if (kek.IsChecked == true)
                lockedB = (int)sliderB.Value;
            else
                lockedB = -1;
        }

        private void VeletlenSzin_Click(object sender, RoutedEventArgs e)
        {
            if (piros.IsChecked != true)
                sliderR.Value = rnd.Next(0, 256);

            if (zold.IsChecked != true)
                sliderG.Value = rnd.Next(0, 256);

            if (kek.IsChecked != true)
                sliderB.Value = rnd.Next(0, 256);

            Frissit();
        }

        private void SzinAlaphelyzet_Click(object sender, RoutedEventArgs e)
        {
            if (piros.IsChecked != true) sliderR.Value = 0;
            if (zold.IsChecked != true) sliderG.Value = 0;
            if (kek.IsChecked != true) sliderB.Value = 0;

            Frissit();
        }

        private void Frissit()
        {
            int r = (int)sliderR.Value;
            int g = (int)sliderG.Value;
            int b = (int)sliderB.Value;

            Color szin = Color.FromRgb((byte)r, (byte)g, (byte)b);
            elonezetBrush.Color = szin;

            RGB.Text = $"RGB: ({r}, {g}, {b})";
            HEX.Text = $"HEX: #{r:X2}{g:X2}{b:X2}";
        }
    }
}