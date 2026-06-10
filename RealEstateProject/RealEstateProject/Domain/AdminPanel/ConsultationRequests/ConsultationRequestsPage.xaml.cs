using Microsoft.EntityFrameworkCore;
using RealEstateProject.Domain.AdminPanel.ConsultationRequests;
using RealEstateProject.Domain.RealEstateBrowser;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class ConsultationRequestsPage : Page
    {
        private readonly MainWindow _mainWindow;

        public ConsultationRequestsPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(RefreshList);
        }

        private void OpenRequestButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(OpenRequest);

        private void OpenRealEstateButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(OpenRealEstate);

        private void DeleteButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteRequest);

        private void ConsultationStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void HasPlannedViewingCheckBox_Checked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshList);

        private void HasPlannedViewingCheckBox_Unchecked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void Load()
        {
            List<ConsultationStatus> statuses = [new ConsultationStatus() { Title = "Все" }, .. App.Db.ConsultationStatuses.OrderBy(cs => cs.Id)];
            ConsultationStatusComboBox.ItemsSource = statuses;
        }

        private void RefreshList()
        {
            if (!IsLoaded || ConsultationStatusComboBox.SelectedItem is not ConsultationStatus status)
            {
                return;
            }

            bool onlyWithViewing = HasPlannedViewingCheckBox.IsChecked == true;
            MainListView.ItemsSource = App.Db.ConsultationRequests
                .Include(cr => cr.RealEstate)
                .ThenInclude(re => re.MediaFiles)
                .Include(cr => cr.User)
                .Include(cr => cr.Consultant)
                .Include(cr => cr.ConsultationStatus)
                .Where(cr => status.Id == 0 || cr.ConsultationStatusId == status.Id)
                .Where(cr => !onlyWithViewing || cr.HasPlannedViewing)
                .OrderByDescending(cr => cr.CreatedAt)
                .ToList();
        }

        private void OpenRequest()
        {
            if (MainListView.SelectedItem is ConsultationRequest request)
            {
                new EditConsultationRequestWindow(request).ShowDialog();
                RefreshList();
            }
        }

        private void OpenRealEstate()
        {
            if (MainListView.SelectedItem is ConsultationRequest request)
            {
                _mainWindow.ChangePage(new SeeRealEstatePage(_mainWindow, request.RealEstate));
                RefreshList();
            }
        }

        private void DeleteRequest()
        {
            if (MainListView.SelectedItem is ConsultationRequest request)
            {
                if (App.Ask("Вы точно хотите удалить консультацию?", "Удаление консультации"))
                {
                    App.Db.ConsultationRequests.Remove(request);
                    App.Db.SaveChanges();
                    RefreshList();
                }
            }
        }

        private void RefreshButtons() =>
            OpenRequestButton.IsEnabled = OpenRealEstateButton.IsEnabled = DeleteButton.IsEnabled = MainListView.SelectedItem != null;
    }
}
