using RealEstateProject.Pages.ProfilePages;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages
{
    public partial class MainProfilePage : Page
    {
        private readonly MainWindow _mainWindow;

        public MainProfilePage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            ToggleToFirstTab();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = (RadioButton)sender;
            string pageName = (string)radioButton.Content;
            Page page = GetPage(pageName);
            ChangePage(page);
        }

        private void ToggleToFirstTab()
        {
            ResetTabs();
            YourProfileRadioButton.IsChecked = true;
        }

        private void ResetTabs()
        {
            YourProfileRadioButton.IsChecked = false;
            UserRealEstatesRadioButton.IsChecked = false;
            UserConsultationRequestsRadioButton.IsChecked = false;
        }

        private Page GetPage(string pageName)
        {
            return pageName switch
            {
                "Ваш профиль" => new UserProfilePage(_mainWindow),
                "Мои объявления о недвижимости" => new UserRealEstatesPage(),
                "Мои записи на консультацию" => new UserConsultationRequestsPage(_mainWindow),
                _ => throw new ArgumentException($"Название страницы не поддерживается {pageName}")
            };
        }

        private void ChangePage(Page page)
        {
            MainFrame.Navigate(page);
        }
    }
}
