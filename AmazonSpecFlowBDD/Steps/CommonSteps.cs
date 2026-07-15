using TechTalk.SpecFlow;
using AmazonSpecFlowBDD.Pages;
using AmazonSpecFlowBDD.Utilities;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class CommonSteps
{
    [Given(@"user opens Amazon India")]
    public void GivenUserOpensAmazonIndia()
    {
        var homePage = new HomePage(DriverContext.Current);
        homePage.Open();
    }
}
