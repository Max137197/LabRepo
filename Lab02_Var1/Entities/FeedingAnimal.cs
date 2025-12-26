namespace Entities
{
    public class FeedingAnimal
    {
        public int Id { get; set; }
        public int FeedId { get; set; } // Убедитесь, что имя свойства совпадает с БД
        public int EmployeeId { get; set; } // Убедитесь, что имя свойства совпадает с БД
        public int AnimalId { get; set; } // Убедитесь, что имя свойства совпадает с БД
        public DateTime FeedingDate { get; set; } // Убедитесь, что имя свойства совпадает с БД
        public double Ration { get; set; } // Убедитесь, что имя свойства совпадает с БД
    }
}
