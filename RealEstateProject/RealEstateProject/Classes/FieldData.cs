using RealEstateProject.Entities;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using Xceed.Wpf.Toolkit;

namespace RealEstateProject.Classes;

public class FieldData(Section section, Field field)
{
    public FieldData(Section section, Field field, List<RealEstateValue> values) : this(section, field)
    {
        switch (FieldTypeTitle)
        {
            case FieldTypeKinds.SelectSingle:
                SelectedOption = values[0].FieldOption;
                break;
            case FieldTypeKinds.SelectMultiple:
                SelectedOptions = [.. values.Select(v => v.FieldOption!).OrderBy(fo => fo.SortOrder)];
                break;
            case FieldTypeKinds.NumberMoreThanZero:
            case FieldTypeKinds.DecimalMoreThanZero:
            case FieldTypeKinds.PastOrCurrentDate:
            case FieldTypeKinds.PastOrCurrentYear:
                Value = values[0].Value;
                break;
            default: throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}");
        }
    }

    public string FieldTypeTitle { get; } = field.FieldType.Title;
    public Section Section { get; } = section;
    public Field Field { get; } = field;
    public List<FieldOption> FieldOptions { get; } = [.. field.FieldOptions.Where(fo => !fo.IsArchived).OrderBy(fo => fo.SortOrder)];
    public FieldOption? SelectedOption { get; set; } = null;
    public List<FieldOption>? SelectedOptions { get; set; } = null;
    public string? Value { get; private set; } = null;

    public void SetValue(UIElement box)
    {
        var comboBox = box as ComboBox;
        var checkComboBox = box as CheckComboBox;
        var textBox = box as TextBox;
        var maskedTextBox = box as MaskedTextBox;

        switch (FieldTypeTitle)
        {
            case FieldTypeKinds.SelectSingle:
                SelectedOption = (FieldOption)comboBox!.SelectedItem;
                break;
            case FieldTypeKinds.SelectMultiple:
                SelectedOptions = [.. checkComboBox!.SelectedItems.Cast<FieldOption>()];
                break;
            case FieldTypeKinds.NumberMoreThanZero:
            case FieldTypeKinds.DecimalMoreThanZero:
                Value = textBox!.Text;
                break;
            case FieldTypeKinds.PastOrCurrentDate:
            case FieldTypeKinds.PastOrCurrentYear:
                Value = maskedTextBox!.Text;
                break;
            default: throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}");
        }
    }

    public bool IsEmpty() => FieldTypeTitle switch
    {
        FieldTypeKinds.SelectSingle => SelectedOption == null || SelectedOption.Id == 0,
        FieldTypeKinds.SelectMultiple => SelectedOptions == null || SelectedOptions.Count == 0,
        FieldTypeKinds.NumberMoreThanZero => string.IsNullOrWhiteSpace(Value) || Value == "0",
        FieldTypeKinds.DecimalMoreThanZero => string.IsNullOrWhiteSpace(Value) || Value == "0,00",
        FieldTypeKinds.PastOrCurrentDate or FieldTypeKinds.PastOrCurrentYear => string.IsNullOrWhiteSpace(Value),
        _ => throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}")
    };

    public string? Validate()
    {
        if (!Field.IsRequired && IsEmpty())
        {
            return null;
        }

        var action = FieldTypeTitle switch
        {
            FieldTypeKinds.SelectSingle => !IsEmpty() ? null : "надо выбрать один вариант из списка.",
            FieldTypeKinds.SelectMultiple => !IsEmpty() ? null : "надо выбрать один или несколько вариантов из списка.",
            FieldTypeKinds.NumberMoreThanZero => int.TryParse(Value, out int n) && n > 0 ? null : "надо ввести целое число больше нуля.",
            FieldTypeKinds.DecimalMoreThanZero => decimal.TryParse(Value, out decimal d) && d > 0 ? null : "надо ввести десятичное число больше нуля.",
            FieldTypeKinds.PastOrCurrentDate => App.IsDate(Value) ? null : "надо ввести дату в формате \"дд-мм-гггг\".",
            FieldTypeKinds.PastOrCurrentYear => App.IsYear(Value) ? null : "надо ввести год, состоящий из четырёх цифр.",
            _ => throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}")
        };

        string? error = null;
        if (action != null)
        {
            var fieldName = Field.IsRequired ? "В обязательном поле" : "В поле";
            error = $"{fieldName} \"{Field.Title}\" {action}";
        }

        return error;
    }

    public List<RealEstateValue> ToValue(RealEstate realEstate)
    {
        if (IsEmpty())
        {
            throw new Exception("Пустое значение.");
        }

        return FieldTypeTitle switch
        {
            FieldTypeKinds.SelectSingle => [new RealEstateValue()
                {
                    RealEstateId = realEstate.Id,
                    FieldId = Field.Id,
                    FieldOptionId = SelectedOption!.Id
                }],
            FieldTypeKinds.SelectMultiple => [.. SelectedOptions!.OrderBy(fo => fo.SortOrder).Select(so => new RealEstateValue()
                {
                    RealEstateId = realEstate.Id,
                    FieldId = Field.Id,
                    FieldOptionId = so.Id
                })],
            FieldTypeKinds.NumberMoreThanZero or FieldTypeKinds.DecimalMoreThanZero
            or FieldTypeKinds.PastOrCurrentDate or FieldTypeKinds.PastOrCurrentYear => [new RealEstateValue()
                {
                    RealEstateId = realEstate.Id,
                    FieldId = Field.Id,
                    Value = Value
                }],
            _ => throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}"),
        };
    }

    public string ToValueAsString()
    {
        if (IsEmpty())
        {
            throw new Exception("Пустое значение.");
        }

        string value = FieldTypeTitle switch
        {
            FieldTypeKinds.SelectSingle => SelectedOption!.Title,
            FieldTypeKinds.SelectMultiple => string.Join(", ", SelectedOptions!.OrderBy(fo => fo.SortOrder).Select(fo => fo.Title)),
            FieldTypeKinds.NumberMoreThanZero => int.Parse(Value!).ToString("D0"),
            FieldTypeKinds.DecimalMoreThanZero => decimal.Parse(Value!).ToString("N2"),
            FieldTypeKinds.PastOrCurrentDate => DateTime.Parse(Value!).ToString("dd-MM-yyyy"),
            FieldTypeKinds.PastOrCurrentYear => int.Parse(Value!).ToString("D4"),
            _ => throw new ArgumentException($"Не поддерживается тип поля: {FieldTypeTitle}"),
        };

        return $"{Field.Title}: {value}";
    }
}
