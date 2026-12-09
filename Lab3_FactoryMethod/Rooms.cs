namespace DormitoryApp;

// ═══════════════════════ Продукт ═══════════════════════

/// <summary>Продукт (Product): кімната гуртожитку.</summary>
public abstract class Room
{
    /// <summary>Контрактники платять на 30 % більше (умовне правило).</summary>
    public const decimal ContractCoefficient = 1.3m;

    private readonly List<Resident> _residents = new();
    private readonly List<string> _furniture;

    protected Room(int capacity, decimal baseRent, IEnumerable<string> furniture)
    {
        Capacity = capacity;
        BaseRent = baseRent;
        _furniture = furniture.ToList();
    }

    public string Number { get; set; } = "—";
    public abstract string TypeName { get; }
    public int Capacity { get; }
    public decimal BaseRent { get; }
    public IReadOnlyList<string> Furniture => _furniture;
    public IReadOnlyList<Resident> Residents => _residents;
    public int FreePlaces => Capacity - _residents.Count;

    public void AddResident(Resident resident)
    {
        ArgumentNullException.ThrowIfNull(resident);
        if (FreePlaces == 0)
            throw new InvalidOperationException($"У кімнаті {Number} немає вільних місць.");
        _residents.Add(resident);
    }

    /// <summary>Квартплата мешканця залежить від типу кімнати і форми навчання.</summary>
    public decimal RentFor(Resident resident) =>
        resident.StudyForm == StudyForm.Contract ? Math.Round(BaseRent * ContractCoefficient, 2) : BaseRent;

    public decimal TotalRent => _residents.Sum(RentFor);
}

// ═══════════════════════ Конкретні продукти ═══════════════════════

/// <summary>Двомісна кімната.</summary>
public sealed class DoubleRoom : Room
{
    public DoubleRoom()
        : base(2, 1_400m, new[] { "2 ліжка", "2 письмові столи", "шафа", "холодильник" }) { }

    public override string TypeName => "двомісна";
}

/// <summary>Тримісна кімната.</summary>
public sealed class TripleRoom : Room
{
    public TripleRoom()
        : base(3, 1_000m, new[] { "3 ліжка", "2 письмові столи", "2 шафи", "холодильник" }) { }

    public override string TypeName => "тримісна";
}
