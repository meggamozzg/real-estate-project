using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using System.Windows;

namespace RealEstateProject.Windows
{
    public partial class ChangePasswordWindow : Window
    {
        private readonly PasswordGroup _oldPasswordGroup;
        private readonly PasswordGroup _newPasswordGroup;

        public ChangePasswordWindow()
        {
            InitializeComponent();
            _oldPasswordGroup = new PasswordGroup(OldPasswordTextBox, OldSecretPasswordBox, ShowPasswordsCheckBox);
            _newPasswordGroup = new PasswordGroup(NewPasswordTextBox, NewSecretPasswordBox, ShowPasswordsCheckBox);
        }

        private void ShowPasswordsCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            _oldPasswordGroup.ShowPassword();
            _newPasswordGroup.ShowPassword();
        }

        private void ShowPasswordsCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            _oldPasswordGroup.HidePassword();
            _newPasswordGroup.HidePassword();
        }

        private void ChangePasswordButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(ChangePassword);

        private void ChangePassword()
        {
            string oldPassword = _oldPasswordGroup.Password;
            string newPassword = _newPasswordGroup.Password;
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(oldPassword) || oldPassword.Length < 8)
            {
                errors.Add("Введите текущий пароль. Он должен быть длинной 8 символов или больше.");
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                errors.Add("Введите новый пароль. Он должен быть длинной 8 символов или больше.");
            }

            if (errors.Count > 0)
            {
                App.ShowErrors(errors);
                return;
            }

            var user = App.Db.Users.Include(u => u.UserRole).First(u => u.Id == App.UserId);

            if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
            {
                App.ShowError("Неверный текущий пароль. Попробуйте снова.");
                return;
            }

            if (oldPassword == newPassword)
            {
                App.ShowError("Текущий и новый пароль не должны совпадать.");
                return;
            }

            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            App.Db.SaveChanges();

            App.ShowInfo($"Пароль успешно изменён!", "Аккаунт");
            Close();
        }
    }
}
