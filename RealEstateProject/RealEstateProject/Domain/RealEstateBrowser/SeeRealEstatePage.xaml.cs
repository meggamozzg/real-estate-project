using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace RealEstateProject.Domain.RealEstateBrowser
{
    public partial class SeeRealEstatePage : Page
    {
        private readonly MainWindow _mainWindow;
        private readonly RealEstate _realEstate;
        private List<MediaFile> _images = [];

        public SeeRealEstatePage(MainWindow mainWindow, RealEstate realEstate)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            DataContext = _realEstate = realEstate;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void BackButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(GoBackPage);

        private void PreviousImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(SelectPreviousImage);

        private void NextImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(SelectNextImage);

        private void ImageListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ImageListView.SelectedItem is MediaFile file)
            {
                ShowImage(file);
            }
        }

        private void HasPlannedViewingCheckBox_Checked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshButtons);

        private void HasPlannedViewingCheckBox_Unchecked(object sender, RoutedEventArgs e) => App.TryCatch(RefreshButtons);

        private void DayComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DayComboBox.SelectedItem is Day day)
            {
                TimeWindowComboBox.ItemsSource = day.TimeWindows;
                TimeWindowComboBox.SelectedIndex = 0;
            }
        }

        private void MakeConsultationRequestButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MakeConsultationRequest);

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

            var consultationRequests = App.Db.ConsultationRequests
                .Where(cr => cr.RealEstateId == _realEstate.Id)
                .Where(cr => cr.HasPlannedViewing)
                .Where(cr => cr.ConsultationStatus.Title == ConsultationStatusKinds.Planned)
                .ToList()
                .Select(cr => (startingAt: cr.StartingAt!.Value, endingAt: cr.EndingAt!.Value))
                .ToList();

            var potential = Enumerable
                .Range(1, 7)
                .Select(number => new Day(
                    DateOnly.FromDateTime(DateTime.Now).AddDays(number),
                    [.. Enumerable.Range(8, 14).Select(number => new TimeWindow(new TimeOnly(number, 0), new TimeOnly(number + 1, 0)))]))
                .SelectMany(d => d.TimeWindows.Select(tw => (startingAt: new DateTime(d.Date, tw.StartAt), endingAt: new DateTime(d.Date, tw.EndAt))))
                .ToList();

            var free = potential
                .Where(p => !consultationRequests.Any(cr => cr.startingAt == p.startingAt && cr.endingAt == p.endingAt))
                .GroupBy(p => DateOnly.FromDateTime(p.startingAt))
                .Select(g => new Day(g.Key, g.Select(tuple => new TimeWindow(TimeOnly.FromDateTime(tuple.startingAt), TimeOnly.FromDateTime(tuple.endingAt))).ToList()))
                .ToList();

            DayComboBox.ItemsSource = free;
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
            bool hasPlannedViewing = HasPlannedViewingCheckBox.IsChecked == true;
            DayComboBox.SetToVisibleOrCollapsed(hasPlannedViewing);
            TimeWindowComboBox.SetToVisibleOrCollapsed(hasPlannedViewing);

            if (ImageListView.SelectedItem is MediaFile file)
            {
                int maxMediaFileSortOrder = _images.Count;
                PreviousImageButton.IsEnabled = file.SortOrder > 1;
                NextImageButton.IsEnabled = file.SortOrder < maxMediaFileSortOrder;
            }
        }

        private void MakeConsultationRequest()
        {
            var user = App.Db.Users.First(u => u.Id == App.UserId);
            int plannedStatusId = App.Db.ConsultationStatuses.First(cs => cs.Title == ConsultationStatusKinds.Planned).Id;
            bool hasPlannedViewing = HasPlannedViewingCheckBox.IsChecked == true;
            DateTime? startingAt = null;
            DateTime? endingAt = null;

            if (_realEstate.RealEstateStatus.Title != RealEstateStatusKinds.Approved)
            {
                App.ShowInfo($"Записаться на консультацию можно только у объявлений со статусом \"{RealEstateStatusKinds.Approved}\".", "Запись на консультацию");
            }

            if (App.Db.ConsultationRequests.Any(cr => cr.RealEstateId == _realEstate.Id && cr.ConsultationStatus.Title == ConsultationStatusKinds.Planned && cr.UserId == user.Id))
            {
                App.ShowInfo("Вы уже записаны на консультацию по этому объявлению. Отмените текущую запись, чтобы перезаписаться.", "Запись на консультацию");
                return;
            }

            if (hasPlannedViewing && DayComboBox.SelectedItem is null && TimeWindowComboBox.SelectedItem is null)
            {
                App.ShowInfo("Выберите дату и время, чтобы записаться на просмотр недвижимости.", "Запись на консультацию");
                return;
            }
            else if (hasPlannedViewing && DayComboBox.SelectedItem is Day day && TimeWindowComboBox.SelectedItem is TimeWindow time)
            {
                startingAt = new DateTime(day.Date, time.StartAt);
                endingAt = new DateTime(day.Date, time.EndAt);

                if (App.Db.ConsultationRequests
                        .Where(cr => cr.RealEstateId == _realEstate.Id)
                        .Any(cr => cr.HasPlannedViewing && cr.StartingAt == startingAt && cr.EndingAt == startingAt))
                {
                    App.ShowInfo("Это время просмотра недвижимости уже занято.", "Запись на консультацию");
                    return;
                }
            }

            var request = new ConsultationRequest()
            {
                ClientPhone = user.Phone,
                CreatedAt = DateTime.Now,
                HasPlannedViewing = hasPlannedViewing,
                StartingAt = startingAt,
                EndingAt = endingAt,
                RealEstateId = _realEstate.Id,
                UserId = user.Id,
                ConsultationStatusId = plannedStatusId
            };

            App.Db.ConsultationRequests.Add(request);
            App.Db.SaveChanges();

            App.ShowInfo("Вы успешно записались на консультацию!", "Запись на консультацию");
            GoBackPage();
        }

        private void GoBackPage()
        {
            _mainWindow.GoBackPage();
        }
    }

    public class Day(DateOnly date, List<TimeWindow> timeWindows)
    {
        public DateOnly Date { get; set; } = date;
        public List<TimeWindow> TimeWindows { get; set; } = timeWindows;
        public string ValueAsString => App.GetDateAsString(Date.ToDateTime(TimeOnly.MinValue));

    }

    public class TimeWindow(TimeOnly startAt, TimeOnly endAt)
    {
        public TimeOnly StartAt { get; set; } = startAt;
        public TimeOnly EndAt { get; set; } = endAt;
        public string ValueAsString => $"{StartAt:HH:mm}—{EndAt:HH:mm}";
    }
}
