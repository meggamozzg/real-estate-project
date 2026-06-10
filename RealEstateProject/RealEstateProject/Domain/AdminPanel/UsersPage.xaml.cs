using Microsoft.EntityFrameworkCore;
using RealEstateProject.Entities;
using RealEstateProject.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.ProfilePages
{
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(RefreshList);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is User user)
            {
                new EditUserWindow(user).ShowDialog();
                App.TryCatch(RefreshList);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteAccount);

        private void UserRoleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshButtons();

        private void Load()
        {
            List<UserRole> roles = [new UserRole() { Title = "Все" }, .. App.Db.UserRoles.OrderBy(ur => ur.Id).ToList()];
            UserRoleComboBox.ItemsSource = roles;
        }

        private void RefreshList()
        {
            if (!IsLoaded)
            {
                return;
            }

            if (UserRoleComboBox.SelectedItem is not UserRole role)
            {
                return;
            }

            string text = SearchTextBox.Text;
            App.ResetDbChanges();
            MainListView.ItemsSource = App.Db.Users
                .Include(u => u.UserRole)
                .Where(u => role.Id == 0 || u.UserRoleId == role.Id)
                .Where(u => string.IsNullOrWhiteSpace(text) || u.UserName.Contains(text)
                            || (u.EmailName != null && u.EmailName.Contains(text))
                            || (u.EmailName != null && u.LoginName.Contains(text)))
                .ToList();
        }

        private void DeleteAccount()
        {
            if (MainListView.SelectedItem is User user)
            {
                if (user.RealEstateUsers.Count > 0 || user.RealEstateConsultants.Count > 0)
                {
                    App.ShowError("Нельзя удалить пользователя, если у него есть объявления или он проверял объявления.");
                    return;
                }

                if (App.Ask("Вы точно хотите удалить этот аккаунт?", "Удаление аккаунта"))
                {
                    App.Db.Users.Remove(user);
                    App.Db.SaveChanges();
                    RefreshList();
                }
            }
        }

        private void RefreshButtons()
        {
            bool selected = MainListView.SelectedItem is not null;
            EditButton.IsEnabled = selected;
            DeleteButton.IsEnabled = selected;
        }
    }
}
