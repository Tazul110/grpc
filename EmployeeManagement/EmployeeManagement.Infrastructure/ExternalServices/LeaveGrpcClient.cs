using EmployeeManagement.Application.Interfaces;
using Grpc.Net.Client;
using Shared.Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.ExternalServices;

public class LeaveGrpcClient : ILeaveGrpcClient
{
    private readonly LeaveProtoService.LeaveProtoServiceClient _client;

    public LeaveGrpcClient()
    {
        var channel = GrpcChannel.ForAddress("https://localhost:7020");
        _client = new LeaveProtoService.LeaveProtoServiceClient(channel);
    }

    public async Task<int> GetLeaveCountAsync(int employeeId)
    {
        try
        {
            var response = await _client.GetLeaveCountByEmployeeIdAsync(new LeaveRequest
            {
                EmployeeId = employeeId
            });

            return response.TotalLeaves;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"gRPC Error: {ex.Message}");
            return 0;
        }
    }
}
