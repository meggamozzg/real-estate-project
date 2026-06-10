using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using RealEstateProject.Classes;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateProject.Pages.AdminPanel
{
    public partial class MainReportsPage : Page
    {
        public readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultString"].ConnectionString;

        public MainReportsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e) => App.TryCatch(Load);

        private void ReportComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            App.TryCatch(RefreshButtons);
            App.TryCatch(RefreshDataGrid);
        }

        private void ShowReportButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(RefreshDataGrid);

        private void DownloadAsExcelButton_Click(object sender, RoutedEventArgs e) => App.TryCatch(DownloadAsExcel);

        private void Load()
        {
            List<string> reports =
            [
                "Отчёт по недвижимости",
                "Отчёт по использованию полей",
                "Отчёт по консультантам",
            ];
            ReportComboBox.ItemsSource = reports;
        }

        private void RefreshDataGrid()
        {
            if (!IsLoaded || ReportComboBox.SelectedItem is not string report)
            {
                return;
            }

            if (report == "Отчёт по использованию полей")
            {
                ShowReport2();
                return;
            }


            string startDateAsString = StartDateTextBox.Text;
            string endDateAsString = EndDateTextBox.Text;

            if (!string.IsNullOrWhiteSpace(StartDateTextBox.RawText) && !App.IsDate(startDateAsString))
            {
                App.ShowInfo("Введите дату началу в формате \"дд-мм-гггг\".", "Вывод отчёта");
                return;
            }

            if (!string.IsNullOrWhiteSpace(EndDateTextBox.RawText) && !App.IsDate(endDateAsString))
            {
                App.ShowInfo("Введите дату конца в формате \"дд-мм-гггг\".", "Вывод отчёта");
                return;
            }

            DateOnly startDate = App.IsDate(startDateAsString) ? DateOnly.ParseExact(startDateAsString, "dd-MM-yyyy") : DateOnly.MinValue;
            DateOnly endDate = App.IsDate(endDateAsString) ? DateOnly.ParseExact(endDateAsString, "dd-MM-yyyy") : DateOnly.MaxValue;

            string query = "";
            switch (report)
            {
                case "Отчёт по недвижимости":
                    query =
                        """                        
                        SELECT 
                        	RE.AddressName AS 'Адрес',
                        	FORMAT(RE.Price, 'N2', 'ru-RU') AS 'Стоимость, руб',
                        	FORMAT(RE.Price + RE.ServiceFee, 'N2', 'ru-RU') AS 'Итоговая стоимость, руб',
                        	RET.Title AS 'Тип недвижимости',
                        	DT.Title AS 'Сделка',
                        	RES.Title AS 'Статус недвижимости',
                        	SUM(IIF(CS.Title = 'Запланирована', 1, 0)) AS 'Запланировано консультаций',
                        	SUM(IIF(CS.Title = 'Завершена', 1, 0)) AS 'Завершено',
                        	SUM(IIF(CS.Title = 'Отменена', 1, 0)) AS 'Отменено',
                        	SUM(IIF(CR.HasPlannedViewing = 1, 1, 0)) AS 'С просмотров недвижимости'
                        FROM RealEstates RE
                        LEFT JOIN RealEstateTypes RET ON RET.Id = RE.RealEstateTypeId
                        LEFT JOIN DealTypes DT ON DT.Id = RE.DealTypeId
                        LEFT JOIN RealEstateStatuses RES ON RES.Id = RE.RealEstateStatusId
                        LEFT JOIN ConsultationRequests CR ON CR.RealEstateId = RE.Id AND CR.CreatedAt BETWEEN @StartDate AND @EndDate
                        LEFT JOIN ConsultationStatuses CS ON CS.Id = CR.ConsultationStatusId
                        GROUP BY RE.Id, RE.AddressName, RE.Price, RE.ServiceFee, RET.Id, RET.Title, DT.Id, DT.Title, RES.Id, RES.Title
                        ORDER BY 'Запланировано консультаций' DESC, 'Завершено' DESC, 'С просмотров недвижимости' DESC, 'Отменено' DESC, RET.Id, DT.Id, RES.Id
                        """;
                    break;
                case "Отчёт по консультантам":
                    query =
                        """
                        SELECT
                        	C.UserName AS 'Имя консультанта',
                        	C.EmailName AS 'Электронная почта',
                        	C.Phone AS 'Телефон',
                        	FORMAT(C.CreatedAt, 'dd-MM-yyyy') AS 'Аккаунт создан',
                        	SUM(IIF(CS.Title = 'Завершена', 1, 0)) AS 'Завершено консультаций',
                        	SUM(IIF(CS.Title = 'Отменена', 1, 0)) AS 'Отменено консультаций'
                        FROM Users C
                        LEFT JOIN UserRoles UR ON UR.Id = C.UserRoleId
                        LEFT JOIN ConsultationRequests CR ON CR.ConsultantId = C.Id AND CR.CreatedAt BETWEEN @StartDate AND @EndDate
                        LEFT JOIN ConsultationStatuses CS ON CS.Id = CR.ConsultationStatusId
                        LEFT JOIN RealEstates RE ON RE.Id = CR.RealEstateId
                        LEFT JOIN RealEstateStatuses RES ON RES.Id = RE.RealEstateStatusId
                        WHERE UR.Title != 'Пользователь'
                        GROUP BY C.Id, C.UserName, C.EmailName, C.Phone, C.CreatedAt
                        ORDER BY 'Завершено консультаций', 'Отменено консультаций'
                        """;
                    break;
            }

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            using var adapter = new SqlDataAdapter(command);

            var dataTable = new DataTable();
            connection.Open();
            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);
            adapter.Fill(dataTable);

            MainDataGrid.ItemsSource = dataTable.DefaultView;

            connection.Close();
            connection.Dispose();
        }

        private void ShowReport2()
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("Тип недвижимости");
            dataTable.Columns.Add("Разделы");
            dataTable.Columns.Add("Поля");
            dataTable.Columns.Add("Обязательное поле");
            dataTable.Columns.Add("В архиве");
            dataTable.Columns.Add("Тип поля");
            dataTable.Columns.Add("Тип сделки");
            dataTable.Columns.Add("Всего объявлений");
            dataTable.Columns.Add("\"Черновик\"");
            dataTable.Columns.Add("\"Ожидает проверки\"");
            dataTable.Columns.Add("\"Одобрено\"");
            dataTable.Columns.Add("\"Отклонено\"");
            dataTable.Columns.Add("\"В процессе регистрации\"");
            dataTable.Columns.Add("\"Сделка завершена\"");

            var types = App.Db.Fields
                .Include(f => f.FieldType)
                .Include(f => f.DealType)
                .Include(f => f.Section)
                .Include(f => f.Section.RealEstateType)
                .OrderBy(f => f.Section.RealEstateType.Id)
                .ThenBy(f => f.Section.SortOrder)
                .ThenBy(f => f.SortOrder)
                .ToList()
                .GroupBy(f => f.Section)
                .GroupBy(g => g.Key.RealEstateType)
                .ToList();

            foreach (var type in types)
            {
                dataTable.Rows.Add($"Тип недвижимости: {type.Key.Title}", $"Количество разделов: {type.Key.Sections.Count}");

                foreach (var section in type)
                {
                    dataTable.Rows.Add($"№{section.Key.SortOrder}", $"Раздел: {section.Key.Title}", $"Количество полей: {section.Key.Fields.Count}");

                    foreach (var field in section)
                    {
                        var sortOrder = $"{field.SortOrder}";
                        var title = $"\"{field.Title}\"";
                        var required = field.IsRequiredAsString;
                        var archived = field.IsArchivedAsString;
                        var fieldType = field.FieldType.Title;
                        var dealType = field.DealType?.Title ?? "Все";

                        var realEstates = App.Db.RealEstateValues
                            .Include(rev => rev.RealEstate.RealEstateStatus)
                            .Where(rev => rev.FieldId == field.Id)
                            .Select(rev => rev.RealEstate)
                            .Distinct()
                            .ToList();
                        var realEstateCount = realEstates.Count;
                        var draft = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.Draft);
                        var awaitingReview = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.AwaitingReview);
                        var approved = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.Approved);
                        var rejected = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.Rejected);
                        var inProcess = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.InProcessOfRegistration);
                        var dealCompleted = realEstates.Count(re => re.RealEstateStatus.Title == RealEstateStatusKinds.DealCompleted);
                        dataTable.Rows.Add("", sortOrder, title, required, archived, fieldType, dealType, realEstateCount, draft, awaitingReview, approved, rejected, inProcess, dealCompleted);
                    }

                    dataTable.Rows.Add();
                }

                dataTable.Rows.Add();
                dataTable.Rows.Add();
            }

            MainDataGrid.ItemsSource = dataTable.DefaultView;
        }

        private void DownloadAsExcel()
        {
            if (!IsLoaded || ReportComboBox.SelectedItem is not string report || !MainDataGrid.HasItems)
            {
                App.ShowInfo("Нельзя скачать пустую таблицу.", "Сохранение отчёта");
                return;
            }

            DataTable dataTable = ((DataView)MainDataGrid.ItemsSource).Table!;
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.Worksheets.Add(report);
            worksheet.Cell(1, 1).InsertTable(dataTable);
            worksheet.Columns().AdjustToContents();

            var sfd = new SaveFileDialog()
            {
                Filter = "Excel таблица|*.xlsx;",
                DefaultExt = ".xlsx",
                FileName = $"{report} {DateTime.Now:dd-MM-yyyy HHч mmм}.xlsx"
            };

            if (sfd.ShowDialog() == true)
            {
                workbook.SaveAs(sfd.FileName);
                App.ShowInfo("Отчёт успешно сохранён!", "Сохранение отчёта");
            }
        }

        private void RefreshButtons()
        {
            bool isReport2 = ReportComboBox.SelectedItem is string report && report == "Отчёт по использованию полей";
            StartDatePanel.SetToVisibleOrCollapsed(!isReport2);
            EndDatePanel.SetToVisibleOrCollapsed(!isReport2);
        }
    }
}
