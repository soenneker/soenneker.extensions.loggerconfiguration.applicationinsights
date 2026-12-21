using System;
using Microsoft.Extensions.Configuration;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.LoggerConfiguration.ApplicationInsights.Tests;

public class ApplicationInsightsLoggerConfigExtensionTests : UnitTest
{
    [Test]
    public void MissingAndDisabledFlagsSkipRegistration()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        ApplicationInsightsLoggerConfigExtension.AddApplicationInsightsLogging(null!, null!, config);
        config["Azure:AppInsights:Enable"] = " false ";
        ApplicationInsightsLoggerConfigExtension.AddApplicationInsightsLogging(null!, null!, config);
    }

    [Test]
    public void InvalidFlagRetainsConfigurationError()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["Azure:AppInsights:Enable"] = "invalid";
        Assert.Throws<InvalidOperationException>(() => ApplicationInsightsLoggerConfigExtension.AddApplicationInsightsLogging(null!, null!, config));
    }
}
