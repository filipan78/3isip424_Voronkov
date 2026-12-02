using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class Step4Page : Page
    {
        public Step4Page()
        {
            InitializeComponent();

            PercentSlider.Value = App.Config.DownPaymentPercent;
            MonthsSlider.Value = App.Config.Months;

            ShowCredit();
        }

        private void Percent_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (CreditText == null)
            {
                return;
            }

            App.Config.DownPaymentPercent = (int)PercentSlider.Value;
            ShowCredit();
        }

        private void Months_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (CreditText == null)
            {
                return;
            }

            App.Config.Months = (int)MonthsSlider.Value;
            ShowCredit();
        }

        private void ShowCredit()
        {
            TotalText.Text = "Стоимость автомобиля: " + App.Config.GetTotalPrice() + " руб.";
            PercentText.Text = "Первоначальный взнос: " + App.Config.DownPaymentPercent + "%";
            MonthsText.Text = "Срок кредита: " + App.Config.Months + " мес. (от 12 до 96)";
            CreditText.Text = App.Config.GetCreditSummary();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step3Page());
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step5Page());
        }
    }
}
