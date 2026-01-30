using HospitalFlowManagementSystem.Infra.IoC;
using HospitalFlowManagementSystem.ReceptionService.Api.Extensions;
using HospitalFlowManagementSystem.ReceptionService.Data.Context;
using HospitalFlowManagementSystem.Transfer.Domain.EventHandlers;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ReceptionServiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReceptionServiceDbConnection")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Program).Assembly));
builder.RegisterServices();
builder.Services.AddHttpClient<TransferEventHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
