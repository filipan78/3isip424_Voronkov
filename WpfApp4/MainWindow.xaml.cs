using System.Windows;
using System.Windows.Navigation;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new Step1Page());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            int step = 1;

            if (e.Content is Step2Page) { step = 2; }
            if (e.Content is Step3Page) { step = 3; }
            if (e.Content is Step4Page) { step = 4; }
            if (e.Content is Step5Page) { step = 5; }

            StepProgress.Value = step;
            StepText.Text = "Шаг " + step + " из 5";
        }
    }
}
