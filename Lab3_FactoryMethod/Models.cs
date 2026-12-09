namespace DormitoryApp;

/// <summary>Форма навчання мешканця.</summary>
public enum StudyForm
{
    StateOrder,   // державне замовлення
    Contract,     // за кошти фізичних осіб
}

public static class StudyFormExtensions
{
    public static string ToUkrainian(this StudyForm form) => form switch
    {
        StudyForm.StateOrder => "державне замовлення",
        StudyForm.Contract   => "за кошти фізичних осіб",
        _ => throw new ArgumentOutOfRangeException(nameof(form)),
    };
}

/// <summary>Мешканець гуртожитку.</summary>
public sealed record Resident(
    string FullName,
    DateOnly BirthDate,
    string Faculty,
    string Group,
    StudyForm StudyForm)
{
    public int AgeOn(DateOnly date)
    {
        int years = date.Year - BirthDate.Year;
        if (date < BirthDate.AddYears(years)) years--;
        return years;
    }
}
