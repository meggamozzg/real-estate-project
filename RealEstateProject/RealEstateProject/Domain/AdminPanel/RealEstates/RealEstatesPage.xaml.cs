using Accessibility;
using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Domain.AdminPanel;
using RealEstateProject.Domain.Common;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.ProfilePages
{
    public partial class RealEstatesPage : Page
    {
        public RealEstatesPage()
        {
            InitializeComponent();

            EditButton.SetToVisibleOrCollapsed(App.IsManagerOrHigher);
            DoActionButton.SetToVisibleOrCollapsed(App.IsConsultantOrHigher);
            DeleteButton.SetToVisibleOrCollapsed(App.IsManagerOrHigher);
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(RefreshList);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is RealEstate realEstate)
            {
                string statusTitle = realEstate.RealEstateStatus.Title;
                if (!CanEdit(statusTitle))
                {
                    App.ShowInfo($"Нельзя изменить объявление о недвижимости со статусом: \"{statusTitle}\".", "Изменение объявления о недвижимости");
                    return;
                }

                new EditRealEstateWindow(realEstate).ShowDialog();
                App.TryCatch(RefreshList);
                MainListView.SelectedItem = null;
            }
        }

        private void DoActionButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainListView.SelectedItem is RealEstate realEstate)
            {
                new DoActionWithRealEstateWindow(realEstate).ShowDialog();
                App.TryCatch(RefreshList);
                MainListView.SelectedItem = null;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Delete);

        private void ConsultantComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void RealEstateTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void DealTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void RealEstateStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void Load()
        {
            List<User> consultants = [new User() { UserName = "Все" }, .. App.Db.Users.Where(u => u.UserRole.Title == UserRoleKinds.Consultant).OrderBy(u => u.UserName).ToList()];
            List<RealEstateType> realEstateTypes = [new RealEstateType() { Title = "Все" }, .. App.Db.RealEstateTypes.OrderBy(ret => ret.Id).ToList()];
            List<DealType> dealTypes = [new DealType() { Title = "Все" }, .. App.Db.DealTypes.OrderBy(dt => dt.Id).ToList()];
            List<RealEstateStatus> statuses = [new RealEstateStatus() { Title = "Все" }, .. App.Db.RealEstateStatuses.OrderBy(res => res.Id).ToList()];

            ConsultantComboBox.ItemsSource = consultants;
            RealEstateTypeComboBox.ItemsSource = realEstateTypes;
            DealTypeComboBox.ItemsSource = dealTypes;
            RealEstateStatusComboBox.ItemsSource = statuses;
        }

        private void RefreshList()
        {
            if (!IsLoaded)
            {
                return;
            }

            if (ConsultantComboBox.SelectedItem is not User consultant
                || RealEstateTypeComboBox.SelectedItem is not RealEstateType realEstateType
                || DealTypeComboBox.SelectedItem is not DealType dealType
                || RealEstateStatusComboBox.SelectedItem is not RealEstateStatus realEstateStatus)
            {
                return;
            }

            string text = SearchTextBox.Text;
            App.ResetDbChanges();
            MainListView.ItemsSource = App.Db.RealEstates
                .Include(re => re.User)
                .Include(re => re.Consultant)
                .Include(re => re.RealEstateType)
                .Include(re => re.DealType)
                .Include(re => re.RealEstateStatus)
                .Where(re => consultant.Id == 0 || re.ConsultantId == consultant.Id)
                .Where(re => realEstateType.Id == 0 || re.RealEstateTypeId == realEstateType.Id)
                .Where(re => dealType.Id == 0 || re.DealTypeId == dealType.Id)
                .Where(re => realEstateStatus.Id == 0 || re.RealEstateStatusId == realEstateStatus.Id)
                .Where(re => string.IsNullOrWhiteSpace(text)
                             || (re.AddressName != null && re.AddressName.Contains(text))
                             || (re.Description != null && re.Description.Contains(text))
                             || (re.ModerationComment != null && re.ModerationComment.Contains(text)))
                .OrderByDescending(re => re.CreatedAt)
                .ToList();
        }

        private void RefreshButtons()
        {
            EditButton.IsEnabled = DeleteButton.IsEnabled = MainListView.SelectedItem is not null;

            DoActionButton.IsEnabled = false;
            DoActionButton.Content = "Действие неактивно";

            string statusTitle = MainListView.SelectedItem is RealEstate realEstate ? realEstate.RealEstateStatus.Title : "";
            (DoActionButton.IsEnabled, DoActionButton.Content) = statusTitle switch
            {
                RealEstateStatusKinds.AwaitingReview => (true, "Перейти к модерации"),
                RealEstateStatusKinds.Approved or RealEstateStatusKinds.InProcessOfRegistration => (true, "Перейти к оформлению"),
                _ => (false, DoActionButton.Content)
            };
        }

        private void Delete()
        {
            if (MainListView.SelectedItem is RealEstate realEstate)
            {
                string statusTitle = realEstate.RealEstateStatus.Title;
                if (!CanEdit(statusTitle))
                {
                    App.ShowError($"Нельзя удалить объявление о недвижимости со статусом \"{statusTitle}\".");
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
                    MainListView.SelectedItem = null;
                }
            }
        }

        private static bool CanEdit(string statusTitle) =>
            !string.IsNullOrWhiteSpace(statusTitle) && RealEstateStatusKinds.EditableStatuses.Contains(statusTitle);
    }
}
