using Fitmino.Application.Abstractions.AI;
using Fitmino.Infrastructure.Ai;
using Fitmino.Infrastructure.Ai.Agent;
using Fitmino.Infrastructure.Ai.Agent.Tools;
using Fitmino.Infrastructure.Ai.GptLuna;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fitmino.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastrucure(
        this IServiceCollection services,
        IConfiguration config,
        AiEnum aiEnum
    )
    {
        switch (aiEnum)
        {
            case AiEnum.GptLuna:
                services.AddAiProvider<GptLunaOptions, GptLunaCoachService>(options =>
                    config.GetSection("GptLuna").Bind(options)
                );
                break;

            default:
                throw new InvalidOperationException("Invalid AI service.");
        }

        #region AGENT TOOLS
        services.AddSingleton<PendingActionStore>();
        services.AddSingleton<GeneratedPlanStore>();
        services.AddScoped<AgentToolRegistry>();
        services.AddScoped<IAgentTool, GetProfileTool>();
        services.AddScoped<IAgentTool, GetRecentLogsTool>();
        services.AddScoped<IAgentTool, GetProgressSummaryTool>();
        services.AddScoped<IAgentTool, GetSavedPlansTool>();
        services.AddScoped<IAgentTool, GenerateWorkoutPlanTool>();
        services.AddScoped<IAgentTool, SavePlanTool>();
        services.AddScoped<IAgentTool, LogDailyEntryTool>();
        services.AddScoped<IAgentTool, UpdateDailyLogTool>();
        services.AddScoped<IAgentTool, UpdateProfileSettingsTool>();
        #endregion


        return services;
    }

    private static IServiceCollection AddAiProvider<TOptions, TService>(
        this IServiceCollection services,
        Action<TOptions> configure
    )
        where TOptions : class, IAiOptions
        where TService : class, IAiCoachService
    {
        var options = Activator.CreateInstance<TOptions>();
        configure(options);

        services.AddSingleton(options);

        services.AddHttpClient<IAiCoachService, TService>(client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}
