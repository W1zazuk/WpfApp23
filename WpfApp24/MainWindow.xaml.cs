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

namespace WpfApp24
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MD(object sender, MouseEventArgs e)
        {
            if (e.GetPosition(Poligon).X < this.ActualWidth / 2)
            {
                Button butt = new();
                butt.Content = "Кнопка";
                butt.Width = Random.Shared.Next(10, 150);
                butt.Height = Random.Shared.Next(10, 150);
                Point coord = e.GetPosition(Poligon);
                Canvas.SetLeft(butt, coord.X);
                Canvas.SetTop(butt, coord.Y);
                Poligon.Children.Add(butt);
            }
            else
            {
                TextBox butt = new();
                butt.Width = Random.Shared.Next(10, 150);
                butt.Height = Random.Shared.Next(10, 150);
                Point coord = e.GetPosition(Poligon);
                Canvas.SetLeft(butt, coord.X);
                Canvas.SetTop(butt, coord.Y);
                Poligon.Children.Add(butt);
            }
        }
    }
}
