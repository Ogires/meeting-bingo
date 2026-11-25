using MeetingBingo.Api.Rooms;
using MeetingBingo.Core.Rooms;

using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

namespace MeetingBingo.IntegrationTests;

public sealed class RoomLifetimeTests(BingoApiFactory factory) : IClassFixture<BingoApiFactory>
{
    private static readonly TimeSpan EventTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task A_room_is_removed_after_3_hours_of_inactivity()
    {
        var ct = TestContext.Current.CancellationToken;
        var code = await factory.CreateRoomAsync(ct);
        await using var first = await factory.ConnectAsync(ct);
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        first.On("RoomClosed", () => closed.TrySetResult());
        await first.InvokeAsync<PlayerSnapshot>("JoinRoom", code, null, ct);
        factory.Time.Advance(SweeperService.Interval + Room.IdleTimeout);
        await closed.Task.WaitAsync(EventTimeout, ct);

        await using var second = await factory.ConnectAsync(ct);
        Assert.EndsWith("room_not_found", (await Assert.ThrowsAsync<HubException>(() => second.InvokeAsync<PlayerSnapshot>("JoinRoom", code, null, ct))).Message);
    }

}