using Microsoft.EntityFrameworkCore;
using RealEstateProject.Classes;
using RealEstateProject.Domain.RealEstateBrowser;
using RealEstateProject.Entities;
using System.Windows.Controls;

namespace RealEstateProject.Pages.RealEstatePages
{
    public partial class RealEstateBrowserPage : Page
    {
        private readonly MainWindow _mainWindow;
        private readonly RealEstateType _realEstateType;

        public RealEstateBrowserPage(MainWindow mainWindow, RealEstateType realEstateType)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _realEstateType = realEstateType;
        }

        private void Page_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            App.TryCatch(Load);
            App.TryCatch(RefreshList);
        }

        private void MinPriceTextBox_TextChanged(object sender, TextChangedEventArgs e) => App.TryCatch(RefreshList);

        private void MaxPriceTextBox_TextChanged(object sender, TextChangedEventArgs e) => App.TryCatch(RefreshList);

        private void DealTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => App.TryCatch(RefreshList);

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => App.TryCatch(RefreshList);

        private void MainListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainListView.SelectedItem is RealEstate realEstate)
            {
                _mainWindow.ChangePage(new SeeRealEstatePage(_mainWindow, realEstate));
                MainListView.SelectedItem = null;
            }
        }

        private void Load()
        {
            List<DealType> dealTypes = [new DealType() { Title = "Все" }, .. App.Db.DealTypes.OrderBy(dt => dt.Id).ToList()];
            List<string> sorts =
            [
                "Сначала новые",
                "Сначала старые",
                "По возрастанию стоимости",
                "По убыванию стоимости",
                "По возрастанию цены за м²",
                "По убыванию цены за м²",
            ];
            DealTypeComboBox.ItemsSource = dealTypes;
            SortComboBox.ItemsSource = sorts;
        }

        private void RefreshList()
        {
            if (!IsLoaded)
            {
                return;
            }

            if (DealTypeComboBox.SelectedItem is not DealType dealType)
            {
                return;
            }

            decimal? minPrice = decimal.TryParse(MinPriceTextBox.Text.Replace('.', ','), out decimal min) ? min : null;
            decimal? maxPrice = decimal.TryParse(MaxPriceTextBox.Text.Replace('.', ','), out decimal max) ? max : null;
            string text = SearchTextBox.Text;
            string sort = (string)SortComboBox.SelectedItem;

            var realEstates = App.Db.RealEstates
                .Include(re => re.User)
                .Include(re => re.Consultant)
                .Include(re => re.RealEstateType)
                .Include(re => re.DealType)
                .Include(re => re.RealEstateStatus)
                .Include(re => re.RealEstateValues)
                .ThenInclude(rev => rev.Field)
                .Include(re => re.RealEstateValues)
                .ThenInclude(rev => rev.FieldOption)
                .Where(re => re.RealEstateStatus.Title == RealEstateStatusKinds.Approved)
                .Where(re => re.RealEstateTypeId == _realEstateType.Id)
                .Where(re => minPrice == null || minPrice == 0 || re.Price >= minPrice)
                .Where(re => maxPrice == null || maxPrice == 0 || re.Price <= maxPrice)
                .Where(re => dealType.Id == 0 || re.DealTypeId == dealType.Id)
                .Where(re => string.IsNullOrWhiteSpace(text)
                             || (re.AddressName != null && re.AddressName.Contains(text))
                             || (re.Description != null && re.Description.Contains(text)))
                .ToList();

            realEstates = sort switch
            {
                "Сначала новые" => realEstates.OrderByDescending(re => re.PublishedAt).ToList(),
                "Сначала старые" => realEstates.OrderBy(re => re.PublishedAt).ToList(),
                "По возрастанию стоимости" => realEstates.OrderBy(re => re.Area).ToList(),
                "По убыванию стоимости" => realEstates.OrderByDescending(re => re.Area).ToList(),
                "По возрастанию цены за м²" => realEstates.OrderBy(re => re.PricePerArea).ToList(),
                "По убыванию цены за м²" => realEstates.OrderByDescending(re => re.PricePerArea).ToList(),
                _ => realEstates
            };

            MainListView.ItemsSource = realEstates;

        }
    }
}
