using System.Windows.Controls;

namespace RealEstateProject.Classes;

public class PasswordGroup(TextBox textBox, PasswordBox passwordBox, CheckBox checkBox)
{
    public string Password => Shown ? PasswordTextBox.Text : SecretPasswordBox.Password;

    private bool Shown => ShowPasswordsCheckBox.IsChecked == true;
    private TextBox PasswordTextBox { get; } = textBox;
    private PasswordBox SecretPasswordBox { get; } = passwordBox;
    private CheckBox ShowPasswordsCheckBox { get; } = checkBox;


    public void ShowPassword()
    {
        PasswordTextBox.Text = SecretPasswordBox.Password;
        RefreshPasswordsVisibility();
    }

    public void HidePassword()
    {
        SecretPasswordBox.Password = PasswordTextBox.Text;
        RefreshPasswordsVisibility();
    }

    private void RefreshPasswordsVisibility()
    {
        PasswordTextBox.SetToVisibleOrCollapsed(Shown);
        SecretPasswordBox.SetToVisibleOrCollapsed(!Shown);
    }
}
