using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class Step5Page : Page
    {
        public Step5Page()
        {
            InitializeComponent();

            NameBox.Text = App.Config.Name;
            PhoneBox.Text = App.Config.Phone;
            EmailBox.Text = App.Config.Email;

            SummaryText.Text = App.Config.GetCarSummary() + "\n" +
                               "Итого: " + App.Config.GetTotalPrice() + " руб.\n\n" +
                               App.Config.GetCreditSummary();

            CheckFields();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CheckFields();
        }

        private void CheckFields()
        {
            string errors = "";

            if (IsNameCorrect(NameBox.Text) == false)
            {
                errors = errors + "Имя: минимум 2 символа.\n";
            }

            if (IsPhoneCorrect(PhoneBox.Text) == false)
            {
                errors = errors + "Телефон: только цифры, от 10 до 15.\n";
            }

            if (IsEmailCorrect(EmailBox.Text) == false)
            {
                errors = errors + "Почта: введите адрес, например ivan@mail.ru.\n";
            }

            ErrorText.Text = errors;

            SendButton.IsEnabled = (errors == "");
        }

        private bool IsNameCorrect(string name)
        {
            return name.Trim().Length >= 2;
        }

        private bool IsPhoneCorrect(string phone)
        {
            if (phone.Length < 10 || phone.Length > 15)
            {
                return false;
            }

            foreach (char symbol in phone)
            {
                if (symbol < '0' || symbol > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsEmailCorrect(string email)
        {
            if (email.Contains(" "))
            {
                return false;
            }

            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');

            if (at > 0 && dot > at + 1 && dot < email.Length - 1)
            {
                return true;
            }

            return false;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (SendButton.IsEnabled == true)
            {
                App.Config.Name = NameBox.Text.Trim();
                App.Config.Phone = PhoneBox.Text;
                App.Config.Email = EmailBox.Text;

                NavigationService.Navigate(new Step4Page());
                return;
            }
            MessageBoxResult answer = MessageBox.Show(
                "Поля заполнены не полностью. Введённые данные будут потеряны. Уйти?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (answer == MessageBoxResult.Yes)
            {
                App.Config.Name = "";
                App.Config.Phone = "";
                App.Config.Email = "";

                NavigationService.Navigate(new Step4Page());
            }
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            App.Config.Name = NameBox.Text.Trim();
            App.Config.Phone = PhoneBox.Text;
            App.Config.Email = EmailBox.Text;

            MessageBox.Show(
                "Спасибо, " + App.Config.Name + "! Заявка оформлена.\n\n" +
                "Телефон: " + App.Config.Phone + "\n" +
                "Почта: " + App.Config.Email + "\n\n" +
                SummaryText.Text,
                "Заявка");

            App.Config = new CarConfiguration();
            NavigationService.Navigate(new Step1Page());
        }
    }
}
