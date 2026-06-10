using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using System.Windows;
using System.Windows.Input;

namespace RealEstateProject
{
    public partial class LoginWindow : Window
    {
        private readonly PasswordGroup _passwordGroup;
        public LoginWindow()
        {
            InitializeComponent();
            _passwordGroup = new PasswordGroup(PasswordTextBox, SecretPasswordBox, ShowPasswordCheckBox);
        }

        private void ShowPasswordCheckBox_Checked(object sender, RoutedEventArgs e) => _passwordGroup.ShowPassword();

        private void ShowPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e) => _passwordGroup.HidePassword();

        private void LoginButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Login);

        private void RegistrationLinkTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            new RegistrationWindow().Show();
            Close();
        }

        private void Login()
        {
            string loginName = LoginNameTextBox.Text.Trim();
            string password = _passwordGroup.Password.Trim();

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(loginName))
            {
                errors.Add("Введите логин.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                errors.Add("Введите пароль. Он должен быть длинной 8 символов или больше.");
            }

            if (errors.Count > 0)
            {
                App.ShowErrors(errors);
                return;
            }

            var user = App.Db.Users.Include(u => u.UserRole).FirstOrDefault(u => u.LoginName == loginName);

            if (user is null)
            {
                App.ShowError("Неверный логин.");
                return;
            }

            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                App.ShowError("Неверный пароль.");
                return;
            }

            App.SetUser(user);

            App.ShowInfo($"Вы вошли в аккаунт!", "Вход");
            new MainWindow().Show();
            Close();
        }
    }
}
