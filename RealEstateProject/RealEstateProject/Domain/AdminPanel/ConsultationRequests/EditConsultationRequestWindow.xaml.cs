using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;

namespace RealEstateProject.Domain.AdminPanel.ConsultationRequests
{
    public partial class EditConsultationRequestWindow : Window
    {
        private readonly ConsultationRequest _request;
        private bool _changesSaved = false;

        public EditConsultationRequestWindow(ConsultationRequest request)
        {
            InitializeComponent();
            DataContext = _request = request;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !_changesSaved && !App.Ask("Вы точно хотите выйти?", "Выход из окна консультации по недвижимости");
        }

        private void CompleteButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(CompleteRequest);

        private void CancelButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(CancelRequest);

        private void Load()
        {
            bool isEdit = _request.ConsultationStatus.Title == ConsultationStatusKinds.Planned && App.IsConsultantOrHigher;
            FeedbackTextBox.IsReadOnly = !isEdit;
            CompleteButton.SetToVisibleOrCollapsed(isEdit);
            CancelButton.SetToVisibleOrCollapsed(isEdit);
        }

        private void CompleteRequest()
        {
            if (_request.ConsultationStatus.Title != ConsultationStatusKinds.Planned)
            {
                App.ShowInfo($"Завершить консультацию можно только со статусом \"{ConsultationStatusKinds.Planned}\".",
                    "Завершение консультации");
                return;
            }

            if (_request.HasPlannedViewing && _request.EndingAt >= DateTime.Now)
            {
                App.ShowInfo($"Нельзя завершить консультацию пока не завершён по времени просмотр недвижимости.",
                    "Завершение консультации");
                return;
            }

            if (string.IsNullOrWhiteSpace(_request.Feedback))
            {
                App.ShowInfo($"Для завершения консультации необходимо написать обратную связь.",
                    "Завершение консультации");
                return;
            }

            if (App.Ask("Вы точно хотите завершить консультацию?", "Завершение консультации"))
            {
                var user = App.Db.Users.First(u => u.Id == App.UserId);
                int completedStatusId = App.Db.ConsultationStatuses.First(cs => cs.Title == ConsultationStatusKinds.Completed).Id;
                _request.ConsultationStatusId = completedStatusId;
                _request.ConsultantId = user.Id;
                App.Db.SaveChanges();
                _changesSaved = true;
                Close();
            }
        }

        private void CancelRequest()
        {
            if (_request.ConsultationStatus.Title != ConsultationStatusKinds.Planned)
            {
                App.ShowInfo($"Отменить консультацию можно только со статусом \"{ConsultationStatusKinds.Planned}\".",
                    "Отмена консультации");
                return;
            }

            if (App.Ask("Вы точно хотите отменить консультацию?", "Отмена консультации"))
            {
                int cancelledStatusId = App.Db.ConsultationStatuses.First(cs => cs.Title == ConsultationStatusKinds.Cancelled).Id;
                _request.ConsultationStatusId = cancelledStatusId;
                App.Db.SaveChanges();
                _changesSaved = true;
                Close();
            }
        }
    }
}
