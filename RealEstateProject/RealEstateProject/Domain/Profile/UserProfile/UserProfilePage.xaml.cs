using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using RealEstateProject.Pages.AdminPanel;
using RealEstateProject.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace RealEstateProject.Pages.ProfilePages
{
    public partial class UserProfilePage : Page
    {
        private readonly MainWindow _mainWindow;
        private User _user = null!;

        public UserProfilePage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            App.TryCatch(ReloadUser);
        }

        private void PasswordLinkTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            new ChangePasswordWindow().ShowDialog();
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            new EditUserWindow(_user).ShowDialog();
            App.TryCatch(ReloadUser);
        }

        private void OpenAdminPanelButton_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.ChangePage(new MainAdminPanelPage(_mainWindow));
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (App.Ask("Вы точно хотите выйти из аккаунта?", "Выход из аккаунта"))
            {
                App.ResetUser();
                new LoginWindow().Show();
                _mainWindow.ForceClose();
            }
        }

        private void ReloadUser()
        {
            App.ResetDbChanges();
            DataContext = _user = null!;
            DataContext = _user = App.Db.Users.Include(u => u.UserRole).First(u => u.Id == App.UserId);
            App.SetUser(_user);
            _mainWindow.RefreshUserName();
            OpenAdminPanelButton.SetToVisibleOrCollapsed(App.IsConsultantOrHigher);
        }
    }
}
