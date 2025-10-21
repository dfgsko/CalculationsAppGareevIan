using System;
using System.Threading;
using System.Windows;
using System.Numerics;

namespace CalculationsAppGareevIan
{
    public partial class MainWindow : Window
    {
        private Calculator calculator = new Calculator();

        public MainWindow()
        {
            InitializeComponent();

            calculator.OnFactDone += OnFactorialComplete;
            calculator.OnFactMinusDone += OnFactorialMinusOneComplete;
            calculator.OnAddDone += OnAddTwoComplete;
            calculator.OnLoopDone += OnLoopComplete;
        }

        private void BtnFactorial_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtValue.Text, out int value))
            {
                calculator.FactorialValue = value;
                Thread t = new Thread(calculator.ComputeFactorial);
                t.IsBackground = true;
                t.Start();
            }
        }

        private void BtnFactorialMinus_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtValue.Text, out int value))
            {
                calculator.FactorialMinusValue = value;
                Thread t = new Thread(calculator.ComputeFactorialMinusOne);
                t.IsBackground = true;
                t.Start();
            }
        }

        private void BtnAddTwo_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtValue.Text, out int value))
            {
                calculator.AddValue = value;
                Thread t = new Thread(calculator.ComputeAddTwo);
                t.IsBackground = true;
                t.Start();
            }
        }

        private void BtnLoop_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtValue.Text, out int value))
            {
                calculator.LoopIterations = value;
                Thread t = new Thread(calculator.ExecuteLoop);
                t.IsBackground = true;
                t.Start();
            }
        }

        private void OnFactorialComplete(BigInteger result, double total, double duration)
        {
            Dispatcher.Invoke(() =>
            {
                lblStatus.Text = $"Факториал: {result}";
                lblTotal.Text = $"Всего вычислений: {total}";
                lblDuration.Text = $"Время выполнения: {duration:F2} мс";
            });
        }

        private void OnFactorialMinusOneComplete(BigInteger result, double total, double duration)
        {
            Dispatcher.Invoke(() =>
            {
                lblStatus.Text = $"Факториал-1: {result}";
                lblTotal.Text = $"Всего вычислений: {total}";
                lblDuration.Text = $"Время выполнения: {duration:F2} мс";
            });
        }

        private void OnAddTwoComplete(int result, double total, double duration)
        {
            Dispatcher.Invoke(() =>
            {
                lblStatus.Text = $"Прибавить 2: {result}";
                lblTotal.Text = $"Всего вычислений: {total}";
                lblDuration.Text = $"Время выполнения: {duration:F2} мс";
            });
        }

        private void OnLoopComplete(double total, int count, double duration)
        {
            Dispatcher.Invoke(() =>
            {
                lblStatus.Text = $"Цикл завершён ({count} итераций)";
                lblTotal.Text = $"Всего вычислений: {total}";
                lblDuration.Text = $"Время выполнения: {duration:F2} мс";
            });
        }
    }
}