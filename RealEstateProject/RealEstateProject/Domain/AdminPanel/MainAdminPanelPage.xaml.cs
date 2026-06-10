using RealEstateProject.Classes;
using RealEstateProject.Pages.ProfilePages;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class MainAdminPanelPage : Page
    {
        private readonly MainWindow _mainWindow;

        public MainAdminPanelPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            ConsultationRequestsRadioButton.SetToVisibleOrCollapsed(App.IsConsultantOrHigher);
            RealEstatesRadioButton.SetToVisibleOrCollapsed(App.IsConsultantOrHigher);
            UsersRadioButton.SetToVisibleOrCollapsed(App.IsManagerOrHigher);
            RealEstateTypesRadioButton.SetToVisibleOrCollapsed(App.IsAdmin);
            ReportsRadioButton.SetToVisibleOrCollapsed(App.IsManagerOrHigher);
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ToggleToFirstTab();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = (RadioButton)sender;
            string pageName = (string)radioButton.Content;
            Page page = GetPage(pageName);
            ChangePage(page);
        }

        public void ChangePage(Page page)
        {
            MainFrame.Navigate(page);
        }

        private void ToggleToFirstTab()
        {
            ResetTabs();
            ConsultationRequestsRadioButton.IsChecked = true;
        }

        private void ResetTabs()
        {
            ConsultationRequestsRadioButton.IsChecked = false;
            UsersRadioButton.IsChecked = false;
            RealEstatesRadioButton.IsChecked = false;
            RealEstateTypesRadioButton.IsChecked = false;
            ReportsRadioButton.IsChecked = false;
        }

        private Page GetPage(string pageName)
        {
            return pageName switch
            {
                "Записи на консультацию" => new ConsultationRequestsPage(_mainWindow),
                "Недвижимость" => new RealEstatesPage(),
                "Аккаунты" => new UsersPage(),
                "Характеристики недвижимости" => new RealEstateTypesPage(this),
                "Отчёты" => new MainReportsPage(),
                _ => throw new ArgumentException($"Название страницы не поддерживается {pageName}")
            };
        }
    }
}
