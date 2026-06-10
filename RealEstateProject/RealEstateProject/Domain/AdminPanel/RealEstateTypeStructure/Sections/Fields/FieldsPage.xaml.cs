using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using RealEstateProject.Windows;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class FieldsPage : Page
    {
        private readonly MainAdminPanelPage _adminPanelPage;
        private readonly RealEstateType _realEstateType;
        private readonly Section _section;

        public FieldsPage(MainAdminPanelPage adminPanelPage, RealEstateType type, Section section)
        {
            InitializeComponent();
            _adminPanelPage = adminPanelPage;
            _realEstateType = type;
            _section = section;
            TitleTextBlock.Text = $"{type.Title}\\{section.Title}\\Поля";
            App.TryCatch(RefreshList);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _adminPanelPage.ChangePage(new SectionsPage(_adminPanelPage, _realEstateType));
        }

        private void AddFieldButton_Click(object sender, RoutedEventArgs e)
        {
            new EditFieldWindow(_realEstateType, _section).ShowDialog();
            App.TryCatch(RefreshList);
        }

        private void EditFieldButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is Field field)
            {
                new EditFieldWindow(_realEstateType, field).ShowDialog();
                App.TryCatch(RefreshList);
            }
        }

        private void DeleteFieldButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteField);

        private void MoveUpButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveUp);

        private void MoveDownButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveDown);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void RefreshList()
        {
            App.ResetDbChanges();

            var fields = App.Db.Fields
                .Include(f => f.FieldType)
                .Include(f => f.DealType)
                .Include(f => f.Section)
                .Include(f => f.FieldOptions)
                .Where(f => f.SectionId == _section.Id)
                .OrderBy(f => f.SortOrder)
                .ToList();

            foreach (var field in fields)
            {
                field.FieldOptions = [.. field.FieldOptions.OrderBy(fo => fo.SortOrder)];
            }

            MainListView.ItemsSource = fields;
        }

        private void DeleteField()
        {
            if (MainListView.SelectedItem is Field field)
            {
                if (field.IsRequired)
                {
                    App.ShowError("Нельзя удалить обязательное поле.");
                    return;
                }

                var messageBuilder = new StringBuilder();
                int realEstates = App.Db.RealEstates
                    .Where(re => RealEstateStatusKinds.ActiveStatuses.Contains(re.RealEstateStatus.Title))
                    .Where(re => re.RealEstateValues.Any(rev => rev.FieldId == field.Id))
                    .Count();
                int fieldOptions = field.FieldOptions.Count;

                if (realEstates > 0)
                {
                    messageBuilder.AppendLine($"Поле будет удалено из объявлений о недвижимости: {realEstates} шт.");
                }

                if (fieldOptions > 0)
                {
                    messageBuilder.AppendLine($"Будут удалены все варианты выбора этого поля: {fieldOptions} шт.");
                }

                messageBuilder.AppendLine("Вы точно хотите удалить поле?");

                if (App.Ask(messageBuilder.ToString(), "Удаление поля"))
                {
                    App.Db.RealEstateValues.RemoveRange(App.Db.RealEstateValues.Where(rev => rev.FieldId == field.Id));
                    App.Db.FieldOptions.RemoveRange(field.FieldOptions);
                    App.Db.Fields.Remove(field);

                    App.Db.Fields
                        .Where(f => f.SectionId == _section.Id && f.SortOrder > field.SortOrder)
                        .ToList()
                        .ForEach(f => f.SortOrder--);

                    App.Db.SaveChanges();
                    RefreshList();
                }
            }
        }

        private void MoveUp() => Move(-1);

        private void MoveDown() => Move(1);

        private void Move(int direction)
        {
            if (MainListView.SelectedItem is Field field)
            {
                var fields = (List<Field>)MainListView.ItemsSource;
                var current = fields.First(f => f.SortOrder == field.SortOrder);
                var another = fields.First(f => f.SortOrder == field.SortOrder + direction);

                (current.SortOrder, another.SortOrder) = (another.SortOrder, current.SortOrder);

                App.Db.SaveChanges();
                RefreshList();
                RefreshButtons();
            }
        }

        private void RefreshButtons()
        {
            bool selected = MainListView.SelectedItem is not null;
            EditFieldButton.IsEnabled = selected;
            DeleteFieldButton.IsEnabled = selected;

            if (MainListView.SelectedItem is Field field)
            {
                MoveUpButton.IsEnabled = field.HasPreviousSortOrder;
                MoveDownButton.IsEnabled = field.HasNextSortOrder;
            }
            else
            {
                MoveUpButton.IsEnabled = false;
                MoveDownButton.IsEnabled = false;
            }
        }
    }
}
