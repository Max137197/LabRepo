namespace Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
        public string LastName { get; set; } = string.Empty;   // Убедитесь, что имя свойства совпадает с БД
        public string EmployeePost { get; set; } = string.Empty; // Убедитесь, что имя свойства совпадает с БД
    }
}
