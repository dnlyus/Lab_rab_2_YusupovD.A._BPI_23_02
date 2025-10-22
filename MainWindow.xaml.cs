using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_rab_2_YusupovD.A._BPI_23_02_zero2
{

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public string Image1 { get; set; } = "/Resources/Task1.png";
        public string Image2 { get; set; } = "/Resources/Task2.png";
        public string Image3 { get; set; } = "/Resources/Task3.png";
        public string Image4 { get; set; } = "/Resources/Task4.png";
        public string Image5 { get; set; } = "/Resources/Task5.png";

        public List<string> ListF1 { get; set; }
        public List<string> ListF2 { get; set; }
        public List<string> ListC3 { get; set; }
        public List<string> ListC4 { get; set; }
        public List<string> ListD3 { get; set; }
        public List<string> ListN5 { get; set; }
        public List<string> ListK5 { get; set; }

        private string _result;
        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(); }
        }

        public MainWindow()
        {
            InitializeComponent();
            InitializeListBoxes();
            DataContext = this;
        }

        private void InitializeListBoxes()
        {
            ListF1 = new List<string> { "4", "5", "6", "7", "8", "9" };
            ListF2 = new List<string> { "10", "20", "30", "40" };
            ListC3 = new List<string> { "0", "1" };
            ListC4 = new List<string> { "0", "1", "2", "3", "4", "5" };
            ListD3 = new List<string> { "-1", "0", "1" };
            ListN5 = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
            ListK5 = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Calculation calculation = null;

                if (Radio1.IsChecked == true)
                {
                    double a = double.Parse(inputA1.Text);
                    double f = double.Parse(comboF1.SelectedItem as string);
                    calculation = new Task1Calculation(a, f);
                }
                else if (Radio2.IsChecked == true)
                {
                    double a = double.Parse(inputA2.Text);
                    double b = double.Parse(inputB2.Text);
                    double f = double.Parse(comboF2.SelectedItem as string);
                    calculation = new Task2Calculation(a, b, f);
                }
                else if (Radio3.IsChecked == true)
                {
                    double a = double.Parse(inputA3.Text);
                    double b = double.Parse(inputB3.Text);
                    double c = double.Parse(comboC3.SelectedItem as string);
                    double d = double.Parse(comboD3.SelectedItem as string);
                    calculation = new Task3Calculation(a, b, c, d);
                }
                else if (Radio4.IsChecked == true)
                {
                    double a = double.Parse(inputA4.Text);
                    double c = double.Parse(comboC4.SelectedItem as string);
                    double d = 7;
                    calculation = new Task4Calculation(a, c, d);
                }
                else if (Radio5.IsChecked == true)
                {
                    double x = double.Parse(inputX5.Text);
                    int n = int.Parse(comboN5.SelectedItem as string);
                    int k = int.Parse(comboK5.SelectedItem as string);
                    calculation = new Task5Calculation(x, n, k);
                }

                if (calculation != null)
                {
                    double result = calculation.Calculate();
                    Result = $"Результат: {result:F6}";
                    Title = Result;
                }
            }
            catch (Exception ex)
            {
                Result = $"Ошибка: {ex.Message}";
                Title = Result;
            }
        }
        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void DecimalValidation(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.,]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}