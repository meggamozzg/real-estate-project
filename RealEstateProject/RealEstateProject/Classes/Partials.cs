using RealEstateProject.Classes;
using System.Windows;

namespace RealEstateProject.Entities;

public partial class User
{
    public string CreatedAtAsString => App.GetDateAsString(CreatedAt);
    public string UserNameAsString => UserName + (LoginName == null ? "" : $" ({LoginName})");
}

public partial class RealEstate
{
    public decimal TotalPrice => (Price ?? 0) + (ServiceFee ?? 0);
    public string CreatedAtAsString => App.GetDateAsString(CreatedAt);
    public string UpdatedAtAsString => UpdatedAt != null ? App.GetDateAsString(UpdatedAt.Value) : "Нет";
    public string PublishedAtAsString => PublishedAt != null ? App.GetDateAsString(PublishedAt.Value) : "Нет";
    public string DealCompletedAtAsString => DealCompletedAt != null ? App.GetDateAsString(DealCompletedAt.Value) : "Нет";

    private static string PicturePhotoPath => $"{AppDomain.CurrentDomain.BaseDirectory}\\Images\\picture.png";
    public string FirstPhotoPath => App.Db.MediaFiles.Where(mf => mf.RealEstateId == Id).FirstOrDefault(mf => mf.SortOrder == 1)?.PhotoPath ?? PicturePhotoPath;

    public decimal Area => GetArea() ?? 0;
    public decimal PricePerArea => Price != null && Price != 0 && GetArea() != 0 && GetArea() != null ? (Price ?? 0) / Area : 0;
    public decimal? GetArea()
    {
        return RealEstateType?.Title switch
        {
            RealEstateTypeKinds.Flat => decimal.TryParse(RealEstateValues.FirstOrDefault(rev => rev.Field.Title == "Общая площадь, м²")?.Value, out decimal f) ? f : null,
            RealEstateTypeKinds.Garage => decimal.TryParse(RealEstateValues.FirstOrDefault(rev => rev.Field.Title == "Площадь, м²")?.Value, out decimal g) ? g : null,
            RealEstateTypeKinds.ParkingSpot => decimal.TryParse(RealEstateValues.FirstOrDefault(rev => rev.Field.Title == "Площадь, м²")?.Value, out decimal ps) ? ps : null,
            RealEstateTypeKinds.House => decimal.TryParse(RealEstateValues.FirstOrDefault(rev => rev.Field.Title == "Общая площадь, м²")?.Value, out decimal h) ? h : null,
            RealEstateTypeKinds.Land => decimal.TryParse(RealEstateValues.FirstOrDefault(rev => rev.Field.Title == "Площадь участка, сотки")?.Value, out decimal l) ? l : null,
            _ => null
        };
    }
}

public partial class RealEstateType
{
    public int MaxSectionSortOrder => App.Db.Sections.Where(s => s.RealEstateTypeId == Id).Count();
}

public partial class Section
{
    public bool HasPreviousSortOrder => SortOrder > 1;
    public bool HasNextSortOrder => SortOrder < RealEstateType.MaxSectionSortOrder;

    public int MaxFieldSortOrder => App.Db.Fields.Where(f => f.SectionId == Id).Count();

}

public partial class Field
{
    public string IsRequiredAsString => IsRequired ? "Да" : "Нет";
    public string IsArchivedAsString => IsArchived ? "Да" : "Нет";
    public string DealTypeAsString => DealType is not null ? DealType.Title : "Все";
    public Visibility FieldOptionsVisibility => FieldOptions.Any(fo => !fo.IsArchived) && FieldTypeKinds.SelectTypes.Contains(FieldType.Title)
        ? Visibility.Visible
        : Visibility.Collapsed;

    public bool HasPreviousSortOrder => SortOrder > 1;
    public bool HasNextSortOrder => SortOrder < Section.MaxFieldSortOrder;

}

public partial class FieldOption
{
    public string IsArchivedAsString => IsArchived ? "Да" : "Нет";
}

public partial class MediaFile
{
    public string PhotoPath => $"{AppDomain.CurrentDomain.BaseDirectory}\\Images\\{FileName}";
}

public partial class ConsultationRequest
{
    public string CreatedAtAsString => App.GetDateAsString(CreatedAt);
    public string HasPlannedViewingAsString => HasPlannedViewing ? "Да" : "Нет";
    public string DayTimeWindowAsString => HasPlannedViewing ? $"{StartingAt:HH:mm}—{EndingAt:HH:mm}, {App.GetDateAsString(StartingAt!.Value.Date)}" : "Нет записи на просмотр недвижимости";
    public string ConsultantAsString => Consultant?.UserName ?? "Не назначен";
    public string UserAsString => User?.UserName ?? "Не назначен";
}
