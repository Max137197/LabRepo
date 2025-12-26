namespace Entities
{
    public class Feed
    {
        public int Id { get; set; }
        public string FeedType { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
        public string Name { get; set; } = string.Empty;     // Убедитесь, что имя свойства совпадает с БД
        public string Description { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
    }
}
