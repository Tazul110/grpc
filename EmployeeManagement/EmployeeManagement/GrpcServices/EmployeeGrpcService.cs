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
    }
}
