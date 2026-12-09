namespace DormitoryApp;

// ═══════════════════════ Творець ═══════════════════════

/// <summary>
/// Творець (Creator): оголошує фабричний метод CreateRoom(), який повертає
/// продукт Room. Рішення, ЯКУ саме кімнату створити, приймають підкласи.
/// </summary>
public abstract class RoomCreator
{
    /// <summary>Фабричний метод.</summary>
    public abstract Room CreateRoom();

    /// <summary>
    /// Операція творця, що використовує фабричний метод
    /// (у структурі шаблону — AnOperation).
    /// </summary>
    public Room OpenRoom(string number)
    {
        Room room = CreateRoom();
        room.Number = number;
        return room;
    }
}

// ═══════════════════════ Конкретні творці ═══════════════════════

/// <summary>Конкретний творець: створює двомісні кімнати.</summary>
public sealed class DoubleRoomCreator : RoomCreator
{
    public override Room CreateRoom() => new DoubleRoom();
}

/// <summary>Конкретний творець: створює тримісні кімнати.</summary>
public sealed class TripleRoomCreator : RoomCreator
{
    public override Room CreateRoom() => new TripleRoom();
}
