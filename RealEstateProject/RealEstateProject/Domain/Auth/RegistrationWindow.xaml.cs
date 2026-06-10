using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Input;

namespace RealEstateProject
{
    public partial class RegistrationWindow : Window
    {
        private readonly PasswordGroup _passwordGroup;

        public RegistrationWindow()
        {
            InitializeComponent();
            _passwordGroup = new PasswordGroup(PasswordTextBox, SecretPasswordBox, ShowPasswordCheckBox);
        }

        private void ShowPasswordCheckBox_Checked(object sender, RoutedEventArgs e) => _passwordGroup.ShowPassword();

        private void ShowPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e) => _passwordGroup.HidePassword();

        private void CreateAccountButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(CreateAccount);

        private void LoginLinkTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => GoToLoginWindow();

        private void CreateAccount()
        {
            string userName = UserNameTextBox.Text.Trim();
            string emailName = EmailNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string loginName = LoginNameTextBox.Text.Trim();
            string password = _passwordGroup.Password.Trim();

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
                errors.Add("Почта введена некорректно.");
            }

            if (!PhoneTextBox.IsMaskFull)
            {
                errors.Add("Введите полностью номер телефона.");
            }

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

            bool isLoginTaken = App.Db.Users.Any(u => u.LoginName == loginName);

            if (isLoginTaken)
            {
                App.ShowError("Логин уже занят. Попробуйте ввести другой.");
                return;
            }

            var defaultUserRoleId = App.Db.UserRoles.First(ur => ur.Title == "Пользователь").Id;
            var user = new User()
            {
                UserName = userName,
                EmailName = emailName,
                Phone = phone,
                LoginName = loginName,
                PasswordHash = PasswordHasher.HashPassword(password),
                CreatedAt = DateTime.Now,
                UserRoleId = defaultUserRoleId
            };

            App.Db.Users.Add(user);
            App.Db.SaveChanges();

            App.ShowInfo($"Аккаунт создан! Ваш логин: {loginName}.", "Создание аккаунта");
            GoToLoginWindow();
        }

        private void GoToLoginWindow()
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
