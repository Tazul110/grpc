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
    }
}
