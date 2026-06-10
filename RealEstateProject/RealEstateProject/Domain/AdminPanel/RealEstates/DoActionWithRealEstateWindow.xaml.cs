using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace RealEstateProject.Domain.AdminPanel
{
    public partial class DoActionWithRealEstateWindow : Window
    {
        private readonly RealEstate _realEstate;
        private List<MediaFile> _images = [];
        private bool _changesSaved = false;

        public DoActionWithRealEstateWindow(RealEstate realEstate)
        {
            InitializeComponent();
            DataContext = _realEstate = realEstate;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !_changesSaved && !App.Ask("Вы точно хотите выйти?", "Модерация объявления о недвижимости");
        }

        private void PreviousImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(SelectPreviousImage);

        private void NextImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(SelectNextImage);

        private void ImageListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ImageListView.SelectedItem is MediaFile file)
            {
                ShowImage(file);
            }
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Approve);

        private void RejectButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Reject);

        private void InProcessOfRegistrationButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MarkAsInProcessOfRegistration);

        private void CompleteDealButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(CompleteDeal);

        private void Load()
        {
            App.ResetDbChanges();
            _images = [.. App.Db.MediaFiles
                .Where(mf => mf.RealEstateId == _realEstate.Id)
                .OrderBy(mf => mf.SortOrder)
                .ToList()
                .DefaultIfEmpty(new MediaFile() { FileName = "\\Images\\picture.png", SortOrder = 1 })];

            ImageListView.ItemsSource = _images;
            ImageListView.SelectedItem = _images.First();

            MainPanel.Children.Clear();
            var sections = App.Db.RealEstateValues
                .Include(rev => rev.Field)
                .Include(rev => rev.Field.FieldType)
                .Include(rev => rev.Field.DealType)
                .Include(rev => rev.Field.Section)
                .Include(rev => rev.Field.FieldOptions.Where(fo => !fo.IsArchived))
                .Include(rev => rev.FieldOption)
                .Where(rev => rev.RealEstateId == _realEstate.Id)
                .Where(rev => !rev.Field.IsArchived)
                .Where(rev => rev.Value != null || (rev.FieldOption != null && !rev.FieldOption.IsArchived))
                .GroupBy(rev => rev.Field)
                .Select(g => new FieldData(g.Key.Section, g.Key, g.ToList()))
                .ToList()
                .OrderBy(fd => fd.Section.SortOrder)
                .ThenBy(fd => fd.Field.SortOrder)
                .GroupBy(fd => fd.Section)
                .ToList();

            foreach (var section in sections)
            {
                MainPanel.Children.Add(MainPanelBuilder.CreateSectionTitle(section.Key.Title));

                foreach (var fieldData in section)
                {
                    var textBlock = MainPanelBuilder.CreateValueAsStringBlock(fieldData);
                    MainPanel.Children.Add(textBlock);
                }
            }

            string statusTitle = _realEstate.RealEstateStatus.Title;
            ModerationCommentTextBlock.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.AwaitingReview);
            ModerationCommentTextBox.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.AwaitingReview);

            ApproveButton.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.AwaitingReview);
            RejectButton.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.AwaitingReview);
            InProcessOfRegistrationButton.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.Approved);
            CompleteDealButton.SetToVisibleOrCollapsed(statusTitle == RealEstateStatusKinds.InProcessOfRegistration);
        }

        private void SelectPreviousImage() => SelectImage(-1);

        private void SelectNextImage() => SelectImage(1);

        private void SelectImage(int direction)
        {
            if (ImageListView.SelectedItem is MediaFile file)
            {
                var image = _images.First(i => i.SortOrder == file.SortOrder + direction);
                ImageListView.SelectedItem = image;
            }
        }

        private void ShowImage(MediaFile file)
        {
            CurrentImage.Source = new BitmapImage(new Uri(file.PhotoPath));
            ImageListView.ScrollIntoView(file);
            RefreshButtons();
        }

        private void RefreshButtons()
        {
            if (ImageListView.SelectedItem is MediaFile file)
            {
                int maxMediaFileSortOrder = _images.Count;
                PreviousImageButton.IsEnabled = file.SortOrder > 1;
                NextImageButton.IsEnabled = file.SortOrder < maxMediaFileSortOrder;
            }
        }

        private void Approve()
        {
            if (App.Ask("Вы точно хотите одобрить объявление?", "Модерация объявления о недвижимости"))
            {
                int approvedStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.Approved).Id;
                _realEstate.PublishedAt = DateTime.Now;
                JustSave(approvedStatusId);
            }
        }

        private void Reject()
        {
            if (string.IsNullOrWhiteSpace(_realEstate.ModerationComment))
            {
                App.ShowInfo("Для отклонения объявления необходимо написать ответ модерации.", "Модерация объявления о недвижимости");
                return;
            }

            if (App.Ask("Вы точно хотите отклонить объявление?", "Модерация объявления о недвижимости"))
            {
                int rejectedStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.Rejected).Id;
                JustSave(rejectedStatusId);
            }
        }

        private void MarkAsInProcessOfRegistration()
        {
            if (App.Ask("Вы точно хотите отметить объявление как \"В процессе оформления\"?", "Объявление о недвижимости"))
            {
                int inProcessOfRegistrationStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.InProcessOfRegistration).Id;
                JustSave(inProcessOfRegistrationStatusId);
            }
        }

        private void CompleteDeal()
        {
            if (App.Ask("Вы точно хотите завершить сделку?", "Объявление о недвижимости"))
            {
                int dealCompletedStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.DealCompleted).Id;
                _realEstate.DealCompletedAt = DateTime.Now;
                JustSave(dealCompletedStatusId);
            }
        }

        private void JustSave(int statusId)
        {
            var consultant = App.Db.Users.First(u => u.Id == App.UserId);
            _realEstate.RealEstateStatusId = statusId;
            _realEstate.ConsultantId = consultant.Id;
            App.Db.SaveChanges();
            _changesSaved = true;
            Close();
        }
    }
}
