---
title: Track rooms
uid: Uniform.Matrix.Client.TrackRooms.Article
---
# Track rooms

**[`RoomStore`](xref:Uniform.Matrix.Client.State.RoomStore)**, in `Uniform.Matrix.Client.State`, also works on a protocol client's sync loop alone, without the client's services:

```csharp
RoomStore store = new(client.UserId!);

await foreach (SyncResponse sync in client.SyncLoopAsync(since: store.NextBatch, cancellationToken: cancellationToken))
{
    SyncChanges changes = store.Apply(sync);

    foreach (Room room in changes.Invited)
        Console.WriteLine($"{room.InviterUserId} invited you to {room.DisplayName}");

    foreach (TimelineBatch batch in changes.Timeline)
    {
        if (batch.Limited) Console.WriteLine($"[{batch.Room.DisplayName}] -- some messages skipped --");
        foreach (ClientEvent clientEvent in batch.Events)
        {
            if (!clientEvent.TryGetContent(out MessageContent? message) || message.Body is null) continue;
            Console.WriteLine($"[{batch.Room.DisplayName}] <{batch.Room.GetMemberDisplayName(clientEvent.Sender)}> {message.Body}");
        }
    }
}
```

`await store.BackfillAsync(client, room)` scrolls back: it prepends older events to `room.Timeline` until `room.HasMoreHistory` is false.
