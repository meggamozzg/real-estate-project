using RealEstateProject.Entities;
using System.Windows;

namespace RealEstateProject.Windows
{
    public partial class EditFieldOptionWindow : Window
    {
        private readonly List<FieldOption> _fieldOptions;
        private readonly FieldOption _fieldOption;
        private readonly bool _isAdd = false;

        public EditFieldOptionWindow(List<FieldOption> fieldOptions, FieldOption option)
        {
            InitializeComponent();
            _fieldOptions = fieldOptions;
            DataContext = _fieldOption = option;
        }

        public EditFieldOptionWindow(List<FieldOption> fieldOptions, Field field)
        {
            InitializeComponent();
            _fieldOptions = fieldOptions;
            DataContext = _fieldOption = new FieldOption()
            {
                SortOrder = _fieldOptions.Count + 1,
                Field = field
            };
            _isAdd = true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Save);

        private void Save()
        {
            _fieldOption.Title = _fieldOption.Title.Trim();

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                App.ShowError("Введите наименование.");
                return;
            }
            else if (App.Db.FieldOptions
                .Where(fo => fo.FieldId == _fieldOption.FieldId)
                .Any(fo => fo.Id != _fieldOption.Id && fo.Title == _fieldOption.Title))
            {
                App.ShowError("Наименование варианта выбора уже занято для этого поля.");
                return;
            }

            if (_isAdd)
            {
                _fieldOptions.Add(_fieldOption);
            }

            Close();
        }
    }
}
