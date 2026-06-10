using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Domain.Common;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.ProfilePages
{
    public partial class UserRealEstatesPage : Page
    {
        public UserRealEstatesPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(RefreshList);

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            new EditRealEstateWindow().ShowDialog();
            App.TryCatch(RefreshList);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is RealEstate realEstate && CanEdit(realEstate.RealEstateStatus.Title))
            {
                new EditRealEstateWindow(realEstate).ShowDialog();
                App.TryCatch(RefreshList);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Delete);

        private void DraftCheckBox_Checked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshList);

        private void DraftCheckBox_Unchecked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void RefreshList()
        {
            if (!IsLoaded)
            {
                return;
            }

            bool showDrafts = DraftCheckBox.IsChecked == true;
            App.ResetDbChanges();
            MainListView.ItemsSource = App.Db.RealEstates
                .Include(re => re.User)
                .Include(re => re.Consultant)
                .Include(re => re.RealEstateType)
                .Include(re => re.DealType)
                .Include(re => re.RealEstateStatus)
                .Where(re => re.UserId == App.UserId)
                .Where(re => showDrafts || re.RealEstateStatus.Title != RealEstateStatusKinds.Draft)
                .OrderByDescending(re => re.UpdatedAt)
                .ToList();
        }

        private void RefreshButtons() =>
            EditButton.IsEnabled = DeleteButton.IsEnabled = MainListView.SelectedItem is not null;

        private void Delete()
        {
            if (MainListView.SelectedItem is RealEstate realEstate)
            {
                string statusTitle = realEstate.RealEstateStatus.Title;
                if (!CanEdit(statusTitle))
                {
                    App.ShowInfo($"Нельзя удалить объявление о недвижимости со статусом \"{statusTitle}\".", "Удаление объявления о недвижимости");
                    return;
                }

                if (App.Ask("Вы точно хотите удалить объявление о недвижимости?", "Удаление объявления о недвижимости"))
                {
                    App.Db.PriceHistories.RemoveRange(App.Db.PriceHistories.Where(ph => ph.RealEstateId == realEstate.Id));
                    App.Db.ConsultationRequests.RemoveRange(App.Db.ConsultationRequests.Where(cr => cr.RealEstateId == realEstate.Id));
                    App.Db.MediaFiles.RemoveRange(App.Db.MediaFiles.Where(mf => mf.RealEstateId == realEstate.Id));
                    App.Db.RealEstateValues.RemoveRange(App.Db.RealEstateValues.Where(rev => rev.RealEstateId == realEstate.Id));
                    App.Db.RealEstates.Remove(realEstate);
                    App.Db.SaveChanges();
                    RefreshList();
                }
            }
        }

        private static bool CanEdit(string statusTitle) =>
            !string.IsNullOrWhiteSpace(statusTitle) && RealEstateStatusKinds.EditableStatuses.Contains(statusTitle);
    }
}
