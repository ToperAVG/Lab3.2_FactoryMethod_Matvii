// Лабораторна робота №3.2. Породжувальні шаблони. Варіант 5 (інший шаблон).
// Програма для обліку кімнат у гуртожитку. Кімната може бути двомісною або
// тримісною; зберігається інформація про тип кімнати та всіх її мешканців
// (ПІБ, дата народження, факультет, група, форма навчання). Комендант формує
// звіт у вигляді текстового файлу про кожну кімнату.
// Використано шаблон Factory Method (Фабричний метод).

using System.Text;

namespace DormitoryApp;

public static class Program
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Конкретні творці: кожен створює кімнати свого типу фабричним методом.
        RoomCreator doubleCreator = new DoubleRoomCreator();
        RoomCreator tripleCreator = new TripleRoomCreator();

        var dormitory = new Dormitory("Гуртожиток №3", "вул. Студентська, 12");
        var commandant = new Commandant("Литвиненко Галина Петрівна");
        FillDormitory(dormitory, doubleCreator, tripleCreator);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("════════ ОБЛІК КІМНАТ ГУРТОЖИТКУ ════════");
            Console.WriteLine("  1 — Переглянути кімнати");
            Console.WriteLine("  2 — Сформувати звіт коменданта (текстовий файл)");
            Console.WriteLine("  3 — Демонстрація фабричного методу (Factory Method)");
            Console.WriteLine("  0 — Вихід");
            string? choice = Prompt("Ваш вибір: ");

            if (choice is null || choice == "0")
                break;

            switch (choice)
            {
                case "1": ShowRooms(dormitory); break;
                case "2": SaveReport(dormitory, commandant); break;
                case "3": DemonstrateFactoryMethod(new RoomCreator[] { doubleCreator, tripleCreator }); break;
                default: Console.WriteLine("Невідомий пункт меню."); break;
            }
        }

        Console.WriteLine("Роботу завершено.");
    }

    private static void FillDormitory(Dormitory dormitory, RoomCreator doubleCreator, RoomCreator tripleCreator)
    {
        Room r101 = doubleCreator.OpenRoom("101");
        r101.AddResident(new Resident("Петренко Олег Іванович", new DateOnly(2006, 3, 12),
            "Факультет інформаційних технологій", "КН-21", StudyForm.StateOrder));
        r101.AddResident(new Resident("Савчук Денис Андрійович", new DateOnly(2005, 11, 2),
            "Факультет інформаційних технологій", "КН-21", StudyForm.Contract));

        Room r102 = doubleCreator.OpenRoom("102");
        r102.AddResident(new Resident("Коваль Анна Сергіївна", new DateOnly(2007, 1, 25),
            "Економічний факультет", "ЕК-11", StudyForm.StateOrder));
        r102.AddResident(new Resident("Гнатюк Юлія Миколаївна", new DateOnly(2006, 8, 19),
            "Економічний факультет", "ЕК-12", StudyForm.StateOrder));

        Room r201 = tripleCreator.OpenRoom("201");
        r201.AddResident(new Resident("Мороз Віталій Олегович", new DateOnly(2005, 5, 7),
            "Механічний факультет", "МБ-31", StudyForm.Contract));
        r201.AddResident(new Resident("Бойко Сергій Петрович", new DateOnly(2006, 2, 14),
            "Механічний факультет", "МБ-31", StudyForm.StateOrder));
        r201.AddResident(new Resident("Ткачук Роман Ігорович", new DateOnly(2004, 10, 30),
            "Механічний факультет", "МБ-41", StudyForm.Contract));

        Room r202 = tripleCreator.OpenRoom("202");
        r202.AddResident(new Resident("Лисенко Марина Василівна", new DateOnly(2006, 6, 3),
            "Факультет інформаційних технологій", "ІПЗ-22", StudyForm.StateOrder));
        r202.AddResident(new Resident("Кравець Ольга Дмитрівна", new DateOnly(2007, 4, 21),
            "Факультет інформаційних технологій", "ІПЗ-12", StudyForm.Contract));

        foreach (var room in new[] { r101, r102, r201, r202 })
            dormitory.AddRoom(room);
    }

    private static void ShowRooms(Dormitory dormitory)
    {
        Console.WriteLine();
        Console.WriteLine($"{dormitory.Name}, {dormitory.Address} — станом на {Today:dd.MM.yyyy}");
        foreach (var room in dormitory.Rooms)
        {
            Console.WriteLine();
            Console.WriteLine($"Кімната {room.Number} ({room.TypeName}): мешканців {room.Residents.Count} з {room.Capacity}, " +
                              $"базова плата {Commandant.Money(room.BaseRent)}");
            foreach (var r in room.Residents)
                Console.WriteLine($"  • {r.FullName,-27} {r.Group,-7} {r.StudyForm.ToUkrainian(),-23} {Commandant.Money(room.RentFor(r)),14}");
        }
        Console.WriteLine();
        Console.WriteLine($"Усього: мешканців {dormitory.ResidentsCount}, вільних місць {dormitory.FreePlaces}, " +
                          $"квартплата {Commandant.Money(dormitory.TotalRent)}/міс");
    }

    private static void SaveReport(Dormitory dormitory, Commandant commandant)
    {
        string path = commandant.SaveReport(dormitory, Today, "Звіт_коменданта.txt");
        Console.WriteLine();
        Console.WriteLine($"Звіт збережено у файл: {path}");
        Console.WriteLine();
        Console.Write(commandant.BuildReport(dormitory, Today));
    }

    /// <summary>
    /// Клієнтський код працює з абстрактним творцем і не знає,
    /// який саме клас кімнати створює фабричний метод.
    /// </summary>
    private static void DemonstrateFactoryMethod(IEnumerable<RoomCreator> creators)
    {
        Console.WriteLine();
        Console.WriteLine("Виклик фабричного методу через абстрактного творця RoomCreator:");
        int number = 301;
        foreach (RoomCreator creator in creators)
        {
            Room room = creator.OpenRoom((number++).ToString());
            Console.WriteLine();
            Console.WriteLine($"  {creator.GetType().Name}.CreateRoom() → {room.GetType().Name}");
            Console.WriteLine($"    кімната {room.Number}: {room.TypeName}, місць {room.Capacity}, " +
                              $"базова плата {Commandant.Money(room.BaseRent)}");
            Console.WriteLine($"    обладнання: {string.Join(", ", room.Furniture)}");
        }
        Console.WriteLine();
        Console.WriteLine("  Висновок: той самий код OpenRoom() створив різні кімнати —");
        Console.WriteLine("  рішення про клас продукту прийняв підклас-творець.");
    }

    private static string? Prompt(string text)
    {
        Console.Write(text);
        string? line = Console.ReadLine()?.Trim();
        if (Console.IsInputRedirected)
            Console.WriteLine(line);   // показати введення, якщо дані подаються з файлу
        return line;
    }
}
