using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        int y1 = 10;
        int y2 = 10;
        int y3 = 10;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void canvas1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Button a = new Button();
            a.Content = "Кнопка";
            a.Width = 80;
            a.Height = 30;
            Canvas.SetLeft(a, 10);
            Canvas.SetTop(a, y2);
            canvas2.Children.Add(a);

            y2 = y2 + 35;
        }

        private void canvas2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBox b = new TextBox();
            b.Width = 100;
            b.Height = 25;
            Canvas.SetLeft(b, 10);
            Canvas.SetTop(b, y3);
            canvas3.Children.Add(b);

            y3 = y3 + 30;
        }

        private void canvas3_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Label c = new Label();
            c.Content = "Метка";
            Canvas.SetLeft(c, 10);
            Canvas.SetTop(c, y1);
            canvas1.Children.Add(c);

            y1 = y1 + 25;
        }
    }
}
