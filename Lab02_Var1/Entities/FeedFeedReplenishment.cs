namespace Entities
{
    // Класс для связи многие-ко-многим между FeedReplenishment и Feed
    public class FeedFeedReplenishment
    {
        public int FeedReplenishmentId { get; set; }
        public int FeedId { get; set; }
        public int Count { get; set; } // Убедитесь, что имя свойства совпадает с БД
    }
}
