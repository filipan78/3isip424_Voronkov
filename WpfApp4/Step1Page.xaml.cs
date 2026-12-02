using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class Step1Page : Page
    {
        public Step1Page()
        {
            InitializeComponent();

            // модель в первый список
            for (int i = 0; i < CarData.ModelNames.Length; i++)
            {
                ModelBox.Items.Add(CarData.ModelNames[i] + " - " + CarData.ModelPrices[i] + " руб.");
            }

            // двигатель во второй список
            for (int i = 0; i < CarData.EngineNames.Length; i++)
            {
                EngineBox.Items.Add(CarData.EngineNames[i] + " (+" + CarData.EnginePrices[i] + " руб.)");
            }

            // что пользователь выбрал раньше
            ModelBox.SelectedIndex = App.Config.ModelIndex;
            EngineBox.SelectedIndex = App.Config.EngineIndex;

            ShowPrice();
        }

        // выбрали другую модель
        private void ModelBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            App.Config.ModelIndex = ModelBox.SelectedIndex;
            ShowPrice();
        }

        // Сработает, когда выбрали другой двигатель
        private void EngineBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            App.Config.EngineIndex = EngineBox.SelectedIndex;
            ShowPrice();
        }

        private void ShowPrice()
        {
            PriceInfo.Text = "Базовая цена: " + App.Config.GetModelPrice() + " руб." + "Доплата за двигатель: " + App.Config.GetEnginePrice() + " руб.";

            TotalText.Text = "Итого: " + App.Config.GetTotalPrice() + " руб.";
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Step2Page());
        }
    }
}
