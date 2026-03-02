using HrManagement.Application.Interfaces;
using HrManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HrManagement.Infrastructure.Repositories
{
    public class LeaveRepository : ILeaveService
    {
        private readonly List<Leave> _leaves = new();

        public LeaveRepository()
        {
            _leaves.Add(new Leave { EmployeeId = 1, Reason = "Sick Leave", Days = 2, Status = "Approved" });
            _leaves.Add(new Leave { EmployeeId = 1, Reason = "Vacation", Days = 5, Status = "Approved" });
            _leaves.Add(new Leave { EmployeeId = 2, Reason = "Personal", Days = 1, Status = "Pending" });
            _leaves.Add(new Leave { EmployeeId = 3, Reason = "Emergency", Days = 3, Status = "Rejected" });
        }

        public IEnumerable<Leave> GetAll() => _leaves;

        public Leave Apply(Leave leave)
        {
            _leaves.Add(leave);
            return leave;
        }

        public Leave? Approve(int employeeId, bool isApproved)
        {
            var leave = _leaves.FirstOrDefault(l => l.EmployeeId == employeeId && l.Status == "Pending");
            if (leave == null) return null;

            leave.Status = isApproved ? "Approved" : "Rejected";
            return leave;
        }

        public int GetTotalLeavesByEmployeeId(int employeeId)
        {
            var totalCount = _leaves.Count;

            var filteredData = _leaves.Where(l => l.EmployeeId == employeeId).ToList();

            return filteredData.Sum(l => l.Days);

        }
    }
}
