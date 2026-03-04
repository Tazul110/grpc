using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HrManagement.Application.Interfaces
{
    public interface IEmployeeGrpcClient
    {
        Task<string> GetEmployeeNameAsync(int employeeId);
        Task<List<EmployeeDto>> GetAllEmployeesAsync();
        Task<CreateEmployeesResultDto> CreateEmployeesAsync(List<EmployeeDto> employees);
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
    }

    public class CreateEmployeesResultDto
    {
        public int CreatedCount { get; set; }
        public string Message { get; set; }
        public List<int> CreatedIds { get; set; } = new();
    }
}
