using MicroRabbit.Banking.Api.Extensions;
using MicroRabbit.Domain.Core.Bus;
using MicroRabbit.Transfer.Data.Context;
using MicroRabbit.Transfer.Domain.EventHandlers;
using MicroRabbit.Transfer.Domain.Events;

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


static void ConfigureEventBus(WebApplication app)
{
	var eventBus = app.Services.GetRequiredService<IEventBus>();
	eventBus.Subscribe<TransferCreatedEvent, TransferEventHandler>();
}