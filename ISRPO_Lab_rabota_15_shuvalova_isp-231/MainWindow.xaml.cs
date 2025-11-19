using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;


namespace FocusTimer
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private TimeSpan timeLeft;
        private TimeSpan workTime;


        public MainWindow()
        {
            InitializeComponent();


            DurationComboBox.Items.Add(TimeSpan.FromMinutes(15));
            DurationComboBox.Items.Add(TimeSpan.FromMinutes(25));
            DurationComboBox.Items.Add(TimeSpan.FromMinutes(45));
            DurationComboBox.SelectedItem = TimeSpan.FromMinutes(25); 



            workTime = (TimeSpan)DurationComboBox.SelectedItem;
            timeLeft = workTime;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            UpdateTimeDisplay();
        }


        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Start(); 
        }


        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop(); 
            workTime = (TimeSpan)DurationComboBox.SelectedItem; 
            timeLeft = workTime; 
            UpdateTimeDisplay(); 
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > TimeSpan.Zero)
            {
                timeLeft = timeLeft.Subtract(TimeSpan.FromSeconds(1)); 
                UpdateTimeDisplay(); 
            }
            else
            {
                timer.Stop(); 
                MessageBox.Show("Время вышло!"); 
            }
        }


        private void UpdateTimeDisplay()
        {
            TimeTextBlock.Text = timeLeft.ToString(@"mm\:ss"); 
        }


        private void DurationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            workTime = (TimeSpan)DurationComboBox.SelectedItem; 
            timeLeft = workTime; 
            UpdateTimeDisplay(); 
        }
    }
}
