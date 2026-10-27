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

namespace Schemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DrawResistor(100, 100);
            DrawResistor(250, 250);

        }
        private void DrawResistor(double x, double y)
        {
            // 抵抗の長方形
            Rectangle resistor = new Rectangle();

            resistor.Width = 60;
            resistor.Height = 30;
            resistor.Stroke = Brushes.Black;
            resistor.StrokeThickness = 2;

            Canvas.SetLeft(resistor, x);
            Canvas.SetTop(resistor, y);

            CircuitCanvas.Children.Add(resistor);

            // 左側の導線
            Line leftWire = new Line();
            leftWire.X1 = x - 50;
            leftWire.Y1 = y + 15;
            leftWire.X2 = x;
            leftWire.Y2 = y + 15;
            leftWire.Stroke = Brushes.Black;
            leftWire.StrokeThickness = 2;

            CircuitCanvas.Children.Add(leftWire);

            // 右側の導線
            Line rightWire = new Line();
            rightWire.X1 = x + 60;
            rightWire.Y1 = y + 15;
            rightWire.X2 = x + 110;
            rightWire.Y2 = y + 15;
            rightWire.Stroke = Brushes.Black;
            rightWire.StrokeThickness = 2;

            CircuitCanvas.Children.Add(rightWire);
        }
    }
}