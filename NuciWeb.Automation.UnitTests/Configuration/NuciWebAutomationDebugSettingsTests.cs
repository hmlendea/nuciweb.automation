using NUnit.Framework;

using NuciWeb.Automation.Configuration;

namespace NuciWeb.Automation.UnitTests.Configuration
{
    [TestFixture]
    public sealed class NuciWebAutomationDebugSettingsTests
    {
        [Test]
        public void GivenDefaultConstructor_WhenCreatingInstance_ThenDebugModeAndCapturesAreDisabled()
        {
            NuciWebAutomationDebugSettings settings = new();

            Assert.Multiple(() =>
            {
                Assert.That(settings.IsDebugMode, Is.False);
                Assert.That(settings.CrashScreenshotFileName, Is.Empty);
                Assert.That(settings.CrashPageFileName, Is.Empty);
            });
        }

        [Test]
        public void GivenDefaultConstructor_WhenAccessingSectionName_ThenTheCamelCaseNameIsReturned()
            => Assert.That(NuciWebAutomationDebugSettings.SectionName, Is.EqualTo("debugSettings"));

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void GivenADebugModeValue_WhenCheckingWhetherExecutionIsHeadless_ThenTheInverseValueIsReturned(
            bool isDebugMode,
            bool expectedIsHeadless)
        {
            NuciWebAutomationDebugSettings settings = new() { IsDebugMode = isDebugMode };

            Assert.That(settings.IsHeadless, Is.EqualTo(expectedIsHeadless));
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        [TestCase(" ", false)]
        [TestCase("\t", false)]
        [TestCase("\r\n", false)]
        [TestCase("crash.png", true)]
        [TestCase(" crash.png ", true)]
        public void GivenACrashScreenshotFileName_WhenCheckingWhetherCaptureIsEnabled_ThenTheExpectedValueIsReturned(
            string? crashScreenshotFileName,
            bool expectedIsCrashScreenshotEnabled)
        {
            NuciWebAutomationDebugSettings settings = new() { CrashScreenshotFileName = crashScreenshotFileName! };

            Assert.That(settings.IsCrashScreenshotEnabled, Is.EqualTo(expectedIsCrashScreenshotEnabled));
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        [TestCase(" ", false)]
        [TestCase("\t", false)]
        [TestCase("\r\n", false)]
        [TestCase("crash.html", true)]
        [TestCase(" crash.html ", true)]
        public void GivenACrashPageFileName_WhenCheckingWhetherCaptureIsEnabled_ThenTheExpectedValueIsReturned(
            string? crashPageFileName,
            bool expectedIsCrashPageEnabled)
        {
            NuciWebAutomationDebugSettings settings = new() { CrashPageFileName = crashPageFileName! };

            Assert.That(settings.IsCrashPageEnabled, Is.EqualTo(expectedIsCrashPageEnabled));
        }

        [Test]
        public void GivenCrashFileNames_WhenAccessingEnabledProperties_ThenBothCapturesAreEnabled()
        {
            NuciWebAutomationDebugSettings settings = new()
            {
                CrashScreenshotFileName = "crash.png",
                CrashPageFileName = "crash.html"
            };

            Assert.Multiple(() =>
            {
                Assert.That(settings.IsCrashScreenshotEnabled, Is.True);
                Assert.That(settings.IsCrashPageEnabled, Is.True);
            });
        }
    }
}
