using HrManagement.Application.Interfaces;
using HrManagement.Infrastructure.ExternalServices;
using HrManagement.Infrastructure.Repositories;
using HrManagement.GrpcServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.AddSingleton<ILeaveService, LeaveRepository>();
builder.Services.AddScoped<IEmployeeGrpcClient, EmployeeGrpcClient>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGrpcService<LeaveGrpcService>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();