using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeService
{
    IEnumerable<Employee> GetAll();
    Employee? GetById(int id);
    Employee Create(Employee employee);
    Employee? Update(Employee employee);
    bool Delete(int id);
}
