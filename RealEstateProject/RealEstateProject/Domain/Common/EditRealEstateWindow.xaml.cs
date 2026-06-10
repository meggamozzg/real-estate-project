using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Domain.Common
{
    public partial class EditRealEstateWindow : Window
    {
        private const decimal ServiceFeeMultiplier = 3 / 100m;
        private readonly RealEstate _realEstate;
        private RealEstateType _previousRealEstateType = null!;
        private DealType _previousDealType = null!;
        private List<MediaFile> _images = [];
        private bool _changesSaved = false;

        public EditRealEstateWindow()
        {
            InitializeComponent();
            DataContext = _realEstate = new RealEstate()
            {
                UserId = App.UserId,
                CreatedAt = DateTime.Now
            };
        }

        public EditRealEstateWindow(RealEstate realEstate)
        {
            InitializeComponent();
            DataContext = _realEstate = realEstate;
        }

        public bool IsAdd => _realEstate.Id == 0;
        public bool IsEdit => _realEstate.Id > 0;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(LoadFields);
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e) => MainPanelBuilder.DisposeFields(MainPanel);

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !_changesSaved && !App.Ask("Все изменения не сохранятся.\nВы точно хотите выйти?", "Выход из страницы объявления о недвижимости");
        }

        private void ImageListView_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void AddImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(AddImage);

        private void DeleteImageButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteImage);

        private void MoveLeftButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveLeftImage);

        private void MoveRightButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveRightImage);

        private void RealEstateTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ChangeRealEstateType();

        private void DealTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ChangeDealType();

        private void SaveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Save);

        private void SaveAsDraftButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(SaveAsDraft);

        private void Load()
        {
            if (IsEdit)
            {
                _images = [.. App.Db.MediaFiles.Where(mf => mf.RealEstateId == _realEstate.Id).OrderBy(mf => mf.SortOrder)];
                RefreshImageList();
            }

            RealEstateTypeComboBox.ItemsSource = App.Db.RealEstateTypes.OrderBy(ret => ret.Id).ToList();
            DealTypeComboBox.ItemsSource = App.Db.DealTypes.OrderBy(dt => dt.Id).ToList();

            int draftStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.Draft).Id;
            int rejectedStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.Rejected).Id;

            if (IsAdd)
            {
                RealEstateTypeComboBox.SelectedIndex = 0;
                DealTypeComboBox.SelectedIndex = 0;

                _realEstate.RealEstateStatusId = draftStatusId;
            }

            bool isAdminEdit = App.UserId != _realEstate.UserId && App.IsManagerOrHigher;
            bool isDraft = _realEstate.RealEstateStatusId == draftStatusId;
            bool isRejected = _realEstate.RealEstateStatusId == rejectedStatusId;
            ModerationCommentPanel.SetToVisibleOrCollapsed(isAdminEdit || isRejected && !string.IsNullOrWhiteSpace(_realEstate.ModerationComment));
            SaveAsDraftButton.IsEnabled = isDraft || isRejected;

            _previousRealEstateType = (RealEstateType)RealEstateTypeComboBox.SelectedItem;
            _previousDealType = (DealType)DealTypeComboBox.SelectedItem;
        }

        private void LoadFields()
        {
            if (RealEstateTypeComboBox.SelectedItem is not RealEstateType realEstateType
                || DealTypeComboBox.SelectedItem is not DealType dealType)
            {
                return;
            }

            MainPanel.Children.Clear();

            var filled = App.Db.RealEstateValues
                .Include(rev => rev.Field)
                .Include(rev => rev.Field.FieldType)
                .Include(rev => rev.Field.DealType)
                .Include(rev => rev.Field.Section)
                .Include(rev => rev.Field.FieldOptions.Where(fo => !fo.IsArchived))
                .Include(rev => rev.FieldOption)
                .Where(rev => rev.RealEstateId == _realEstate.Id)
                .Where(rev => rev.Field.Section.RealEstateTypeId == realEstateType.Id)
                .Where(rev => rev.Field.DealTypeId == null || rev.Field.DealTypeId == dealType.Id)
                .Where(rev => !rev.Field.IsArchived)
                .Where(rev => rev.Value != null || (rev.FieldOption != null && !rev.FieldOption.IsArchived))
                .GroupBy(rev => rev.Field)
                .Select(g => new FieldData(g.Key.Section, g.Key, g.ToList()))
                .ToList();

            var filledFields = filled.Select(fd => fd.Field).ToList();

            var unfilled = App.Db.Fields
                .Include(f => f.FieldType)
                .Include(f => f.DealType)
                .Include(f => f.Section)
                .Include(f => f.FieldOptions.Where(fo => !fo.IsArchived))
                .Where(f => !filledFields.Contains(f))
                .Where(f => f.Section.RealEstateTypeId == realEstateType.Id)
                .Where(f => f.DealTypeId == null || f.DealTypeId == dealType.Id)
                .Where(f => !f.IsArchived)
                .Select(f => new FieldData(f.Section, f))
                .ToList();

            var sections = filled
                .Concat(unfilled)
                .OrderBy(fd => fd.Section.SortOrder)
                .ThenBy(fd => fd.Field.SortOrder)
                .GroupBy(fd => fd.Section)
                .ToList();

            foreach (var section in sections)
            {
                MainPanel.Children.Add(MainPanelBuilder.CreateSectionTitle(section.Key.Title));

                foreach (var fieldData in section)
                {
                    var fieldPanel = MainPanelBuilder.CreateFieldPanel(fieldData);
                    MainPanel.Children.Add(fieldPanel);
                }
            }
        }

        private void RefreshButtons()
        {
            bool selected = ImageListView.SelectedItem is not null;
            DeleteImageButton.IsEnabled = selected;

            if (ImageListView.SelectedItem is MediaFile file)
            {
                int maxMediaFileSortOrder = _images.Count;
                MoveLeftButton.IsEnabled = file.SortOrder > 1;
                MoveRightButton.IsEnabled = file.SortOrder < maxMediaFileSortOrder;
            }
            else
            {
                MoveLeftButton.IsEnabled = false;
                MoveRightButton.IsEnabled = false;
            }
        }

        private void RefreshImageList()
        {
            ImageListView.ItemsSource = null;
            ImageListView.ItemsSource = _images.OrderBy(i => i.SortOrder).ToList();
        }

        private void AddImage()
        {
            var ofd = new OpenFileDialog() { Filter = "Изображения|*.jpg;*.jpeg;*.png;" };

            if (ofd.ShowDialog() == true)
            {
                var info = new FileInfo(ofd.FileName);
                var fileName = $"{DateTime.Now:yyyy - MM - dd HHч mmм ssс}{info.Extension}";
                MediaFile file = new()
                {
                    FileName = fileName,
                    SortOrder = _images.Count + 1,
                    UploadedAt = DateTime.Now
                };

                var folder = $"{AppDomain.CurrentDomain.BaseDirectory}\\Images";
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                File.Copy(info.FullName, file.PhotoPath);
                _images.Add(file);
                RefreshImageList();
            }
        }

        private void DeleteImage()
        {
            if (ImageListView.SelectedItem is MediaFile file && App.Ask("Вы точно хотите убрать фото?", "Удаление фото из списка"))
            {
                _images.Remove(file);
                _images
                    .Where(i => i.SortOrder > file.SortOrder)
                    .ToList()
                    .ForEach(i => i.SortOrder--);
                RefreshImageList();
            }
        }

        private void MoveLeftImage() => MoveImage(-1);

        private void MoveRightImage() => MoveImage(1);

        private void MoveImage(int direction)
        {
            if (ImageListView.SelectedItem is MediaFile file)
            {
                var current = _images.First(i => i.SortOrder == file.SortOrder);
                var another = _images.First(i => i.SortOrder == file.SortOrder + direction);

                (current.SortOrder, another.SortOrder) = (another.SortOrder, current.SortOrder);

                RefreshImageList();
                RefreshButtons();
                ImageListView.SelectedItem = current;
            }
        }

        private void ChangeRealEstateType()
        {
            if (_previousRealEstateType is null || RealEstateTypeComboBox.SelectedItem == _previousRealEstateType)
            {
                return;
            }

            string message = "При изменении типа недвижимости будут сброшены все характеристики.\nВы точно хотите изменить тип недвижимости?";
            if (RealEstateTypeComboBox.SelectedItem is RealEstateType type &&
                App.Ask(message, "Объявление о недвижимости"))
            {
                _previousRealEstateType = type;
                App.TryCatch(LoadFields);
            }
            else
            {
                RealEstateTypeComboBox.SelectedItem = _previousRealEstateType;
            }
        }

        private void ChangeDealType()
        {
            if (_previousDealType is null || DealTypeComboBox.SelectedItem == _previousDealType)
            {
                return;
            }

            string message = "При изменении типа сделки будут сброшены все характеристики.\nВы точно хотите изменить тип сделки?";
            if (DealTypeComboBox.SelectedItem is DealType dealType &&
                App.Ask(message, "Объявление о недвижимости"))
            {
                _previousDealType = dealType;
                App.TryCatch(LoadFields);
            }
            else
            {
                DealTypeComboBox.SelectedItem = _previousDealType;
            }
        }

        private void Save()
        {
            var errors = new List<string>();

            if (_images.Count == 0)
            {
                errors.Add("Добавьте хотя бы одно фото.");
            }

            if (RealEstateTypeComboBox.SelectedItem is null)
            {
                errors.Add("Выберите тип недвижимости.");
            }

            if (string.IsNullOrWhiteSpace(AddressNameTextBox.Text))
            {
                errors.Add("Введите адрес.");
            }

            if (!decimal.TryParse(PriceTextBox.Text.Replace('.', ','), out decimal price) || price <= 0)
            {
                errors.Add("Введите стоимость недвижимости, она должна быть больше нуля.");
            }

            if (DealTypeComboBox.SelectedItem is null)
            {
                errors.Add("Выберите тип сделки.");
            }

            var fieldDatas = ReadFieldDatas();
            errors.AddRange(ValidateFieldDatas(fieldDatas));

            if (errors.Count > 0)
            {
                App.ShowErrors(errors);
                return;
            }

            int awaitingReviewStatusId = App.Db.RealEstateStatuses.First(res => res.Title == RealEstateStatusKinds.AwaitingReview).Id;

            if (IsEdit && _realEstate.RealEstateStatusId != awaitingReviewStatusId
                && !App.Ask("После сохранения объявление попадёт на модерацию. Продолжить?", "Сохранение объявления о недвижимости"))
            {
                return;
            }

            _realEstate.RealEstateStatusId = awaitingReviewStatusId;

            JustSave();
            App.ShowInfo("Объявление о недвижимости успешно сохранено! Оно сейчас находится на модерации.", "Сохранение объявления о недвижимости");
            Close();
        }

        public List<FieldData> ReadFieldDatas()
        {
            var stackPanels = MainPanel.Children.OfType<StackPanel>().ToList();
            var fieldDatas = new List<FieldData>();

            foreach (var stackPanel in stackPanels)
            {
                var fieldData = (FieldData)stackPanel.Tag;
                var box = stackPanel.Children[1];
                fieldData.SetValue(box);
                fieldDatas.Add(fieldData);
            }

            return fieldDatas;
        }

        private static List<string> ValidateFieldDatas(List<FieldData> fieldDatas) =>
            [.. fieldDatas.Select(fd => fd.Validate()).Where(error => error != null)];

        private void SaveAsDraft()
        {
            JustSave();
            App.ShowInfo("Объявление о недвижимости успешно сохранено как черновик!", "Сохранение объявления о недвижимости");
            Close();
        }

        private void JustSave()
        {
            if (IsAdd)
            {
                _realEstate.CreatedAt = DateTime.Now;
                App.Db.RealEstates.Add(_realEstate);
            }

            _realEstate.ServiceFee = _realEstate.Price * ServiceFeeMultiplier;
            _realEstate.UpdatedAt = DateTime.Now;
            _realEstate.PublishedAt = null;
            App.Db.SaveChanges();

            var images = _images.ToList();
            var originalImages = App.Db.MediaFiles.Where(mf => mf.RealEstateId == _realEstate.Id).ToList();
            var deletedImages = originalImages.Except(images).ToList();
            var addedImages = images.Except(originalImages).ToList();
            addedImages.ForEach(i => i.RealEstateId = _realEstate.Id);
            App.Db.MediaFiles.RemoveRange(deletedImages);
            App.Db.MediaFiles.AddRange(addedImages);

            App.Db.RealEstateValues.RemoveRange(App.Db.RealEstateValues.Where(rev => rev.RealEstateId == _realEstate.Id));
            var fieldDatas = ReadFieldDatas();
            if (fieldDatas.Count > 0)
            {
                var values = fieldDatas.Where(fd => !fd.IsEmpty()).SelectMany(fd => fd.ToValue(_realEstate)).ToList();
                App.Db.RealEstateValues.AddRange(values);
            }

            if (IsEdit)
            {
                var priceHistory = new PriceHistory()
                {
                    Price = _realEstate.Price ?? 0,
                    ChangedAt = DateTime.Now,
                    RealEstateId = _realEstate.Id,
                    RealEstateStatusId = _realEstate.RealEstateStatusId
                };
                App.Db.PriceHistories.Add(priceHistory);
            }

            App.Db.SaveChanges();
            _changesSaved = true;
        }
    }
}
