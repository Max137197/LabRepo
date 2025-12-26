using System.Collections.Generic; // Для List<FeedFeedReplenishment>

namespace Entities
{
    public class FeedReplenishment
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; } // Убедитесь, что имя свойства совпадает с БД
        public DateTime DateReceipt { get; set; } // Убедитесь, что имя свойства совпадает с БД

        // Связь многие-ко-многим: Пополнение корма -> FeedFeedReplenishments -> Корм
        public List<FeedFeedReplenishment> FeedFeedReplenishments { get; set; } = new List<FeedFeedReplenishment>();
    }
}
