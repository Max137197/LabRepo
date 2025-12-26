namespace Entities
{
    public class Animal
    {
        public int Id { get; set; }
        public string AnimalSpecies { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
        public string AnimalNickName { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
        public int Age { get; set; }
        public double Weight { get; set; }
    }
}
