using EmployeeManagement.Application.Interfaces;
using Grpc.Core;
using Shared.Protos;
using System.Net.NetworkInformation;

namespace EmployeeManagement.GrpcServices
{
    public class EmployeeGrpcService : EmployeeProtoService.EmployeeProtoServiceBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeGrpcService(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public override Task<EmployeeResponse> GetEmployeeById(GetEmployeeRequest request, ServerCallContext context)
        {
            var employee = _employeeService.GetById(request.Id);

            if (employee == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Employee not found"));

            return Task.FromResult(new EmployeeResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Department = employee.Department
            });
        }

        public override async Task GetAllEmployees(GetAllEmployeesRequest request, IServerStreamWriter<EmployeeResponse> responseStream, ServerCallContext context)
        {
            var employees = _employeeService.GetAll();

            foreach (var employee in employees)
            {
                await responseStream.WriteAsync(new EmployeeResponse
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Department = employee.Department
                });
            }
        }

        public override async Task<CreateEmployeesResponse> CreateEmployees(IAsyncStreamReader<CreateEmployeeRequest> requestStream, ServerCallContext context)
        {
            var createdIds = new List<int>();
            int createdCount = 0;

            try
            {
                // Read all employee requests from the client stream
                await foreach (var request in requestStream.ReadAllAsync())
                {
                    var newEmployee = new EmployeeManagement.Domain.Entities.Employee
                    {
                        Name = request.Name,
                        Department = request.Department,
                        Salary = 0 // Default salary, can be modified as needed
                    };

                    var createdEmployee = _employeeService.Create(newEmployee);
                    createdIds.Add(createdEmployee.Id);
                    createdCount++;
                }

                return new CreateEmployeesResponse
                {
                    CreatedCount = createdCount,
                    Message = $"Successfully created {createdCount} employee(s)",
                    CreatedIds = { createdIds }
                };
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Error creating employees: {ex.Message}"));
            }
        }
    }
}
