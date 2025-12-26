using System.Data;
using Microsoft.Extensions.Logging;
using Entities;
using Repositories;
using Newtonsoft.Json;
using Npgsql; // Заменено на Npgsql
using Dapper; // Добавлено для использования QueryFirst и Execute

namespace Implementations
{
    internal class FeedReplenishmentRepository : IFeedReplenishmentRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<FeedReplenishmentRepository> _logger;

        public FeedReplenishmentRepository(IConnectionString connectionString, ILogger<FeedReplenishmentRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateFeedReplenishment(FeedReplenishment feedReplenishment)
        {
            _logger.LogInformation("Добавление объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(feedReplenishment));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                connection.Open();
                using var transaction = connection.BeginTransaction();
                var queryInsert = @"
                    INSERT INTO FeedReplenishments (EmployeeId, DateReceipt)
                    VALUES (@EmployeeId, @DateReceipt)
                    RETURNING Id"; // Изменено для PostgreSQL
                var feedReplenishmentId = connection.QueryFirst<int>(queryInsert, feedReplenishment, transaction);

                var querySubInsert = @"
                    INSERT INTO FeedFeedReplenishments (FeedReplenishmentId, FeedId, Count)
                    VALUES (@FeedReplenishmentId, @FeedId, @Count)";

                foreach (var elem in feedReplenishment.FeedFeedReplenishments)
                {
                    connection.Execute(querySubInsert, new { FeedReplenishmentId = feedReplenishmentId, elem.FeedId, elem.Count }, transaction);
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении объекта");
                throw;
            }
        }

        public void DeleteFeedReplenishment(int id)
        {
            _logger.LogInformation("Удаление объекта");
            _logger.LogDebug("Объект: {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryDelete = @"
                    DELETE FROM FeedReplenishments
                    WHERE Id=@id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении объекта");
                throw;
            }
        }

        public IEnumerable<FeedReplenishment> ReadFeedReplenishment(DateTime? dateForm = null, DateTime? dateTo = null, int? feedId = null, int? employeeId = null)
        {
            _logger.LogInformation("Получение всех объектов");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = @"SELECT * FROM FeedReplenishments";
                var feedReplenishments = connection.Query<FeedReplenishment>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(feedReplenishments));
                return feedReplenishments;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении объектов");
                throw;
            }
        }
    }
}
