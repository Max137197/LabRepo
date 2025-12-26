using Dapper;
using System.Data;
using Microsoft.Extensions.Logging;
using Entities;
using Repositories;
using Newtonsoft.Json;
using Npgsql; // Заменено на Npgsql

namespace Implementations
{
    internal class AnimalRepository : IAnimalRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<AnimalRepository> _logger;

        public AnimalRepository(IConnectionString connectionString, ILogger<AnimalRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateAnimal(Animal animal)
        {
            _logger.LogInformation("Добавление объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(animal));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryInsert = @"
                    INSERT INTO Animals (AnimalSpecies, AnimalNickName, Age, Weight)
                    VALUES (@AnimalSpecies, @AnimalNickName, @Age, @Weight)";
                connection.Execute(queryInsert, animal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении объекта");
                throw;
            }
        }

        public void UpdateAnimal(Animal animal)
        {
            _logger.LogInformation("Редактирование объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(animal));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryUpdate = @"
                    UPDATE Animals
                    SET
                        AnimalSpecies=@AnimalSpecies,
                        AnimalNickName=@AnimalNickName,
                        Age=@Age,
                        Weight=@Weight
                    WHERE Id=@Id";
                connection.Execute(queryUpdate, animal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при редактировании объекта");
                throw;
            }
        }

        public void DeleteAnimal(int id)
        {
            _logger.LogInformation("Удаление объекта");
            _logger.LogDebug("Объект: {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryDelete = @"
                    DELETE FROM Animals
                    WHERE Id=@id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении объекта");
                throw;
            }
        }

        public Animal ReadAnimalById(int id)
        {
            _logger.LogInformation("Получение объекта по идентификатору");
            _logger.LogDebug("Объект: {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = @"
                    SELECT * FROM Animals
                    WHERE Id=@id";
                var animal = connection.QueryFirst<Animal>(querySelect, new { id });
                _logger.LogDebug("Найденный объект: {json}", JsonConvert.SerializeObject(animal));
                return animal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске объекта");
                throw;
            }
        }

        public IEnumerable<Animal> ReadAnimals()
        {
            _logger.LogInformation("Получение всех объектов");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = "SELECT * FROM Animals";
                var animals = connection.Query<Animal>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(animals));
                return animals;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении объектов");
                throw;
            }
        }
    }
}
