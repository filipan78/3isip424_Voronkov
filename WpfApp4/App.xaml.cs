using System.Windows;

namespace WpfApp4
{
    public partial class App : Application
    {
        // Здесь хранится всё, что выбрал пользователь.
        // Слово static значит, что объект один на всю программу.
        // Из любой страницы к нему можно обратиться так: App.Config
        public static CarConfiguration Config = new CarConfiguration();
    }
}
