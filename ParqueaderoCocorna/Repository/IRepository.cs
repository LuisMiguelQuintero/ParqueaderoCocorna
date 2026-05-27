using System;
using System.Collections.Generic;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Repository
{
    // Interfaz para operaciones con Registros
    public interface IRegistryRepository
    {
        Registry Save(Registry registry);
        Registry GetById(int id);
        Registry FindByActivePlate(string plate);
        List<Registry> GetActive();
        List<Registry> GetByDate(DateTime date);
        List<Registry> GetFinishedByDate(DateTime date);
        List<Registry> GetAll();
        List<Registry> GetByExitDate(DateTime date);
        bool Delete(int id);
    }

    // Interfaz para operaciones con Usuarios
    public interface IUserRepository
    {
        User Save(User user);
        User GetById(int id);
        User GetByEmail(string email);
        List<User> GetAll();
        bool Delete(int id);
    }

    // Interfaz para operaciones con Tarifas
    public interface ITariffRepository
    {
        Tariff Save(Tariff tariff);
        Tariff GetById(int id);
        Tariff GetByType(TariffType type);
        List<Tariff> GetActive();
        List<Tariff> GetAll();
        bool Delete(int id);
    }

    // Interfaz para operaciones con Reportes
    public interface IReportRepository
    {
        Report Save(Report report);
        Report GetByDate(DateTime date);
        List<Report> GetByRange(DateTime startDate, DateTime endDate);
        List<Report> GetAll();
    }
}