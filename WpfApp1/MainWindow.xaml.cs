using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private int _elementCounter = 0;

        private readonly List<Label> _labels = new List<Label>();
        private readonly List<TextBox> _textBoxes = new List<TextBox>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddElementButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            int maxX = (int)MainCanvas.ActualWidth - 150;
            int maxY = (int)MainCanvas.ActualHeight - 40;
            if (maxX < 1) maxX = 1;
            if (maxY < 1) maxY = 1;

            double x = random.Next(0, maxX);
            double y = random.Next(0, maxY);

            if (_elementCounter % 2 == 0)
            {
                CreateLabel(x, y);
            }
            else
            {
                CreateTextBox(x, y);
            }

            _elementCounter++;
        }

        private void ApplyActionButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Label label in _labels)
            {
                label.Width *= 2;
            }

            foreach (TextBox textBox in _textBoxes)
            {
                textBox.Height /= 2;
            }
        }

        private void CreateLabel(double x, double y)
        {
            Label label = new Label();
            label.Content = "Метка";
            label.Width = 100;
            label.Height = 30;
            label.Background = Brushes.LightYellow;
            label.BorderBrush = Brushes.Gray;
            label.BorderThickness = new Thickness(1);

            Canvas.SetLeft(label, x);
            Canvas.SetTop(label, y);

            MainCanvas.Children.Add(label);

            _labels.Add(label);
        }

        private void CreateTextBox(double x, double y)
        {
            TextBox textBox = new TextBox();
            textBox.Text = "Поле ввода";
            textBox.Width = 150;
            textBox.Height = 60;
            textBox.Background = Brushes.LightBlue;

            Canvas.SetLeft(textBox, x);
            Canvas.SetTop(textBox, y);

            MainCanvas.Children.Add(textBox);

            _textBoxes.Add(textBox);
        }
    }
}