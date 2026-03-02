using Grpc.Core;
using HrManagement.Application.Interfaces;
using Shared.Protos;

namespace HrManagement.GrpcServices
{
    public class LeaveGrpcService : LeaveProtoService.LeaveProtoServiceBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveGrpcService(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public override Task<LeaveResponse> GetLeaveCountByEmployeeId(LeaveRequest request, ServerCallContext context)
        {
            var count = _leaveService.GetTotalLeavesByEmployeeId(request.EmployeeId);

            return Task.FromResult(new LeaveResponse
            {
                TotalLeaves = count
            });
        }
    }
}
