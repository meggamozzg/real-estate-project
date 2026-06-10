using Microsoft.EntityFrameworkCore;
using RealEstateProject.Entities;
using RealEstateProject.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class SectionsPage : Page
    {
        private readonly MainAdminPanelPage _adminPanelPage;
        private readonly RealEstateType _realEstateType;

        public SectionsPage(MainAdminPanelPage adminPanelPage, RealEstateType type)
        {
            InitializeComponent();
            _adminPanelPage = adminPanelPage;
            _realEstateType = type;
            TitleTextBlock.Text = $"{type.Title}\\Разделы";
            App.TryCatch(RefreshList);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _adminPanelPage.ChangePage(new RealEstateTypesPage(_adminPanelPage));
        }

        private void AddSectionButton_Click(object sender, RoutedEventArgs e)
        {
            new EditSectionWindow(_realEstateType).ShowDialog();
            App.TryCatch(RefreshList);
        }

        private void EditSectionButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is Section section)
            {
                new EditSectionWindow(section).ShowDialog();
                App.TryCatch(RefreshList);
            }
        }

        private void EditFieldsButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is Section section)
            {
                _adminPanelPage.ChangePage(new FieldsPage(_adminPanelPage, _realEstateType, section));
            }
        }

        private void DeleteSectionButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteSection);

        private void MoveUpButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveUp);

        private void MoveDownButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveDown);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void RefreshList()
        {
            App.ResetDbChanges();
            MainListView.ItemsSource = App.Db.Sections
                .Include(s => s.Fields.OrderBy(f => f.SortOrder))
                .Where(s => s.RealEstateTypeId == _realEstateType.Id)
                .OrderBy(s => s.SortOrder)
                .ToList();
        }

        private void DeleteSection()
        {
            if (MainListView.SelectedItem is Section section)
            {
                if (section.Fields.Count > 0)
                {
                    App.ShowInfo("Раздел нельзя удалить, пока в нём есть поля. Переместите поля в другой раздел или удалите их.", "Удаление раздела");
                    return;
                }

                if (App.Ask("Вы точно хотите удалить раздел?", "Удаление раздела"))
                {
                    App.Db.Sections.Remove(section);

                    App.Db.Sections
                        .Where(s => s.RealEstateTypeId == _realEstateType.Id && s.SortOrder > section.SortOrder)
                        .ToList()
                        .ForEach(s => s.SortOrder--);

                    App.Db.SaveChanges();
                    RefreshList();
                }
            }
        }

        private void MoveUp() => Move(-1);

        private void MoveDown() => Move(1);

        private void Move(int direction)
        {
            if (MainListView.SelectedItem is Section section)
            {
                var sections = (List<Section>)MainListView.ItemsSource;
                var current = sections.First(s => s.SortOrder == section.SortOrder);
                var another = sections.First(s => s.SortOrder == section.SortOrder + direction);

                (current.SortOrder, another.SortOrder) = (another.SortOrder, current.SortOrder);

                App.Db.SaveChanges();
                RefreshList();
                RefreshButtons();
            }
        }

        private void RefreshButtons()
        {
            bool selected = MainListView.SelectedItem is not null;
            EditSectionButton.IsEnabled = selected;
            EditFieldsButton.IsEnabled = selected;
            DeleteSectionButton.IsEnabled = selected;

            if (MainListView.SelectedItem is Section section)
            {
                MoveUpButton.IsEnabled = section.HasPreviousSortOrder;
                MoveDownButton.IsEnabled = section.HasNextSortOrder;
            }
            else
            {
                MoveUpButton.IsEnabled = false;
                MoveDownButton.IsEnabled = false;
            }
        }
    }
}
