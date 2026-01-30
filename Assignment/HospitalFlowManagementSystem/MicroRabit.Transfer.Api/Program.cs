using HospitalFlowManagementSystem.ReceptionService.Api.Extensions;
using HospitalFlowManagementSystem.Domain.Core.Bus;
using HospitalFlowManagementSystem.Transfer.Data.Context;
using HospitalFlowManagementSystem.Transfer.Domain.EventHandlers;
using HospitalFlowManagementSystem.Transfer.Domain.Events;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TransferDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("TransferDbConnection")));


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Program).Assembly));
//builder.Services.AddHttpClient<TransferEventHandler>();
builder.Services.AddHttpClient<TransferEventHandler>();

builder.RegisterServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

ConfigureEventBus(app);

app.Run();



//This method configures the event bus in the application to ensure that when a
//TransferCreatedEvent is published, the TransferEventHandler will be the one to handle it.

static void ConfigureEventBus(WebApplication app)
{
	var eventBus = app.Services.GetRequiredService<IEventBus>();
	eventBus.Subscribe<TransferCreatedEvent, TransferEventHandler>();
}