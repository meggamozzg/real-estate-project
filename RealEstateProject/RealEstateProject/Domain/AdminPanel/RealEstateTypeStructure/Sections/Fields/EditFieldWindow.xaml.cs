using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Entities;
using System.Text;
using System.Windows;

namespace RealEstateProject.Windows
{
    public partial class EditFieldWindow : Window
    {
        private readonly RealEstateType _realEstateType;
        private readonly Field _field;
        private readonly FieldType _originalFieldType = null!;
        private readonly DealType _originalDealType = null!;
        private List<FieldOption> _fieldOptions = [];
        private bool _changesSaved = false;

        public EditFieldWindow(RealEstateType type, Field field)
        {
            InitializeComponent();
            _realEstateType = type;
            _originalFieldType = field.FieldType;
            _originalDealType = field.DealType!;
            DataContext = _field = field;
        }

        public EditFieldWindow(RealEstateType type, Section section)
        {
            InitializeComponent();
            _realEstateType = type;
            DataContext = _field = new Field()
            {
                Section = section
            };
        }

        private bool IsAdd => _field.Id == 0;
        private bool IsEdit => _field.Id > 0;

        private void Window_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !_changesSaved && !App.Ask("Все изменения не сохранятся.\nВы точно хотите выйти?", "Выход из окна изменения поля");
        }

        private void FieldTypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => RefreshFieldOptionList();

        private void FieldOptionListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => App.TryCatch(RefreshButtons);

        private void AddFieldOptionButton_Click(object sender, RoutedEventArgs e)
        {
            new EditFieldOptionWindow(_fieldOptions, _field).ShowDialog();
            RefreshFieldOptionList();
        }

        private void EditFieldOptionButton_Click(object sender, RoutedEventArgs e)
        {
            if (FieldOptionListView.SelectedItem is FieldOption fieldOption)
            {
                new EditFieldOptionWindow(_fieldOptions, fieldOption).ShowDialog();
                RefreshFieldOptionList();
            }
        }

