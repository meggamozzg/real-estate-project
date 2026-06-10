using RealEstateProject.Classes;
using RealEstateProject.Domain.Common;
using RealEstateProject.Entities;
using RealEstateProject.Pages;
using RealEstateProject.Pages.RealEstatePages;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject
{
    public partial class MainWindow : Window
    {
        private bool _forceClose = false;

        public MainWindow()
        {
            InitializeComponent();
            RefreshUserName();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => ToggleToFirstTab();

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !_forceClose && !App.Ask("Вы точно хотите выйти из приложения?", "Выход из приложения");
        }

        private void MainIconPanel_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e) => ToggleToFirstTab();

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = (RadioButton)sender;
            string pageName = (string)radioButton.Content;
            Page page = GetPage(pageName);
            ChangePage(page);
        }

        private void AddRealEstateButton_Click(object sender, RoutedEventArgs e) => new EditRealEstateWindow().ShowDialog();

        private void ProfilePanel_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ResetTabs();
            ChangePage(new MainProfilePage(this));
        }

        private RealEstateBrowserPage GetPage(string pageName)
        {
            string typeName = pageName switch
            {
                "Квартиры" => RealEstateTypeKinds.Flat,
                "Гаражи" => RealEstateTypeKinds.Garage,
                "Парковочные места" => RealEstateTypeKinds.ParkingSpot,
                "Дома" => RealEstateTypeKinds.House,
                "Земельные участки" => RealEstateTypeKinds.Land,
                _ => throw new ArgumentException($"Название страницы не поддерживается {pageName}")
            };

            var type = App.Db.RealEstateTypes.First(ret => ret.Title == typeName);
            return new RealEstateBrowserPage(this, type);
        }

        public void ChangePage(Page page) => 
            MainFrame.Navigate(page);

        public void GoBackPage() => 
            MainFrame.GoBack();

        public void ForceClose()
        {
            _forceClose = true;
            Close();
        }

        public void RefreshUserName() => 
            UserNameTextBlock.Text = App.UserName;

        public void ToggleToFirstTab()
        {
            ResetTabs();
            FlatsRadioButton.IsChecked = true;
        }

        private void ResetTabs()
        {
            FlatsRadioButton.IsChecked = false;
            GaragesRadioButton.IsChecked = false;
            ParkingSpotsRadioButton.IsChecked = false;
            HousesRadioButton.IsChecked = false;
            LandsRadioButton.IsChecked = false;
        }
    }
}