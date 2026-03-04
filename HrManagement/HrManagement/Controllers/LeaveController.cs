using HrManagement.Application.Interfaces;
using HrManagement.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HrManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly IEmployeeGrpcClient _employeeClient;

        public LeaveController(ILeaveService leaveService, IEmployeeGrpcClient employeeClient)
        {
            _leaveService = leaveService;
            _employeeClient = employeeClient;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_leaveService.GetAll());

        [HttpPost]
        public IActionResult Apply(Leave leave) => Ok(_leaveService.Apply(leave));

        [HttpPut("{employeeId}/approve")]
        public IActionResult Approve(int employeeId, [FromQuery] bool isApproved)
        {
            var leave = _leaveService.Approve(employeeId, isApproved);
            return leave == null ? NotFound() : Ok(leave);
        }

        

        [HttpGet("leavebyid/{id}")]
        public async Task<IActionResult> leavebyidAsync(int id)
        {
            var leaveCount = _leaveService.GetTotalLeavesByEmployeeId(id);

            return Ok(new
            {
                leaveCount = leaveCount
            });
        }

        [HttpGet("test-employee/{id}")]
        public async Task<IActionResult> TestGrpc(int id)
        {
            var name = await _employeeClient.GetEmployeeNameAsync(id);

            return Ok(new
            {
                EmployeeId = id,
                EmployeeName = name,
                Message = "Data fetched via gRPC from EmployeeManagement Service!"
            });
        }

        [HttpGet("all-employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var employees = await _employeeClient.GetAllEmployeesAsync();

                return Ok(new
                {
                    Success = true,
                    EmployeeCount = employees.Count,
                    Employees = employees,
                    Message = "All employees fetched via gRPC from EmployeeManagement Service!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "Error fetching employees from gRPC service",
                    Error = ex.Message
                });
            }
        }

        [HttpPost("create-employees-bulk")]
        public async Task<IActionResult> CreateEmployeesBulk([FromBody] List<EmployeeDto> employees)
        {
            try
            {
                if (employees == null || employees.Count == 0)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "No employees provided"
                    });
                }

                var result = await _employeeClient.CreateEmployeesAsync(employees);

                return Ok(new
                {
                    Success = true,
                    CreatedCount = result.CreatedCount,
                    Message = result.Message,
                    CreatedIds = result.CreatedIds
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "Error creating employees via gRPC client streaming",
                    Error = ex.Message
                });
            }
        }
    }
}