        private void DeleteFieldOptionButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DeleteFieldOption);

        private void MoveUpButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveUp);

        private void MoveDownButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(MoveDown);

        private void SaveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Save);

        private void Load()
        {
            FieldTypeComboBox.ItemsSource = App.Db.FieldTypes
                .OrderBy(ft => ft.Id)
                .ToList();

            SectionComboBox.ItemsSource = App.Db.Sections
                .Where(s => s.RealEstateTypeId == _realEstateType.Id)
                .OrderBy(s => s.SortOrder)
                .ToList();

            var dealTypes = App.Db.DealTypes.OrderBy(dt => dt.Id).ToList();
            dealTypes.Insert(0, new DealType()
            {
                Title = "Все"
            });
            DealTypeComboBox.ItemsSource = dealTypes;

            _fieldOptions = [.. App.Db.FieldOptions.Where(fo => fo.FieldId == _field.Id)];
            RefreshFieldOptionList();

            if (IsAdd)
            {
                _field.SortOrder = _field.Section.MaxFieldSortOrder + 1;
                FieldTypeComboBox.SelectedIndex = 0;
                DealTypeComboBox.SelectedIndex = 0;
            }
            else
            {
                DealTypeComboBox.SelectedItem = _field.DealType ?? dealTypes.First();
            }
        }

        private void DeleteFieldOption()
        {
            if (FieldOptionListView.SelectedItem is FieldOption fieldOption)
            {
                var messageBuilder = new StringBuilder();
                int realEstates = App.Db.RealEstates
                    .Where(re => RealEstateStatusKinds.ActiveStatuses.Contains(re.RealEstateStatus.Title))
                    .Where(re => re.RealEstateValues.Any(rev => rev.FieldOptionId == fieldOption.Id))
                    .Count();

                if (_field.IsRequired && realEstates > 0)
                {
                    App.ShowError($"Нельзя удалить вариант выбора, так как поле обязательное" +
                        $" и вариант выбора указан в объявлениях о недвижимости: {realEstates} шт.");
                    return;
                }

                if (realEstates > 0)
                {
                    messageBuilder.AppendLine($"Вариант выбора будет удалён из объявлений о недвижимости: {realEstates} шт.");
                }

                messageBuilder.AppendLine("Вы точно хотите удалить вариант выбора?");

                if (App.Ask(messageBuilder.ToString(), "Удаление варианта выбора"))
                {
                    App.Db.RealEstateValues.RemoveRange(App.Db.RealEstateValues.Where(rev => rev.FieldOptionId == fieldOption.Id));
                    App.Db.FieldOptions.Remove(fieldOption);

                    _fieldOptions.Remove(fieldOption);
                    _fieldOptions
                        .Where(fo => fo.SortOrder > fieldOption.SortOrder)
                        .ToList()
                        .ForEach(fo => fo.SortOrder--);

                    RefreshFieldOptionList();
                }
            }
        }

        private void MoveUp() => Move(-1);

        private void MoveDown() => Move(1);

        private void Move(int direction)
        {
            if (FieldOptionListView.SelectedItem is FieldOption fieldOption)
            {
                var current = _fieldOptions.First(f => f.SortOrder == fieldOption.SortOrder);
                var another = _fieldOptions.First(f => f.SortOrder == fieldOption.SortOrder + direction);

                (current.SortOrder, another.SortOrder) = (another.SortOrder, current.SortOrder);

                RefreshFieldOptionList();
                RefreshButtons();
                FieldOptionListView.SelectedItem = current;
            }
        }

        private void RefreshFieldOptionList()
        {
            if (FieldTypeComboBox.SelectedItem is FieldType fieldType)
            {
                OptionsPanel.SetToVisibleOrCollapsed(FieldTypeKinds.SelectTypes.Contains(fieldType.Title));
            }

            FieldOptionListView.ItemsSource = null;
            FieldOptionListView.ItemsSource = _fieldOptions.OrderBy(fo => fo.SortOrder).ToList();
        }

        private void RefreshButtons()
        {
            bool selected = FieldOptionListView.SelectedItem is not null;
            EditFieldOptionButton.IsEnabled = selected;
            DeleteFieldOptionButton.IsEnabled = selected;

            if (FieldOptionListView.SelectedItem is FieldOption fieldOption)
            {
                int maxFieldOptionSortOrder = _fieldOptions.Count;
                MoveUpButton.IsEnabled = fieldOption.SortOrder > 1;
                MoveDownButton.IsEnabled = fieldOption.SortOrder < maxFieldOptionSortOrder;
            }
            else
            {
                MoveUpButton.IsEnabled = false;
                MoveDownButton.IsEnabled = false;
            }
        }

        private void Save()
        {
            var errors = new List<string>();

            _field.Title = _field.Title.Trim();

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                errors.Add("Введите наименование.");
            }
            else if (App.Db.Fields
                .Where(f => f.Section.RealEstateTypeId == _realEstateType.Id)
                .Any(f => f.Id != _field.Id && f.Title == _field.Title))
            {
                errors.Add("Наименование поля уже занято в этом типе недвижимости.");
            }

            if (FieldTypeComboBox.SelectedItem is null)
            {
                errors.Add("Выберите тип поля.");
            }

            RefreshFieldOptionList();
            if (FieldTypeComboBox.SelectedItem is FieldType fieldType
                && FieldTypeKinds.SelectTypes.Contains(fieldType.Title)
                && _fieldOptions.Count == 0)
            {
                errors.Add("Если тип поля \"Выбрать один\" или \"Выбрать несколько\", необходимо добавить хотя бы один вариант выбора.");
            }

            if (DealTypeComboBox.SelectedItem is null)
            {
                errors.Add("Выберите тип сделки.");
            }

            if (SectionComboBox.SelectedItem is null)
            {
                errors.Add("Выберите раздел.");
            }

            if (errors.Count > 0)
            {
                App.ShowErrors(errors);
                return;
            }

            if (DealTypeComboBox.SelectedItem is DealType dealType)

            {
                _field.DealType = dealType.Title != "Все" ? dealType : null;
            }

            if (IsEdit)
            {
                var messageBuilder = new StringBuilder();
                var newFieldType = _field.FieldType;
                int realEstates = App.Db.RealEstates
                    .Where(re => RealEstateStatusKinds.ActiveStatuses.Contains(re.RealEstateStatus.Title))
                    .Where(re => re.RealEstateValues.Any(rev => rev.FieldId == _field.Id))
                    .Count();

                if (_originalFieldType != newFieldType && realEstates > 0)
                {
                    if (!FieldTypeKinds.CanCast(_originalFieldType, newFieldType))
                    {
                        App.ShowError($"Нельзя изменить тип поля с \"{_originalFieldType.Title}\" на \"{newFieldType.Title}\"," +
                            $" так как поле указано в объявлениях о недвижимости: {realEstates} шт.");
                        return;
                    }

                    messageBuilder.AppendLine($"Нельзя будет вернуть обратно тип поля" +
                        $" при изменении его с \"{_originalFieldType.Title}\" на \"{newFieldType.Title}\".");
                }

                var newDealType = _field.DealType;
                if (newDealType != null && _originalDealType != newDealType && realEstates > 0)
                {
                    int invalidDealType = _field.RealEstateValues
                        .Select(rev => rev.RealEstate)
                        .Distinct()
                        .Count(re => re.DealTypeId != newDealType.Id);

                    if (invalidDealType > 0)
                    {
                        App.ShowError($"Нельзя изменить тип сделки," +
                            $" так как поле указано в объявлениях о недвижимости," +
                            $" у которых другой тип сделки: {invalidDealType} шт.");
                        return;
                    }
                }

                if (_field.IsRequired)
                {
                    int invalidByRequired = App.Db.RealEstates
                        .Where(re => _field.DealType == null || re.DealTypeId == _field.DealTypeId)
                        .Where(re => re.RealEstateValues.All(rev => rev.FieldId != _field.Id))
                        .Count();

                    if (invalidByRequired > 0)
                    {
                        App.ShowError($"Нельзя сделать поле обязательным," +
                            $" так как оно не указано в объявлениях о недвижимости: {invalidByRequired} шт.");
                        return;
                    }
                }

                if (messageBuilder.Length > 0)
                {
                    messageBuilder.AppendLine($"Вы точно хотите изменить поле?");

                    if (!App.Ask(messageBuilder.ToString(), "Сохранение поля"))
                    {
                        return;
                    }
                }
            }

            if (IsAdd)
            {
                App.Db.Fields.Add(_field);
            }

            App.Db.FieldOptions.AddRange(_fieldOptions.Where(fo => fo.Id == 0));

            App.Db.SaveChanges();
            _changesSaved = true;
            App.ShowInfo("Поле успешно сохранён!", "Сохранение");
            Close();
        }
    }
}
