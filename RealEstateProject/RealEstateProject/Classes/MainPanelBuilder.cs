using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace RealEstateProject.Classes;

public static class MainPanelBuilder
{
    public static TextBlock CreateSectionTitle(string title) => new()
    {
        FontSize = 20,
        Text = title,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(0, 20, 0, 0)
    };

    public static TextBlock CreateValueAsStringBlock(FieldData fieldData) => new()
    {
        Text = fieldData.ToValueAsString(),
        VerticalAlignment = VerticalAlignment.Center,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 5, 0, 0)
    };

    public static StackPanel CreateFieldPanel(FieldData fieldData)
    {
        var stackPanel = new StackPanel()
        {
            Tag = fieldData,
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 10, 0, 0)
        };
        stackPanel.Children.Add(CreateFieldTitle(fieldData.Field));
        stackPanel.Children.Add(CreateFieldBox(fieldData));
        return stackPanel;
    }

    private static TextBlock CreateFieldTitle(Field field)
    {
        var textBlock = new TextBlock()
        {
            Width = 280,
            Margin = new Thickness(0, 0, 15, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };

        textBlock.Inlines.Add(field.Title + ":");

        if (field.IsRequired)
        {
            textBlock.ToolTip = "Обязательное поле";
            textBlock.Inlines.Add(new Run()
            {
                Text = " *",
                Foreground = new SolidColorBrush(Colors.Red),
                FontWeight = FontWeights.Bold
            });
        }

        return textBlock;
    }

    public static UIElement CreateFieldBox(FieldData fieldData)
    {
        return fieldData.FieldTypeTitle switch
        {
            FieldTypeKinds.SelectSingle => CreateSelectSingleBox(fieldData),
            FieldTypeKinds.SelectMultiple => CreateSelectMultipleBox(fieldData),
            FieldTypeKinds.NumberMoreThanZero => CreateNumberMoreThanZeroBox(fieldData),
            FieldTypeKinds.DecimalMoreThanZero => CreateDecimalMoreThanZeroBox(fieldData),
            FieldTypeKinds.PastOrCurrentDate => CreatePastOrCurrentDateBox(fieldData),
            FieldTypeKinds.PastOrCurrentYear => CreatePastOrCurrentYearBox(fieldData),
            _ => throw new ArgumentException($"Неизвестный тип поля: {fieldData.FieldTypeTitle}")
        };
    }

    public static void DisposeFields(StackPanel mainPanel)
    {
        var stackPanels = mainPanel.Children.OfType<StackPanel>().ToList();
        var textBoxes = stackPanels.SelectMany(sp => sp.Children.OfType<TextBox>());
        var checkComboBoxes = stackPanels.SelectMany(sp => sp.Children.OfType<CheckComboBox>());

        foreach (var textBox in textBoxes)
        {
            textBox.LostFocus -= NumberMoreThanZeroTextBox_LostFocus;
            textBox.LostFocus -= DecimalMoreThanZeroTextBox_LostFocus;
        }

        foreach (var checkComboBox in checkComboBoxes)
        {
            checkComboBox.PreviewMouseWheel -= SelectMultipleCheckComboBox_PreviewMouseWheel;
        }
    }

    private static ComboBox CreateSelectSingleBox(FieldData fieldData)
    {
        var notSelected = new FieldOption()
        {
            Id = 0,
            Title = "Не выбрано",
            SortOrder = 0,
            FieldId = fieldData.Field.Id
        };
        List<FieldOption> fieldOptions = [notSelected, .. fieldData.FieldOptions];
        var comboBox = new ComboBox
        {
            DisplayMemberPath = "Title",
            Width = 240,
            HorizontalAlignment = HorizontalAlignment.Left,
            ItemsSource = fieldOptions,
            SelectedItem = fieldData.SelectedOption ?? fieldOptions.First()
        };
        return comboBox;
    }

    private static CheckComboBox CreateSelectMultipleBox(FieldData fieldData)
    {
        var checkComboBox = new CheckComboBox()
        {
            DisplayMemberPath = "Title",
            Delimiter = ", ",
            Width = 240,
            HorizontalAlignment = HorizontalAlignment.Left,
            ItemsSource = fieldData.FieldOptions,
        };

        if (fieldData.SelectedOptions != null)
        {
            foreach (var option in fieldData.SelectedOptions)
            {
                checkComboBox.SelectedItems.Add(option);
            }
        }

        checkComboBox.PreviewMouseWheel += SelectMultipleCheckComboBox_PreviewMouseWheel;
        return checkComboBox;
    }

    private static TextBox CreateNumberMoreThanZeroBox(FieldData fieldData)
    {
        var textBox = new TextBox()
        {
            Width = 240,
            Text = fieldData.Value ?? "0"
        };
        textBox.LostFocus += NumberMoreThanZeroTextBox_LostFocus;
        return textBox;
    }

    private static TextBox CreateDecimalMoreThanZeroBox(FieldData fieldData)
    {
        var textBox = new TextBox()
        {
            Width = 240,
            Text = fieldData.Value ?? "0,00"
        };
        textBox.LostFocus += DecimalMoreThanZeroTextBox_LostFocus;
        return textBox;
    }

    private static MaskedTextBox CreatePastOrCurrentDateBox(FieldData fieldData) => new()
    {
        Width = 240,
        Mask = "00-00-0000",
        Text = fieldData.Value
    };

    private static MaskedTextBox CreatePastOrCurrentYearBox(FieldData fieldData) => new()
    {
        Width = 240,
        Mask = "0000",
        Text = fieldData.Value
    };

    private static void SelectMultipleCheckComboBox_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
        var checkComboBox = (CheckComboBox)sender;
        var scrollViewer = checkComboBox.Template?.FindName("DropDownScrollViewer", checkComboBox) as ScrollViewer;
        scrollViewer?.ScrollToVerticalOffset(scrollViewer.VerticalOffset - e.Delta / 3);
        e.Handled = true;
    }

    private static void NumberMoreThanZeroTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        var textBox = (TextBox)sender;
        textBox.Text = int.TryParse(textBox.Text, out int number) ? number.ToString("D0") : "0";
    }

    public static void DecimalMoreThanZeroTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        var textBox = (TextBox)sender;
        textBox.Text = decimal.TryParse(textBox.Text.Replace('.', ','), out decimal number) ? number.ToString("N2") : "0,00";
    }
}
