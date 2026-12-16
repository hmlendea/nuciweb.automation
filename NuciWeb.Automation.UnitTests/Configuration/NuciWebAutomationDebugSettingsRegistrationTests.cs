using System;
using System.Collections.Generic;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NUnit.Framework;

using NuciWeb.Automation.Configuration;

namespace NuciWeb.Automation.UnitTests.Configuration
{
    [TestFixture]
    public sealed class NuciWebAutomationDebugSettingsRegistrationTests
    {
        [Test]
        public void GivenAConfigurationSection_WhenRegistered_ThenTheSettingsAreBound()
        {
            IConfiguration configuration = BuildConfiguration(new Dictionary<string, string>
            {
                ["debugSettings:CrashScreenshotFileName"] = "crash.png",
                ["debugSettings:CrashPageFileName"] = "crash.html",
                ["debugSettings:IsDebugMode"] = "true"
            });

            NuciWebAutomationDebugSettings settings = BuildProvider(configuration).GetRequiredService<NuciWebAutomationDebugSettings>();

            Assert.Multiple(() =>
            {
                Assert.That(settings.CrashScreenshotFileName, Is.EqualTo("crash.png"));
                Assert.That(settings.CrashPageFileName, Is.EqualTo("crash.html"));
                Assert.That(settings.IsDebugMode, Is.True);
            });
        }

        [Test]
        public void GivenAnEmptySection_WhenRegistered_ThenTheDocumentedDefaultsAreApplied()
        {
            NuciWebAutomationDebugSettings settings = BuildProvider(BuildConfiguration(new Dictionary<string, string>()))
                .GetRequiredService<NuciWebAutomationDebugSettings>();

            Assert.Multiple(() =>
            {
                Assert.That(settings.IsDebugMode, Is.False);
                Assert.That(settings.IsHeadless, Is.True);
                Assert.That(settings.CrashScreenshotFileName, Is.Empty);
                Assert.That(settings.CrashPageFileName, Is.Empty);
            });
        }

        [Test]
        public void GivenAConfiguredSection_WhenRegistered_ThenTheResolvedInstanceMatchesTheOptionsSnapshot()
        {
            IConfiguration configuration = BuildConfiguration(new Dictionary<string, string>
            {
                ["debugSettings:IsDebugMode"] = "true"
            });

            ServiceProvider provider = BuildProvider(configuration);
            NuciWebAutomationDebugSettings settings = provider.GetRequiredService<NuciWebAutomationDebugSettings>();
            NuciWebAutomationDebugSettings options = provider.GetRequiredService<IOptions<NuciWebAutomationDebugSettings>>().Value;

            Assert.That(ReferenceEquals(settings, options), Is.True);
        }

        [Test]
        public void GivenTheSettingsRegistration_WhenResolvedRepeatedly_ThenTheSameInstanceIsReturned()
        {
            ServiceProvider provider = BuildProvider(BuildConfiguration(new Dictionary<string, string>()));

            NuciWebAutomationDebugSettings first = provider.GetRequiredService<NuciWebAutomationDebugSettings>();
            NuciWebAutomationDebugSettings second = provider.GetRequiredService<NuciWebAutomationDebugSettings>();

            Assert.That(ReferenceEquals(first, second), Is.True);
        }

        [Test]
        public void GivenTheSettingsRegistration_WhenChained_ThenTheSameCollectionIsReturned()
        {
            ServiceCollection services = new();

            IServiceCollection returned = services.AddNuciWebAutomationDebugSettings(
                BuildConfiguration(new Dictionary<string, string>()));

            Assert.That(ReferenceEquals(services, returned), Is.True);
        }

        private static IConfiguration BuildConfiguration(IDictionary<string, string> values)
        {
            Dictionary<string, string?> nullableValues = new(values.Count, StringComparer.Ordinal);

            foreach (KeyValuePair<string, string> value in values)
            {
                nullableValues[value.Key] = value.Value;
            }

            return new ConfigurationBuilder()
                .AddInMemoryCollection(nullableValues)
                .Build();
        }

        private static ServiceProvider BuildProvider(IConfiguration configuration)
            => new ServiceCollection()
                .AddNuciWebAutomationDebugSettings(configuration)
                .BuildServiceProvider();
    }
}
