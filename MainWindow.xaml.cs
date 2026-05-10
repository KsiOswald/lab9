using System;
using System.Windows;

namespace TimeWpfApp
{
    public partial class MainWindow : Window
    {
        private Time currentTime;

        public MainWindow()
        {
            InitializeComponent();
            currentTime = new Time(0, 0);
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            TxtResult.Text = currentTime.ToString();
        }

        private uint GetDelta()
        {
            if (uint.TryParse(InputDelta.Text, out uint result))
                return result;

            MessageBox.Show("Введите целое положительное число минут");
            return 0;
        }

        private void BtnInc_Click(object sender, RoutedEventArgs e)
        {
            currentTime++;
            UpdateDisplay();
        }

        private void BtnDec_Click(object sender, RoutedEventArgs e)
        {
            currentTime--;
            UpdateDisplay();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            currentTime = currentTime + GetDelta();
            UpdateDisplay();
        }

        private void BtnSub_Click(object sender, RoutedEventArgs e)
        {
            currentTime = currentTime - GetDelta();
            UpdateDisplay();
        }

        private void BtnCheckBool_Click(object sender, RoutedEventArgs e)
        {
            bool isNotMidnight = currentTime;
            if (!isNotMidnight)
            {
                MessageBox.Show("Проверка", "Да, сейчас полночь (00:00)");
            }
            else
            {
                MessageBox.Show("Нет, сейчас не полночь", "Проверка");
            }
        }

        private void BtnCheckByte_Click(object sender, RoutedEventArgs e)
        {
            byte hoursOnly = (byte)currentTime;
            MessageBox.Show($"Текущее количество часов: {hoursOnly}", "Значение часов");
        }
    }
}