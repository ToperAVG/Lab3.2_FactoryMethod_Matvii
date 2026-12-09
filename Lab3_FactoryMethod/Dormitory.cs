using System.Globalization;
using System.Text;

namespace DormitoryApp;

/// <summary>Гуртожиток — контейнер кімнат.</summary>
public sealed class Dormitory
{
    private readonly List<Room> _rooms = new();

    public Dormitory(string name, string address)
    {
        Name = name;
        Address = address;
    }

    public string Name { get; }
    public string Address { get; }
    public IReadOnlyList<Room> Rooms => _rooms;

    public void AddRoom(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (_rooms.Any(r => r.Number == room.Number))
            throw new InvalidOperationException($"Кімната {room.Number} вже існує.");
        _rooms.Add(room);
    }

    public Room? Find(string number) => _rooms.FirstOrDefault(r => r.Number == number);

    public int ResidentsCount => _rooms.Sum(r => r.Residents.Count);
    public int FreePlaces => _rooms.Sum(r => r.FreePlaces);
    public decimal TotalRent => _rooms.Sum(r => r.TotalRent);
}

/// <summary>Комендант гуртожитку: формує звіт про кожну кімнату у текстовий файл.</summary>
public sealed class Commandant
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("uk-UA");

    public Commandant(string fullName) => FullName = fullName;

    public string FullName { get; }

    public string BuildReport(Dormitory dormitory, DateOnly date)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ЗВІТ ПРО КІМНАТИ ГУРТОЖИТКУ");
        sb.AppendLine($"{dormitory.Name}, {dormitory.Address}");
        sb.AppendLine($"Комендант: {FullName}");
        sb.AppendLine($"Дата формування: {date:dd.MM.yyyy}");
        sb.AppendLine(new string('=', 60));

        foreach (var room in dormitory.Rooms)
        {
            sb.AppendLine($"Кімната {room.Number} — {room.TypeName} (місць: {room.Capacity}, вільних: {room.FreePlaces})");
            sb.AppendLine($"Обладнання: {string.Join(", ", room.Furniture)}");
            sb.AppendLine($"Кількість мешканців: {room.Residents.Count}");

            int i = 1;
            foreach (var r in room.Residents)
            {
                sb.AppendLine($"  {i++}. {r.FullName}");
                sb.AppendLine($"     Дата народження: {r.BirthDate:dd.MM.yyyy} (вік {r.AgeOn(date)})");
                sb.AppendLine($"     Факультет: {r.Faculty}, група {r.Group}");
                sb.AppendLine($"     Форма навчання: {r.StudyForm.ToUkrainian()}");
                sb.AppendLine($"     Квартплата: {Money(room.RentFor(r))}/міс");
            }

            sb.AppendLine($"Разом квартплата по кімнаті: {Money(room.TotalRent)}/міс");
            sb.AppendLine(new string('-', 60));
        }

        sb.AppendLine($"ПІДСУМОК: кімнат {dormitory.Rooms.Count}, мешканців {dormitory.ResidentsCount}, " +
                      $"вільних місць {dormitory.FreePlaces}");
        sb.AppendLine($"Загальна квартплата: {Money(dormitory.TotalRent)}/міс");
        return sb.ToString();
    }

    /// <summary>Записує звіт у текстовий файл (UTF-8, відкривається в Блокноті) і повертає повний шлях.</summary>
    public string SaveReport(Dormitory dormitory, DateOnly date, string fileName)
    {
        string path = Path.GetFullPath(fileName);
        File.WriteAllText(path, BuildReport(dormitory, date), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return path;
    }

    public static string Money(decimal value) => value.ToString("N2", Uk) + " грн";
}
