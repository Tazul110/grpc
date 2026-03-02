using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.ExternalServices;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ILeaveGrpcClient _leaveGrpcClient;

    public EmployeeController(IEmployeeService employeeService, ILeaveGrpcClient leaveGrpcClient)
    {
        _employeeService = employeeService;
        _leaveGrpcClient = leaveGrpcClient;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_employeeService.GetAll());

    [HttpGet("[action]/{id}")]
    public IActionResult GetById(int id)
    {
        var emp = _employeeService.GetById(id);
        return emp == null ? NotFound() : Ok(emp);
    }

    [HttpPost]
    public IActionResult Create(Employee emp) => Ok(_employeeService.Create(emp));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Employee emp)
    {
        if (id != emp.Id) return BadRequest();
        var updated = _employeeService.Update(emp);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _employeeService.Delete(id);
        return deleted ? Ok() : NotFound();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = _employeeService.GetById(id);
        if (employee == null) return NotFound();

        // gRPC call to HrManagement
        var leaveCount = await _leaveGrpcClient.GetLeaveCountAsync(id);

        return Ok(new
        {
            employee.Name,
            TotalLeavesTaken = leaveCount
        });
    }
}
