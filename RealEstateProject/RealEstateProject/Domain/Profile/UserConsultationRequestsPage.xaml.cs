using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Domain.RealEstateBrowser;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.ProfilePages
{
    public partial class UserConsultationRequestsPage : Page
    {
        private readonly MainWindow _mainWindow;

        public UserConsultationRequestsPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(RefreshList);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(CancelRequest);

        private void OpenRealEstateButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(OpenRealEstate);

        private void ConsultationStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void Load()
        {
            List<ConsultationStatus> statuses = [new ConsultationStatus() { Title = "Все" }, .. App.Db.ConsultationStatuses.OrderBy(cs => cs.Id)];
            ConsultationStatusComboBox.ItemsSource = statuses;
            ConsultationStatusComboBox.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            if (!IsLoaded || ConsultationStatusComboBox.SelectedItem is not ConsultationStatus status)
            {
                return;
            }

            MainListView.ItemsSource = App.Db.ConsultationRequests
                .Include(cr => cr.RealEstate)
                .ThenInclude(re => re.MediaFiles)
                .Include(cr => cr.User)
                .Include(cr => cr.Consultant)
                .Include(cr => cr.ConsultationStatus)
                .Where(cr => cr.UserId == App.UserId)
                .Where(cr => status.Id == 0 || cr.ConsultationStatusId == status.Id)
                .OrderByDescending(cr => cr.CreatedAt)
                .ToList();
        }

        private void CancelRequest()
        {
            if (MainListView.SelectedItem is ConsultationRequest request)
            {
                if (request.ConsultationStatus.Title != ConsultationStatusKinds.Planned)
                {
                    App.ShowInfo($"Отменить консультацию можно только со статусом \"{ConsultationStatusKinds.Planned}\".",
                        "Отмена консультации");
                    return;
                }

                if (App.Ask("Вы точно хотите отменить консультацию?", "Отмена консультации"))
                {
                    int cancelledStatusId = App.Db.ConsultationStatuses.First(cs => cs.Title == ConsultationStatusKinds.Cancelled).Id;
                    request.ConsultationStatusId = cancelledStatusId;
                    App.Db.SaveChanges();
                    RefreshList();
                    MainListView.SelectedItem = null;
                }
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

        private void RefreshButtons() =>
            CancelButton.IsEnabled = OpenRealEstateButton.IsEnabled = MainListView.SelectedItem != null;
    }
}
