using LightBDD.Framework.Scenarios;
using LightBDD.MsTest3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestLayer.Steps;

namespace TestLayer.Features;

[TestClass]
public partial class LoginFeature : FeatureFixture
{
    private LoginSteps _steps = null!;

    [TestInitialize]
    public void Setup()
    {
        _steps = new LoginSteps();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _steps.Dispose();
    }
}
