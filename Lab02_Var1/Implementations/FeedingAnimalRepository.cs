using Dapper;
using System.Data;
using Microsoft.Extensions.Logging;
using Entities;
using Repositories;
using Newtonsoft.Json;
using Npgsql; // Заменено на Npgsql

namespace Implementations
{
    internal class FeedingAnimalRepository : IFeedingAnimalRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<FeedingAnimalRepository> _logger;

        public FeedingAnimalRepository(IConnectionString connectionString, ILogger<FeedingAnimalRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateFeedingAnimal(FeedingAnimal feedingAnimal)
        {
            _logger.LogInformation("Добавление объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(feedingAnimal));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryInsert = @"
                    INSERT INTO FeedingAnimals (FeedId, EmployeeId, AnimalId, FeedingDate, Ration)
                    VALUES (@FeedId, @EmployeeId, @AnimalId, @FeedingDate, @Ration)";
                connection.Execute(queryInsert, feedingAnimal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении объекта");
                throw;
            }
        }

        public IEnumerable<FeedingAnimal> ReadFeedingAnimals(DateTime? dateForm = null, DateTime? dateTo = null, int? feedId = null, int? employeeId = null, int? animalId = null)
        {
            _logger.LogInformation("Получение всех объектов");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = "SELECT * FROM FeedingAnimals";
                var feedingAnimals = connection.Query<FeedingAnimal>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(feedingAnimals));
                return feedingAnimals;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении объектов");
                throw;
            }
        }
    }
}
