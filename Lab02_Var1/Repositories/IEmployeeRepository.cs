using Entities;

namespace Repositories
{
    internal interface IEmployeeRepository
    {
        void CreateEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);
        Employee ReadEmployeeById(int id);
        IEnumerable<Employee> ReadEmployees();
    }
}
