using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public bool Active { get; set; }
        public DateTime CreationDate { get; set; }

        public User() { }

        public User(string name, string email, string passwordHash, UserRole role)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            Active = true;
            CreationDate = DateTime.Now;
        }
    }

    public class Vehicle
    {
        public int Id { get; set; }
        public string Plate { get; set; }
        public VehicleType Type { get; set; }
        public string Brand { get; set; }
        public string Color { get; set; }

        public Vehicle() { }

        public Vehicle(string plate, VehicleType type, string brand, string color)
        {
            Plate = plate?.ToUpper();
            Type = type;
            Brand = brand;
            Color = color;
        }
    }

    public class Tariff
    {
        public int Id { get; set; }
        public TariffType Type { get; set; }
        public decimal BasePrice { get; set; }
        public decimal AdditionalPrice { get; set; }
        public bool Active { get; set; }
    }

    public class Registry
    {
        public int Id { get; set; }
        public Vehicle Vehicle { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public RegistryStatus Status { get; set; }
        public decimal? AmountPaid { get; set; }
        public long? MinutesParked { get; set; }

        public Registry() { }

        public Registry(Vehicle vehicle)
        {
            Vehicle = vehicle;
            EntryTime = DateTime.Now;
            Status = RegistryStatus.Active;
        }

        public override string ToString()
        {
            return $"{Vehicle.Plate} - {Vehicle.Type} - {EntryTime:HH:mm tt}";
        }
    }

    public class Report
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int TotalVehicles { get; set; }
        public int TotalMotorcycles { get; set; }
        public int TotalCars { get; set; }
        public int TotalBuses { get; set; }
        public decimal TotalIncome { get; set; }
    }
}