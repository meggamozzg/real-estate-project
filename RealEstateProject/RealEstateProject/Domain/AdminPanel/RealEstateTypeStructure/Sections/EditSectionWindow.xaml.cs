using RealEstateProject.Entities;
using System.Windows;

namespace RealEstateProject.Windows
{
    public partial class EditSectionWindow : Window
    {
        private readonly Section _section;

        public EditSectionWindow(Section section)
        {
            InitializeComponent();
            DataContext = _section = section;
        }

        public EditSectionWindow(RealEstateType type)
        {
            InitializeComponent();
            DataContext = _section = new Section()
            {
                RealEstateType = type
            };
        }

        private bool IsAdd => _section.Id == 0;

        private void Window_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void SaveButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(Save);

        private void Load()
        {
            if (IsAdd)
            {
                _section.SortOrder = _section.RealEstateType.MaxSectionSortOrder + 1;
            }
        }

        private void Save()
        {
            _section.Title = _section.Title.Trim();

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                App.ShowError("Введите наименование.");
                return;
            }
            else if (App.Db.Sections
                .Where(s => s.RealEstateTypeId == _section.RealEstateTypeId)
                .Any(s => s.Id != _section.Id && s.Title == _section.Title))
            {
                App.ShowError("Наименование раздела уже занято для этого типа недвижимости.");
                return;
            }

            if (IsAdd)
            {
                App.Db.Sections.Add(_section);
            }

            App.Db.SaveChanges();
            App.ShowInfo("Раздел успешно сохранён!", "Сохранение");
            Close();
        }
    }
}
