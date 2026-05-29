using Xunit;
using SessionPlane.Infrastructure.AzureAi;
using SessionPlane.Infrastructure.Payments;
using SessionPlane.Infrastructure.Sessions;
using SessionPlane.Infrastructure.Workday;

namespace SessionPlane.UnitTests;

public class SessionManagerTests
{
    [Fact]
    public async Task Start_Provisions_Workday_Operator()
    {
        var mgr = new SessionManager(new MockWorkdayClient(), new LocalAzureAiClient(), new MockPaymentGateway());
        var session = await mgr.StartAsync("priya.shah@contoso.com", "Open billing portal");
        Assert.Equal("W-10087", session.WorkerId);
        Assert.NotNull(session.LastAgentReply);
    }
}
