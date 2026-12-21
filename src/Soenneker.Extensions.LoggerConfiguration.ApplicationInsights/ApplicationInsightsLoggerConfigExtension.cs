using System;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Soenneker.Extensions.Configuration.Logging;

namespace Soenneker.Extensions.LoggerConfiguration.ApplicationInsights;

/// <summary>
/// Serilog LoggerConfiguration extension methods related to Application Insights
/// </summary>
public static class ApplicationInsightsLoggerConfigExtension
{
    /// <summary>
    /// Adds the Application Insights sink when enabled in configuration.
    /// </summary>
    public static void AddApplicationInsightsLogging(this Serilog.LoggerConfiguration loggerConfiguration,
        IServiceProvider services, IConfiguration config)
    {
        const string key = "Azure:AppInsights:Enable";
        string? setting = config[key];
        if (setting is null)
            return;

        if (!bool.TryParse(setting, out bool enabled))
            enabled = config.GetValue<bool>(key);

        if (!enabled)
            return;

        LogEventLevel logEventLevel = config.GetLogEventLevel();

        loggerConfiguration.WriteTo.ApplicationInsights(
            services.GetRequiredService<TelemetryConfiguration>(),
            TelemetryConverter.Traces, logEventLevel);
    }
}
