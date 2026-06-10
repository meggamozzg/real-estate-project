using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;

namespace RealEstateProject
{
    public partial class App : Application
    {
        public static readonly RealEstateDiplomContext Db = new();
        public static int UserId { get; private set; } = -1;
        public static string UserName { get; private set; } = UserRoleKinds.Guest;
        public static string UserRoleTitle { get; private set; } = UserRoleKinds.Guest;
        public static bool IsConsultantOrHigher => IsConsultant || IsManagerOrHigher;
        public static bool IsManagerOrHigher => IsManager || IsAdmin;
        public static bool IsConsultant => UserRoleTitle == UserRoleKinds.Consultant;
        public static bool IsManager => UserRoleTitle == UserRoleKinds.Manager;
        public static bool IsAdmin => UserRoleTitle == UserRoleKinds.Admin;

        public static void ResetDbChanges()
        {
            Db.ChangeTracker.Entries().ToList().ForEach(e => e.Reload());
        }

        public static void SetUser(User user)
        {
            UserId = user.Id;
            UserName = user.UserName;
            UserRoleTitle = user.UserRole.Title;
        }

        public static void ResetUser()
        {
            UserId = -1;
            UserName = UserRoleKinds.Guest;
            UserRoleTitle = UserRoleKinds.Guest;
        }

        public static bool IsDate(string? dateAsString)
        {
            var min = new DateOnly(1800, 1, 1);
            return DateOnly.TryParseExact(dateAsString, "dd-MM-yyyy", out DateOnly date) && date >= min;
        }

        public static bool IsYear(string? yearAsString)
        {
            var min = 1800;
            return DateOnly.TryParseExact(yearAsString, "yyyy", out DateOnly date) && date.Year >= min;
        }

        public static string GetDateAsString(DateTime date)
        {
            string month = date.Month switch
            {
                1 => "января",
                2 => "февраля",
                3 => "марта",
                4 => "апреля",
                5 => "мая",
                6 => "июня",
                7 => "июля",
                8 => "августа",
                9 => "сентября",
                10 => "октября",
                11 => "ноября",
                12 => "декабря",
                _ => throw new ArgumentException($"Неизвестный месяц: {date.Month}")
            };

            return $"{date.Day} {month} {date.Year}";
        }

        public static bool IsEmail(string? email)
        {
            email ??= "";
            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');
            bool hasName = at > 0;
            bool hasHostName = dot - at > 1;
            bool hasDomain = dot < email.Length - 1;
            return hasName && hasHostName && hasDomain;
        }

        public static void TryCatch(Action method)
        {
            try
            {
                method();
            }
            catch (Exception ex)
            {
                ShowSystemError(ex);
            }
        }

        public static void ShowInfo(string message, string caption) =>
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);

        public static void ShowError(string error) =>
            MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

        public static void ShowErrors(List<string> errors) =>
            MessageBox.Show(string.Join('\n', errors), "Ошибки", MessageBoxButton.OK, MessageBoxImage.Warning);

        public static void ShowSystemError(Exception exception)
        {
            string message = $"Непредвиденная ошибка. Подробности: {exception.Message}";
            MessageBox.Show(message, "Ошибка приложения", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static bool Ask(string message, string caption) =>
            MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
