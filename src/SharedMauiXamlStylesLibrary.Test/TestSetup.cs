using AndreasReitberger.Shared.Test.Helpers;

// The tests share Application.Current
[assembly: NonParallelizable]

namespace AndreasReitberger.Shared.Test;

[SetUpFixture]
public class TestSetup
{
    [OneTimeSetUp]
    public void Initialize() => TestPlatform.Initialize();
}
