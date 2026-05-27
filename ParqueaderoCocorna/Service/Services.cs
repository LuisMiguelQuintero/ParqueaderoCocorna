using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;
using ParqueaderoCocorna.Exception;
using ParqueaderoCocorna.Repository;
using ParqueaderoCocorna.Strategy.Implementations;
using ParqueaderoCocorna.Utilities;

namespace ParqueaderoCocorna.Service
{
    // Servicio para gestionar usuarios
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Login(string email, string password)
        {
            if (!Validator.ValidateEmail(email))
                throw new InvalidCredentialsException(email);

            var user = _userRepository.GetByEmail(email);

            if (user == null)
                throw new InvalidCredentialsException(email);

            if (!PasswordEncryptor.Verify(password, user.PasswordHash))
                throw new InvalidCredentialsException(email);

            if (!user.Active)
                throw new AccessDeniedException($"El usuario {email} está inactivo");

            return user;
        }

        public User Register(string name, string email, string password, UserRole role)
        {
            if (!Validator.ValidateNotEmpty(name))
                throw new ArgumentException("El nombre no puede estar vacío");

            if (!Validator.ValidateEmail(email))
                throw new ArgumentException("Email inválido");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                throw new ArgumentException("La contraseña debe tener al menos 4 caracteres");

            var existingUser = _userRepository.GetByEmail(email);
            if (existingUser != null)
                throw new ArgumentException($"El email {email} ya está registrado");

            var user = new User(name, email, PasswordEncryptor.Encrypt(password), role);
            return _userRepository.Save(user);
        }

        public User GetById(int id)
        {
            return _userRepository.GetById(id);
        }

