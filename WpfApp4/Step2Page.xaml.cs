using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class Step2Page : Page
    {
        public Step2Page()
        {
            InitializeComponent();

            for (int i = 0; i < CarData.ColorNames.Length; i++)
            {
                ColorBox.Items.Add(CarData.ColorNames[i] + " (+" + CarData.ColorPrices[i] + " руб.)");
            }

            ColorBox.SelectedIndex = App.Config.ColorIndex;

            Option1Box.Content = CarData.OptionNames[0] + " (+" + CarData.OptionPrices[0] + " руб.)";
            Option2Box.Content = CarData.OptionNames[1] + " (+" + CarData.OptionPrices[1] + " руб.)";
            Option3Box.Content = CarData.OptionNames[2] + " (+" + CarData.OptionPrices[2] + " руб.)";
            Option4Box.Content = CarData.OptionNames[3] + " (+" + CarData.OptionPrices[3] + " руб.)";
            Option5Box.Content = CarData.OptionNames[4] + " (+" + CarData.OptionPrices[4] + " руб.)";

            Option1Box.IsChecked = App.Config.Option1;
            Option2Box.IsChecked = App.Config.Option2;
            Option3Box.IsChecked = App.Config.Option3;
            Option4Box.IsChecked = App.Config.Option4;
            Option5Box.IsChecked = App.Config.Option5;

            ShowPrice();
        }

        private void ColorBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            App.Config.ColorIndex = ColorBox.SelectedIndex;
            ShowPrice();
        }

        private void Option_Click(object sender, RoutedEventArgs e)
        {
            App.Config.Option1 = Option1Box.IsChecked == true;
            App.Config.Option2 = Option2Box.IsChecked == true;
            App.Config.Option3 = Option3Box.IsChecked == true;
            App.Config.Option4 = Option4Box.IsChecked == true;
            App.Config.Option5 = Option5Box.IsChecked == true;

            ShowPrice();
        }

        private void ShowPrice()
        {
            PriceInfo.Text = "Базовая цена: " + App.Config.GetModelPrice() + " руб.\n" +
                             "Двигатель: " + App.Config.GetEnginePrice() + " руб.\n" +
                             "Цвет: " + App.Config.GetColorPrice() + " руб.\n" +
                             "Опции: " + App.Config.GetOptionsPrice() + " руб.";

            TotalText.Text = "Итого: " + App.Config.GetTotalPrice() + " руб.";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step1Page());
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step3Page());
        }
    }
}
