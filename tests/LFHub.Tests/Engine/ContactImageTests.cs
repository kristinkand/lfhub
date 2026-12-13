using System.Text.Json.Nodes;
using LFHub.Engine.Alarms;
using LFHub.Tests.Fakes;

namespace LFHub.Tests.Engine;

/// The values the Latest BG push carries for LoopFollow's contact images.
public class ContactImageTests
{
    private static async Task<EngineHarness> LatestBgAsync(bool contactImage)
    {
        var h = new EngineHarness();
        h.AlarmDevice([Alarm.Create(AlarmType.Low)], edit: r =>
        {
            r.ClientSettings["persistentNotification"] = true;
            if (contactImage) r.Settings["features"] = new JsonArray("receipts", "contactImage");
        });
        h.Readings(120, 125);
        await h.ReconcileAsync();
        await h.NewDataAsync();
        return h;
    }

    [Fact]
    public async Task AppWithTheFeature_GetsTheReadingsInTheLatestBgPush()
    {
        var h = await LatestBgAsync(contactImage: true);
        var contact = Assert.Single(h.Apns.LatestBgContacts);
        Assert.NotNull(contact);
        Assert.Equal(125, contact!["mgdl"]!.GetValue<int>());
        Assert.Equal(120, contact["previous"]!.GetValue<int>());
        Assert.NotNull(contact["at"]);
    }

    [Fact]
    public async Task AppWithoutTheFeature_GetsThePlainLatestBgPush()
    {
        var h = await LatestBgAsync(contactImage: false);
        Assert.Null(Assert.Single(h.Apns.LatestBgContacts));
    }
}
