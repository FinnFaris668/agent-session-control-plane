using SessionPlane.Application.Abstractions;
using SessionPlane.Infrastructure.AzureAi;
using SessionPlane.Infrastructure.Options;
using SessionPlane.Infrastructure.Payments;
using SessionPlane.Infrastructure.Workday;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SessionPlane.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<WorkdayOptions>(configuration.GetSection(WorkdayOptions.SectionName));
        services.Configure<AzureAiOptions>(configuration.GetSection(AzureAiOptions.SectionName));
        services.Configure<PaymentsOptions>(configuration.GetSection(PaymentsOptions.SectionName));

        services.AddSingleton<IWorkdayClient, MockWorkdayClient>();
        services.AddSingleton<IAzureAiClient, LocalAzureAiClient>();
        services.AddSingleton<IPaymentGateway>(sp =>
                {
                    var opts = configuration.GetSection(PaymentsOptions.SectionName).Get<PaymentsOptions>() ?? new PaymentsOptions();
                    if (string.Equals(opts.Mode, "StripeTest", StringComparison.OrdinalIgnoreCase))
                    {
                        return new StripeTestPaymentGateway(Microsoft.Extensions.Options.Options.Create(opts));
                    }
                    return new MockPaymentGateway();
                });

services.AddSingleton<SessionPlane.Infrastructure.Sessions.SessionManager>();
        return services;
    }
}
