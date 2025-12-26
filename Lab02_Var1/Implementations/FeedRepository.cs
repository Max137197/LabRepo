using Dapper;
using System.Data;
using Microsoft.Extensions.Logging;
using Entities;
using Repositories;
using Newtonsoft.Json;
using Npgsql; // Заменено на Npgsql

namespace Implementations
{
    internal class FeedRepository : IFeedRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<FeedRepository> _logger;

        public FeedRepository(IConnectionString connectionString, ILogger<FeedRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateFeed(Feed feed)
        {
            _logger.LogInformation("Добавление объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(feed));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryInsert = @"
                    INSERT INTO Feeds (FeedType, Name, Description)
                    VALUES (@FeedType, @Name, @Description)";
                connection.Execute(queryInsert, feed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении объекта");
                throw;
            }
        }

        public void UpdateFeed(Feed feed)
        {
            _logger.LogInformation("Редактирование объекта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(feed));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryUpdate = @"
                    UPDATE Feeds
                    SET
                        FeedType=@FeedType,
                        Name=@Name,
                        Description=@Description
                    WHERE Id=@Id";
                connection.Execute(queryUpdate, feed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при редактировании объекта");
                throw;
            }
        }

        public void DeleteFeed(int id)
        {
            _logger.LogInformation("Удаление объекта");
            _logger.LogDebug("Объект: {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var queryDelete = @"
                    DELETE FROM Feeds
                    WHERE Id=@id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении объекта");
                throw;
            }
        }

        public Feed ReadFeedById(int id)
        {
            _logger.LogInformation("Получение объекта по идентификатору");
            _logger.LogDebug("Объект: {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = @"
                    SELECT * FROM Feeds
                    WHERE Id=@id";
                var feed = connection.QueryFirst<Feed>(querySelect, new { id });
                _logger.LogDebug("Найденный объект: {json}", JsonConvert.SerializeObject(feed));
                return feed;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске объекта");
                throw;
            }
        }

        public IEnumerable<Feed> ReadFeeds()
        {
            _logger.LogInformation("Получение всех объектов");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionStringValue); // Заменено на NpgsqlConnection
                var querySelect = "SELECT * FROM Feeds";
                var feeds = connection.Query<Feed>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(feeds));
                return feeds;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении объектов");
                throw;
            }
        }
    }
}
