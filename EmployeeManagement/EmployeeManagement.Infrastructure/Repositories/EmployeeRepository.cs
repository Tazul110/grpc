using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeService
{
    // Initialize with fake data in the constructor
    private readonly List<Employee> _employees;

    public EmployeeRepository()
    {
        _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Alice Johnson", Department = "Engineering", Salary = 85000 },
            new Employee { Id = 2, Name = "Bob Smith", Department = "Marketing", Salary = 60000 },
            new Employee { Id = 3, Name = "Charlie Davis", Department = "HR", Salary = 55000 },
            new Employee { Id = 4, Name = "Diana Prince", Department = "Engineering", Salary = 95000 }
        };
    }

    public IEnumerable<Employee> GetAll() => _employees;

    public Employee? GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Create(Employee employee)
    {
        // Simple ID generation for in-memory
        employee.Id = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;
        _employees.Add(employee);
        return employee;
    }

    public Employee? Update(Employee employee)
    {
        var existing = _employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing == null) return null;

        existing.Name = employee.Name;
        existing.Department = employee.Department;
        existing.Salary = employee.Salary;
        return existing;
    }

    public bool Delete(int id)
    {
        var existing = _employees.FirstOrDefault(e => e.Id == id);
        if (existing == null) return false;
        _employees.Remove(existing);
        return true;
    }
}