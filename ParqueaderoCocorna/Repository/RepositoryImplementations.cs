using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ParqueaderoCocorna.Configuration;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Repository
{
    // Implementación del repositorio de Registros
    public class RegistryRepository : IRegistryRepository
    {
        public Registry Save(Registry registry)
        {
            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                try
                {
                    if (registry.Id == 0)
                    {
                        // Insertar nuevo registro
                        command.CommandText = @"
                    INSERT INTO Registry 
                    (Plate, VehicleType, Brand, Color, EntryTime, Status)
                    VALUES 
                    (@plate, @type, @brand, @color, @entry, @status);
                    
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                        command.Parameters.AddWithValue("@plate", registry.Vehicle.Plate ?? "");
                        command.Parameters.AddWithValue("@type", (int)registry.Vehicle.Type);
                        command.Parameters.AddWithValue("@brand", registry.Vehicle.Brand ?? "");
                        command.Parameters.AddWithValue("@color", registry.Vehicle.Color ?? "");
                        command.Parameters.AddWithValue("@entry", registry.EntryTime);
                        command.Parameters.AddWithValue("@status", (int)registry.Status);

                        var id = (int)command.ExecuteScalar();
                        registry.Id = id;

                        System.Diagnostics.Debug.WriteLine($"✅ Registro insertado con ID: {id}");
                    }
                    else
                    {
                        // Actualizar registro existente
                        command.CommandText = @"
                    UPDATE Registry 
                    SET ExitTime = @exit, Status = @status, 
                        MinutesParked = @minutes, AmountPaid = @amount
                    WHERE Id = @id";

                        command.Parameters.AddWithValue("@exit", registry.ExitTime ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@status", (int)registry.Status);
                        command.Parameters.AddWithValue("@minutes", registry.MinutesParked ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@amount", registry.AmountPaid ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@id", registry.Id);

                        command.ExecuteNonQuery();

                        System.Diagnostics.Debug.WriteLine($"✅ Registro actualizado: {registry.Id}");
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error en Save: {ex.Message}");
                    throw;
                }
            }

            return registry;
        }


        public Registry GetById(int id)
        {
            const string sql = "SELECT * FROM Registry WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapRegistry(reader);
                    }
                }
            }

            return null;
        }

        public Registry FindByActivePlate(string plate)
        {
            const string sql = @"
                SELECT TOP 1 * FROM Registry 
                WHERE Plate = @plate AND Status = @status
                ORDER BY EntryTime DESC";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@plate", plate.ToUpper());
                command.Parameters.AddWithValue("@status", (int)RegistryStatus.Active);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapRegistry(reader);
                    }
                }
            }

            return null;
        }

        public List<Registry> GetActive()
        {
            const string sql = @"
                SELECT * FROM Registry 
                WHERE Status = @status 
                ORDER BY EntryTime DESC";

            return ExecuteQuery(sql, new SqlParameter("@status", (int)RegistryStatus.Active));
        }

        public List<Registry> GetByDate(DateTime date)
        {
            const string sql = @"
                SELECT * FROM Registry 
                WHERE CONVERT(DATE, EntryTime) = @date 
                ORDER BY EntryTime DESC";

            return ExecuteQuery(sql, new SqlParameter("@date", date.Date));
        }

        public List<Registry> GetFinishedByDate(DateTime date)
        {
            const string sql = @"
                SELECT * FROM Registry 
                WHERE CONVERT(DATE, EntryTime) = @date AND Status = @status
                ORDER BY EntryTime DESC";

            var parameters = new[]
            {
                new SqlParameter("@date", date.Date),
                new SqlParameter("@status", (int)RegistryStatus.Finalized)
            };

            return ExecuteQuery(sql, parameters);
        }

        public List<Registry> GetByExitDate(DateTime date)
        {
            const string sql = @"
        SELECT * FROM Registry 
        WHERE CONVERT(DATE, ExitTime) = @date 
        ORDER BY ExitTime DESC";

            return ExecuteQuery(sql, new SqlParameter("@date", date.Date));
        }

        public List<Registry> GetAll()
        {
            const string sql = "SELECT * FROM Registry ORDER BY EntryTime DESC";
            return ExecuteQuery(sql);
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Registry WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private List<Registry> ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            var registries = new List<Registry>();

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        registries.Add(MapRegistry(reader));
                    }
                }
            }

            return registries;
        }

        private Registry MapRegistry(SqlDataReader reader)
        {
            return new Registry
            {
                Id = (int)reader["Id"],
                Vehicle = new Vehicle
                {
                    Plate = reader["Plate"].ToString(),
                    Type = (VehicleType)(int)reader["VehicleType"],
                    Brand = reader["Brand"].ToString(),
                    Color = reader["Color"].ToString()
                },
                EntryTime = (DateTime)reader["EntryTime"],
                ExitTime = reader["ExitTime"] != DBNull.Value ? (DateTime)reader["ExitTime"] : null,
                Status = (RegistryStatus)(int)reader["Status"],
                MinutesParked = reader["MinutesParked"] != DBNull.Value ? (long)reader["MinutesParked"] : null,
                AmountPaid = reader["AmountPaid"] != DBNull.Value ? (decimal)reader["AmountPaid"] : null
            };
        }
    }

    // Implementación del repositorio de Usuarios
    // Implementación del repositorio de Usuarios
    public class UserRepository : IUserRepository
    {
        public User Save(User user)
        {
            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (user.Id == 0)
                {
                    command.CommandText = @"
                    INSERT INTO [User] 
                    (Name, Email, PasswordHash, Role, Active, CreationDate)
                    VALUES 
                    (@name, @email, @hash, @role, @active, @date);
                    
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@email", user.Email);
                    command.Parameters.AddWithValue("@hash", user.PasswordHash);
                    command.Parameters.AddWithValue("@role", (int)user.Role);
                    command.Parameters.AddWithValue("@active", user.Active);
                    command.Parameters.AddWithValue("@date", user.CreationDate);

                    var id = (int)command.ExecuteScalar();
                    user.Id = id;
                }
                else
                {
                    command.CommandText = @"
                    UPDATE [User] 
                    SET Name = @name, Email = @email, Role = @role, Active = @active
                    WHERE Id = @id";

                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@email", user.Email);
                    command.Parameters.AddWithValue("@role", (int)user.Role);
                    command.Parameters.AddWithValue("@active", user.Active);
                    command.Parameters.AddWithValue("@id", user.Id);

                    command.ExecuteNonQuery();
                }
            }

            return user;
        }

        public User GetById(int id)
        {
            const string sql = "SELECT * FROM [User] WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }

            return null;
        }

        public User GetByEmail(string email)
        {
            const string sql = "SELECT * FROM [User] WHERE Email = @email";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@email", email);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }

            return null;
        }

        public List<User> GetAll()
        {
            const string sql = "SELECT * FROM [User] ORDER BY Name";

            var users = new List<User>();

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    users.Add(MapUser(reader));
            }

            return users;
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM [User] WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString(),
                Email = reader["Email"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                Role = (UserRole)(int)reader["Role"],
                Active = (bool)reader["Active"],
                CreationDate = (DateTime)reader["CreationDate"]
            };
        }
    }

    // Implementación del repositorio de Tarifas
    public class TariffRepository : ITariffRepository
    {
        public Tariff Save(Tariff tariff)
        {
            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (tariff.Id == 0)
                {
                    command.CommandText = @"
                        INSERT INTO Tariff 
                        (Type, BasePrice, AdditionalPrice, Active)
                        VALUES 
                        (@type, @base, @additional, @active);
                        
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    command.Parameters.AddWithValue("@type", (int)tariff.Type);
                    command.Parameters.AddWithValue("@base", tariff.BasePrice);
                    command.Parameters.AddWithValue("@additional", tariff.AdditionalPrice);
                    command.Parameters.AddWithValue("@active", tariff.Active);

                    var id = (int)command.ExecuteScalar();
                    tariff.Id = id;
                }
                else
                {
                    command.CommandText = @"
                        UPDATE Tariff 
                        SET BasePrice = @base, AdditionalPrice = @additional, Active = @active
                        WHERE Id = @id";

                    command.Parameters.AddWithValue("@base", tariff.BasePrice);
                    command.Parameters.AddWithValue("@additional", tariff.AdditionalPrice);
                    command.Parameters.AddWithValue("@active", tariff.Active);
                    command.Parameters.AddWithValue("@id", tariff.Id);

                    command.ExecuteNonQuery();
                }
            }

            return tariff;
        }

        public Tariff GetById(int id)
        {
            const string sql = "SELECT * FROM Tariff WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapTariff(reader);
                }
            }

            return null;
        }

        public Tariff GetByType(TariffType type)
        {
            const string sql = "SELECT * FROM Tariff WHERE Type = @type";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@type", (int)type);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapTariff(reader);
                }
            }

            return null;
        }

        public List<Tariff> GetActive()
        {
            const string sql = "SELECT * FROM Tariff WHERE Active = 1";
            return QueryTariffs(sql);
        }

        public List<Tariff> GetAll()
        {
            const string sql = "SELECT * FROM Tariff";
            return QueryTariffs(sql);
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Tariff WHERE Id = @id";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private List<Tariff> QueryTariffs(string sql)
        {
            var tariffs = new List<Tariff>();

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    tariffs.Add(MapTariff(reader));
            }

            return tariffs;
        }

        private Tariff MapTariff(SqlDataReader reader)
        {
            return new Tariff
            {
                Id = (int)reader["Id"],
                Type = (TariffType)(int)reader["Type"],
                BasePrice = (decimal)reader["BasePrice"],
                AdditionalPrice = (decimal)reader["AdditionalPrice"],
                Active = (bool)reader["Active"]
            };
        }
    }

    // Implementación del repositorio de Reportes
    public class ReportRepository : IReportRepository
    {
        public Report Save(Report report)
        {
            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (report.Id == 0)
                {
                    command.CommandText = @"
                        INSERT INTO Report 
                        (Date, TotalVehicles, TotalMotorcycles, TotalCars, TotalBuses, TotalIncome)
                        VALUES 
                        (@date, @total, @motorcycles, @cars, @buses, @income);
                        
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    command.Parameters.AddWithValue("@date", report.Date);
                    command.Parameters.AddWithValue("@total", report.TotalVehicles);
                    command.Parameters.AddWithValue("@motorcycles", report.TotalMotorcycles);
                    command.Parameters.AddWithValue("@cars", report.TotalCars);
                    command.Parameters.AddWithValue("@buses", report.TotalBuses);
                    command.Parameters.AddWithValue("@income", report.TotalIncome);

                    var id = (int)command.ExecuteScalar();
                    report.Id = id;
                }
                else
                {
                    command.CommandText = @"
                        UPDATE Report 
                        SET TotalVehicles = @total, TotalMotorcycles = @motorcycles, 
                            TotalCars = @cars, TotalBuses = @buses, TotalIncome = @income
                        WHERE Id = @id";

                    command.Parameters.AddWithValue("@total", report.TotalVehicles);
                    command.Parameters.AddWithValue("@motorcycles", report.TotalMotorcycles);
                    command.Parameters.AddWithValue("@cars", report.TotalCars);
                    command.Parameters.AddWithValue("@buses", report.TotalBuses);
                    command.Parameters.AddWithValue("@income", report.TotalIncome);
                    command.Parameters.AddWithValue("@id", report.Id);

                    command.ExecuteNonQuery();
                }
            }

            return report;
        }

        public Report GetByDate(DateTime date)
        {
            const string sql = "SELECT * FROM Report WHERE Date = @date";

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@date", date.Date);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapReport(reader);
                }
            }

            return null;
        }

        public List<Report> GetByRange(DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT * FROM Report 
                WHERE Date BETWEEN @start AND @end
                ORDER BY Date DESC";

            var reports = new List<Report>();

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@start", startDate.Date);
                command.Parameters.AddWithValue("@end", endDate.Date);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        reports.Add(MapReport(reader));
                }
            }

            return reports;
        }

        public List<Report> GetAll()
        {
            const string sql = "SELECT * FROM Report ORDER BY Date DESC";

            var reports = new List<Report>();

            using (var connection = DatabaseConnection.Instance.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    reports.Add(MapReport(reader));
            }

            return reports;
        }

        private Report MapReport(SqlDataReader reader)
        {
            return new Report
            {
                Id = (int)reader["Id"],
                Date = (DateTime)reader["Date"],
                TotalVehicles = (int)reader["TotalVehicles"],
                TotalMotorcycles = (int)reader["TotalMotorcycles"],
                TotalCars = (int)reader["TotalCars"],
                TotalBuses = (int)reader["TotalBuses"],
                TotalIncome = (decimal)reader["TotalIncome"]
            };
        }
    }
}