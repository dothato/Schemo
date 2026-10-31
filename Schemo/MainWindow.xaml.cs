using System;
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
        private Rectangle selectedResistor = null;
        public MainWindow()
        {
            InitializeComponent();
            DrawResistor(100, 100);
            DrawResistor(250, 250);

        }
        private void DrawResistor(double x, double y)
        {
            // 抵抗の長方形
            /* 
             * Rectangle resistor = new Rectangle()
             * Rectangle resistor...長方形の図形を扱う型でresistorを宣言している
             */ 
            Rectangle resistor = new Rectangle();

            resistor.Width = 60; // 長方形の幅指定
            resistor.Height = 30; // 長方形の高さ指定
            resistor.Stroke = Brushes.Black; // 長方形の色指定("Stroke"...図形の輪郭線の色のこと)
            resistor.StrokeThickness = 2; // 長方形の線の太さ指定

            resistor.MouseDown += (sender, e) =>
            {
                if(selectedResistor == resistor)
                {
                    resistor.Stroke = Brushes.Black;
                    selectedResistor = null;
                }
                else
                {
                    if(selectedResistor != null)
                    {
                        selectedResistor.Stroke = Brushes.Black;
                    }

                    selectedResistor = resistor;
                    resistor.Stroke = Brushes.Red;
                }
            };

            Canvas.SetLeft(resistor, x); // resistorの左端の基準を"x"にする
            Canvas.SetTop(resistor, y); // resistorの上端の基準を"y"にする

            CircuitCanvas.Children.Add(resistor); // 描画する

            // 左側の導線
            Line leftWire = new Line();
            leftWire.X1 = x - 50; // この辺はx,yの始点,終点を決めている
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