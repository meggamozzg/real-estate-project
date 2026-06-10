using Microsoft.EntityFrameworkCore;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class RealEstateTypesPage : Page
    {
        private readonly MainAdminPanelPage _adminPanelPage;

        public RealEstateTypesPage(MainAdminPanelPage adminPanelPage)
        {
            InitializeComponent();
            _adminPanelPage = adminPanelPage;
            App.TryCatch(RefreshList);
        }

        private void EditSectionButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is RealEstateType type)
            {
                _adminPanelPage.ChangePage(new SectionsPage(_adminPanelPage, type));
            }
        }

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EditSectionButton.IsEnabled = MainListView.SelectedItem is not null;
        }

        private void RefreshList()
        {
            App.ResetDbChanges();
            MainListView.ItemsSource = App.Db.RealEstateTypes
                .Include(ret => ret.Sections.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Fields.OrderBy(f => f.SortOrder))
                .ToList();
        }
    }
}
