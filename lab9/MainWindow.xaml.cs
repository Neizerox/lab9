using System;
using System.Windows;

namespace lab9
{
    public partial class MainWindow : Window
    {
        private Time time1;
        private Time time2;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateTime1Btn_Click(object sender, RoutedEventArgs e)
        {
            if (Input.TryGetTime(Hours1Box, Minutes1Box, out byte hours, out byte minutes, out string errorMessage))
            {
                time1 = new Time(hours, minutes);
                Time1Display.Text = $"Time 1: {time1}";
            }
            else
            {
                MessageBox.Show(errorMessage, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateTime2Btn_Click(object sender, RoutedEventArgs e)
        {
            if (Input.TryGetTime(Hours2Box, Minutes2Box, out byte hours, out byte minutes, out string errorMessage))
            {
                time2 = new Time(hours, minutes);
                Time2Display.Text = $"Time 2: {time2}";
            }
            else
            {
                MessageBox.Show(errorMessage, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IncrementBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null)
            {
                MessageBox.Show("Сначала создайте Time 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            time1++;
            Time1Display.Text = $"Time 1: {time1}";
        }

        private void DecrementBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null)
            {
                MessageBox.Show("Сначала создайте Time 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            time1--;
            Time1Display.Text = $"Time 1: {time1}";
        }

        private void ToIntBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null)
            {
                MessageBox.Show("Сначала создайте Time 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int minutes = time1;
            MessageBox.Show($"Время {time1} = {minutes} минут", "Неявное приведение к int",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ToBoolBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null)
            {
                MessageBox.Show("Сначала создайте Time 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool isNonZero = (bool)time1;
            MessageBox.Show($"Время {time1} -> bool: {isNonZero} (true - не полночь)",
                          "Явное приведение к bool", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CompareBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null || time2 == null)
            {
                MessageBox.Show("Создайте оба объекта Time (Time 1 и Time 2)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool isGreater = time1 > time2;
            bool isLess = time1 < time2;

            ResultText.Text = $"Time1 ({time1}) > Time2 ({time2}): {isGreater}\n" +
                             $"Time1 ({time1}) < Time2 ({time2}): {isLess}";
        }

        private void SubtractBtn_Click(object sender, RoutedEventArgs e)
        {
            if (time1 == null || time2 == null)
            {
                MessageBox.Show("Создайте оба объекта Time (Time 1 и Time 2)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Time result = time1 - time2;
            ResultText.Text = $"Time1 ({time1}) - Time2 ({time2}) = {result}";
        }
    }
}