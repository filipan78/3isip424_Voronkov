using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class Step3Page : Page
    {
        public Step3Page()
        {
            InitializeComponent();

            SummaryText.Text = App.Config.GetCarSummary();
            TotalText.Text = "Итого: " + App.Config.GetTotalPrice() + " руб.";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step2Page());
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step4Page());
        }
    }
}
