using RealEstateProject.Entities;

namespace RealEstateProject.Classes;

public static class UserRoleKinds
{
    public const string Admin = "Администратор";
    public const string Manager = "Менеджер";
    public const string Consultant = "Консультант";
    public const string User = "Пользователь";
    public const string Guest = "Гость";
}

public static class FieldTypeKinds
{
    public const string SelectSingle = "Выбрать один";
    public const string SelectMultiple = "Выбрать несколько";
    public const string NumberMoreThanZero = "Число больше нуля";
    public const string DecimalMoreThanZero = "Десятичное число больше нуля";
    public const string PastOrCurrentDate = "Прошедшая или текущая дата";
    public const string PastOrCurrentYear = "Прошедший или текущий год";

    public static IEnumerable<string> SelectTypes =>
    [
        SelectSingle,
        SelectMultiple
    ];

    public static bool CanCast(FieldType oldFieldType, FieldType newFieldType)
    {
        if (oldFieldType == newFieldType)
        {
            return true;
        }

        return (oldFieldType.Title, newFieldType.Title) switch
        {
            (SelectSingle, SelectMultiple) or (NumberMoreThanZero, DecimalMoreThanZero) => true,
            _ => false
        };
    }
}

public static class RealEstateStatusKinds
{
    public const string Draft = "Черновик";
    public const string AwaitingReview = "Ожидает проверки";
    public const string Approved = "Одобрено";
    public const string Rejected = "Отклонено";
    public const string InProcessOfRegistration = "В процессе оформления";
    public const string DealCompleted = "Сделка завершена";

    public static readonly IReadOnlyList<string> EditableStatuses = [Draft, AwaitingReview, Approved, Rejected];
    public static readonly IReadOnlyList<string> ActiveStatuses = [AwaitingReview, Approved];
}

public static class RealEstateTypeKinds
{
    public const string Flat = "Квартира";
    public const string Garage = "Гараж";
    public const string ParkingSpot = "Парковочное место";
    public const string House = "Дом";
    public const string Land = "Земельный участок";
}

public static class ConsultationStatusKinds
{
    public const string Planned = "Запланирована";
    public const string Completed = "Завершена";
    public const string Cancelled = "Отменена";
}
