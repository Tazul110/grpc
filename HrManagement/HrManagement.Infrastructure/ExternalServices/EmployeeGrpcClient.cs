using Grpc.Net.Client;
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
}