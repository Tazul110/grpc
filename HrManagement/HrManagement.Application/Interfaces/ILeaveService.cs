using HrManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HrManagement.Application.Interfaces
{
    public interface ILeaveService
    {
        IEnumerable<Leave> GetAll();
        Leave Apply(Leave leave);
        Leave? Approve(int employeeId, bool isApproved);
        int GetTotalLeavesByEmployeeId(int employeeId);
    }
}
