using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;

namespace RealEstateProject.Windows
{
    public partial class EditUserWindow : Window
    {
        private readonly User _user;

        public EditUserWindow(User user)
        {
            InitializeComponent();
            DataContext = _user = user;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void SaveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Save);

        private void Load()
        {
            UserRoleComboBox.ItemsSource = App.Db.UserRoles.OrderBy(ur => ur.Id).ToList();
            UserRolePanel.SetToVisibleOrCollapsed(App.IsManagerOrHigher && _user.Id != App.UserId);
        }

        private void Save()
        {
            string userName = UserNameTextBox.Text;
            string emailName = EmailNameTextBox.Text;
            string loginName = LoginNameTextBox.Text;

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(userName))
            {
                errors.Add("Введите имя.");
            }

            if (string.IsNullOrWhiteSpace(emailName))
            {
                errors.Add("Введите электронную почту, например, \"sobaka@mail.com\".");
            }
            else if (!App.IsEmail(emailName))
            {
                errors.Add("Почта введена некорретно.");
            }

            if (!PhoneTextBox.IsMaskFull)
            {
                errors.Add("Введите полностью номер телефона.");
            }

            if (string.IsNullOrWhiteSpace(loginName))
            {
                errors.Add("Введите логин.");
            }

            if (UserRoleComboBox.SelectedItem is null)
            {
                errors.Add("Выберите роль.");
            }

            if (errors.Count > 0)
            {
                App.ShowErrors(errors);
                return;
            }

            bool isLoginTaken = App.Db.Users.Any(u => u.Id != _user.Id && u.LoginName == loginName);

            if (isLoginTaken)
            {
                App.ShowError("Логин уже занят. Попробуйте ввести другой.");
                return;
            }

            App.Db.SaveChanges();
            App.ShowInfo($"Аккаунт изменён! Ваш логин: {loginName}.", "Изменение аккаунта");
            Close();
        }
    }
}
