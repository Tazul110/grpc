using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HrManagement.Domain.Entities
{
    public class Leave
    {
        public int EmployeeId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int Days { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
