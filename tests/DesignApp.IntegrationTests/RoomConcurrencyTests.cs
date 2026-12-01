using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DesignApp.IntegrationTests;

/// <summary>Two writers saving the same field of the same room in real Postgres: the second save fails instead of overwriting.</summary>
/// <param name="factory">The API running against test containers.</param>
public class RoomConcurrencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Two_requests_moving_the_same_room_still_conflict()
    {
        var (id, owner) = await AddRoomAsync();
        using var first = factory.Services.CreateScope();
        using var second = factory.Services.CreateScope();
        var a = await Rooms(first).FindAsync(id, owner, CancellationToken.None);
        var b = await Rooms(second).FindAsync(id, owner, CancellationToken.None);

        a!.TransferTo("user-1");
        await Rooms(first).SaveChangesAsync(CancellationToken.None);
        b!.TransferTo("user-2");

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => Rooms(second).SaveChangesAsync(CancellationToken.None));
    }

    /// <summary>The room repository of a scope.</summary>
    /// <param name="scope">The scope, like one request.</param>
    private static IRoomRepository Rooms(IServiceScope scope)
    {
        return scope.ServiceProvider.GetRequiredService<IRoomRepository>();
    }

    /// <summary>Stores an uploaded room of a guest straight in the database.</summary>
    private async Task<(Guid Id, string Owner)> AddRoomAsync()
    {
        var now = DateTimeOffset.UtcNow;
        var room = Room.Upload(Guid.CreateVersion7(now), GuestIds.New(), "rooms/test/photo.jpg", 800, 600, now);
        using var scope = factory.Services.CreateScope();

        Rooms(scope).Add(room);
        await Rooms(scope).SaveChangesAsync(CancellationToken.None);

        return (room.Id, room.OwnerId);
    }
}
