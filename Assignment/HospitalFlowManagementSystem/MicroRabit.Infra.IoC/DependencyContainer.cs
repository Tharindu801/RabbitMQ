using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Bus;
using HospitalFlowManagementSystem.Infra.Bus;
using HospitalFlowManagementSystem.ReceptionService.Application.Interfaces;
using HospitalFlowManagementSystem.ReceptionService.Application.Services;
using HospitalFlowManagementSystem.ReceptionService.Data.Context;
using HospitalFlowManagementSystem.ReceptionService.Data.Repository;
using HospitalFlowManagementSystem.ReceptionService.Domain.CommandHandlers;
using HospitalFlowManagementSystem.ReceptionService.Domain.Commands;
using HospitalFlowManagementSystem.ReceptionService.Domain.Interfaces;
using HospitalFlowManagementSystem.Transfer.Application.Interfaces;
using HospitalFlowManagementSystem.Transfer.Application.Services;
using HospitalFlowManagementSystem.Transfer.Data.Context;
using HospitalFlowManagementSystem.Transfer.Data.Repository;
using HospitalFlowManagementSystem.Transfer.Domain.EventHandlers;
using HospitalFlowManagementSystem.Transfer.Domain.Events;
using HospitalFlowManagementSystem.Transfer.Domain.Interfaces;

using MediatR;


using Microsoft.Extensions.DependencyInjection;

namespace HospitalFlowManagementSystem.Infra.IoC
{
    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            // Domain Bus
            services.AddSingleton<IEventBus, RabbitMQBus>(sp =>
            {
                var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
                return new RabbitMQBus(sp.GetService<IMediator>(), scopeFactory);
            });


            //Subscriptions
            services.AddTransient<TransferEventHandler>();

            //  Domain Event
            // The TransferEventHandler as a handler for TransferCreatedEvent,
            // ensuring a new instance is created each time the event is published.
            services.AddTransient<IEventHandler<TransferCreatedEvent>, TransferEventHandler>();

            //Domain ReceptionService Commands
            // Defines a handler for a request
            services.AddTransient<IRequestHandler<CreateTransferCommand,bool>, TransferCommandHandler>();

            // Application Services
            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<ITransferService, TransferService>();

            // Data
            services.AddTransient<IAccountRepository, AccountRepository>();
            services.AddTransient<ITransferRepository, TransferRepository>();
            services.AddTransient<ReceptionServiceDbContext>();
            services.AddTransient<TransferDbContext>();
        }
    }
}
