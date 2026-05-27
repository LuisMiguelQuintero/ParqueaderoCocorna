using System;

namespace ParqueaderoCocorna.Domain.Enums
{
    public enum VehicleType
    {
        Motorcycle = 1,
        Car = 2,
        Bus = 3
    }

    public enum RegistryStatus
    {
        Active = 1,
        Finalized = 2,
        Cancelled = 3
    }

    public enum UserRole
    {
        Operator = 1,
        Administrator = 2,
        Guard = 3
    }

    public enum TariffType
    {
        Motorcycle = 1,
        Car = 2,
        Bus = 3
    }
}