using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Final;

namespace Final
{
    public partial class Welcome : Window
    {
        private DispatcherTimer timer;
        private int progressValue = 0;

        public Welcome()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (progressValue < 100)
            {
                progressValue += 2;
                progressBar.Value = progressValue;
            }
            else
            {
                timer.Stop();
                Login login = new Login();
                login.Show();

                this.Close();
            }
        }
    }
}
