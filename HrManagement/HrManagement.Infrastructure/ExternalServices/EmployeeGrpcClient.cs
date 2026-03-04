using Grpc.Net.Client;
using Grpc.Core;
using HrManagement.Application.Interfaces;
using Shared.Protos;

namespace HrManagement.Infrastructure.ExternalServices;

public class EmployeeGrpcClient : IEmployeeGrpcClient
{
    private readonly EmployeeProtoService.EmployeeProtoServiceClient _client;

    public EmployeeGrpcClient()
    {
        var channel = GrpcChannel.ForAddress("https://localhost:7099");
        _client = new EmployeeProtoService.EmployeeProtoServiceClient(channel);
    }

    public async Task<string> GetEmployeeNameAsync(int employeeId)
    {
        try
        {
            var response = await _client.GetEmployeeByIdAsync(new GetEmployeeRequest { Id = employeeId });
            return response.Name;
        }
        catch
        {
            return "Unknown Employee";
        }
    }

    public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
    {
        try
        {
            var employees = new List<EmployeeDto>();
            var call = _client.GetAllEmployees(new GetAllEmployeesRequest());

            while (await call.ResponseStream.MoveNext())
            {
                var employee = call.ResponseStream.Current;
                employees.Add(new EmployeeDto
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Department = employee.Department
                });
            }

            return employees;
        }
        catch
        {
            return new List<EmployeeDto>();
        }
    }

    public async Task<CreateEmployeesResultDto> CreateEmployeesAsync(List<EmployeeDto> employees)
    {
        try
        {
            var call = _client.CreateEmployees();

            // Send all employees to the server via client streaming
            foreach (var employee in employees)
            {
                await call.RequestStream.WriteAsync(new CreateEmployeeRequest
                {
                    Name = employee.Name,
                    Department = employee.Department
                });
            }

            // Signal completion of streaming
            await call.RequestStream.CompleteAsync();

            // Get the response
            var response = await call;

            return new CreateEmployeesResultDto
            {
                CreatedCount = response.CreatedCount,
                Message = response.Message,
                CreatedIds = response.CreatedIds.ToList()
            };
        }
        catch (Exception ex)
        {
            return new CreateEmployeesResultDto
            {
                CreatedCount = 0,
                Message = $"Error creating employees: {ex.Message}",
                CreatedIds = new List<int>()
            };
        }
    }
}