        public List<User> GetAll()
        {
            return _userRepository.GetAll();
        }
    }

    // Servicio para gestionar tarifas
    public class TariffService
    {
        private readonly ITariffRepository _tariffRepository;

        public TariffService(ITariffRepository tariffRepository)
        {
            _tariffRepository = tariffRepository;
        }

        public Tariff GetByType(VehicleType vehicleType)
        {
            var tariffType = (TariffType)vehicleType;
            var tariff = _tariffRepository.GetByType(tariffType);

            if (tariff == null)
                throw new ArgumentException($"No hay tarifa configurada para {vehicleType}");

            if (!tariff.Active)
                throw new ArgumentException($"La tarifa para {vehicleType} está inactiva");

            return tariff;
        }

        public Tariff GetById(int id)
        {
            return _tariffRepository.GetById(id);
        }

        public List<Tariff> GetActive()
        {
            return _tariffRepository.GetActive();
        }

        public Tariff CreateOrUpdate(TariffType type, decimal basePrice, decimal additionalPrice)
        {
            if (!Validator.ValidatePositiveValue(basePrice))
                throw new ArgumentException("El precio base debe ser mayor a 0");

            if (!Validator.ValidatePositiveValue(additionalPrice))
                throw new ArgumentException("El precio adicional debe ser mayor a 0");

            var tariff = _tariffRepository.GetByType(type);

            if (tariff == null)
            {
                tariff = new Tariff
                {
                    Type = type,
                    BasePrice = basePrice,
                    AdditionalPrice = additionalPrice,
                    Active = true
                };
            }
            else
            {
                tariff.BasePrice = basePrice;
                tariff.AdditionalPrice = additionalPrice;
            }

            return _tariffRepository.Save(tariff);
        }
    }

    // Servicio para gestionar registros
    public class RegistryService
    {
        private readonly IRegistryRepository _registryRepository;
        private readonly List<Observer.IObserver> _observers = new List<Observer.IObserver>();

        public RegistryService(IRegistryRepository registryRepository)
        {
            _registryRepository = registryRepository;
        }

        public void Subscribe(Observer.IObserver observer)
        {
            _observers.Add(observer);
        }

        public Registry RegisterEntry(string plate, VehicleType type, string brand, string color)
        {
            bool esValido = Validator.ValidatePlate(plate);
            System.Diagnostics.Debug.WriteLine($"Placa: {plate} - Válida: {esValido}");

            if (!esValido)
                throw new ArgumentException("Formato de placa inválido. Usa: ABC123 o ABC12A");
            plate = plate.ToUpper();

            // Verificar si ya hay un registro activo para esta placa
            var activeRegistry = _registryRepository.FindByActivePlate(plate);
            if (activeRegistry != null)
                throw new System.Exception($"La placa {plate} ya tiene un registro activo");

            var vehicle = Factory.VehicleFactory.Create(type, plate, brand, color);
            var registry = new Registry(vehicle);

            return _registryRepository.Save(registry);
        }

        public Registry RegisterExit(string plate)
        {
            if (!Validator.ValidatePlate(plate))
                throw new ArgumentException("Formato de placa inválido");

            plate = plate.ToUpper();

            var registry = _registryRepository.FindByActivePlate(plate);
            if (registry == null)
                throw new System.Exception($"No hay registro activo para la placa {plate}");

            registry.ExitTime = DateTime.Now;
            registry.Status = RegistryStatus.Finalized;

            // Calcular minutos estacionado
            if (registry.ExitTime.HasValue)
            {
                registry.MinutesParked = TimeCalculator.CalculateMinutes(
                    registry.EntryTime,
                    registry.ExitTime.Value);
            }

            return _registryRepository.Save(registry);
        }

        public Registry GetById(int id)
        {
            return _registryRepository.GetById(id);
        }

        public int CountActive()
        {
            var active = _registryRepository.GetActive();
            return active.Count;
        }

        public List<Registry> GetByDate(DateTime date)
        {
            return _registryRepository.GetByDate(date);
        }
        public List<Registry> GetAll()
        {
            return _registryRepository.GetAll();
        }

        public List<Registry> GetFinishedByDate(DateTime date)
        {
            return _registryRepository.GetFinishedByDate(date);
        }

        public IEnumerable<Registry> GetByExitDate(DateTime date)
        {
            return _registryRepository.GetByExitDate(date);
        }

        private void NotifyObservers(Registry registry)
        {
            foreach (var observer in _observers)
            {
                observer.Update(registry);
            }
        }
    }

    // Servicio para gestionar pagos
    public class PaymentService
    {
        private readonly IRegistryRepository _registryRepository;
        private readonly TariffService _tariffService;
        private readonly List<Observer.IObserver> _observers = new List<Observer.IObserver>();

        public PaymentService(IRegistryRepository registryRepository, TariffService tariffService)
        {
            _registryRepository = registryRepository;
            _tariffService = tariffService;
        }

        public void Subscribe(Observer.IObserver observer)
        {
            _observers.Add(observer);
        }

        public Registry ConfirmPayment(int registryId)
        {
            var registry = _registryRepository.GetById(registryId);
            if (registry == null)
                throw new ArgumentException($"Registro {registryId} no encontrado");

            if (registry.Status != RegistryStatus.Finalized)
                throw new ArgumentException("El registro debe estar finalizado para confirmar pago");

            if (!registry.MinutesParked.HasValue || registry.MinutesParked <= 0)
                throw new ArgumentException("Tiempo de estacionamiento inválido");

            // Obtener tarifa y calcular monto
            var tariff = _tariffService.GetByType(registry.Vehicle.Type);
            var calculator = TariffCalculationFactory.GetCalculation(registry.Vehicle.Type);
            var amountToPay = calculator.Calculate(registry.MinutesParked.Value, tariff);

            registry.AmountPaid = amountToPay;
            registry.Status = RegistryStatus.Finalized;

            var updatedRegistry = _registryRepository.Save(registry);

            NotifyObservers(updatedRegistry);

            return updatedRegistry;
        }

        private void NotifyObservers(Registry registry)
        {
            foreach (var observer in _observers)
            {
                observer.Update(registry);
            }
        }
    }

    // Servicio para generar reportes
    public class ReportService
    {
        private readonly IReportRepository _reportRepository;
        private readonly IRegistryRepository _registryRepository;

        public ReportService(IReportRepository reportRepository, IRegistryRepository registryRepository)
        {
            _reportRepository = reportRepository;
            _registryRepository = registryRepository;
        }

        public Report GenerateDailyReport(DateTime date)
        {
            var finishedRegistries = _registryRepository.GetFinishedByDate(date);

            if (finishedRegistries.Count == 0)
            {
                return new Report
                {
                    Date = date.Date,
                    TotalVehicles = 0,
                    TotalMotorcycles = 0,
                    TotalCars = 0,
                    TotalBuses = 0,
                    TotalIncome = 0
                };
            }

            int motorcycles = 0, cars = 0, buses = 0;
            decimal totalIncome = 0;

            foreach (var registry in finishedRegistries)
            {
                switch (registry.Vehicle.Type)
                {
                    case VehicleType.Motorcycle:
                        motorcycles++;
                        break;
                    case VehicleType.Car:
                        cars++;
                        break;
                    case VehicleType.Bus:
                        buses++;
                        break;
                }

                if (registry.AmountPaid.HasValue)
                    totalIncome += registry.AmountPaid.Value;
            }

            var report = new Report
            {
                Date = date.Date,
                TotalVehicles = finishedRegistries.Count,
                TotalMotorcycles = motorcycles,
                TotalCars = cars,
                TotalBuses = buses,
                TotalIncome = totalIncome
            };

            return _reportRepository.Save(report);
        }

        public Report GetByDate(DateTime date)
        {
            return _reportRepository.GetByDate(date);
        }

        public List<Report> GetByRange(DateTime startDate, DateTime endDate)
        {
            return _reportRepository.GetByRange(startDate, endDate);
        }
    }
}
