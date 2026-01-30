using HospitalFlowManagementSystem.Infra.IoC;

namespace HospitalFlowManagementSystem.ReceptionService.Api.Extensions
{
    public static class Extensions
    {
        public static void RegisterServices(this IHostApplicationBuilder builder)
        {
            DependencyContainer.RegisterServices(builder.Services);
        }
    }
}
