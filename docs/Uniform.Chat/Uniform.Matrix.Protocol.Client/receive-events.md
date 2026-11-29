---
title: Receive events
uid: Uniform.Matrix.Protocol.Client.ReceiveEvents.Article
---
# Receive events

**[SyncLoopAsync](xref:Uniform.Matrix.Protocol.Client.MatrixClient.SyncLoopAsync*)** long-polls [sync](https://spec.matrix.org/latest/client-server-api/#syncing), passes each `next_batch` as the next `since`, and yields every response. Network errors, 5xx, timeouts and rate limits are retried with exponential backoff between [SyncRetryDelay](xref:Uniform.Matrix.Protocol.Client.MatrixClient.SyncRetryDelay) and [SyncRetryMaxDelay](xref:Uniform.Matrix.Protocol.Client.MatrixClient.SyncRetryMaxDelay); other errors, such as an expired token, end the loop with an exception.

```csharp
Filter filter = new() { Room = new RoomFilter { Timeline = new RoomEventFilter { Limit = 50, LazyLoadMembers = true } } };
string filterId = await client.CreateFilterAsync(filter);

await foreach (SyncResponse sync in client.SyncLoopAsync(filter: filterId, onRetry: (exception, wait) => Console.Error.WriteLine($"Sync failed, retrying in {wait}: {exception.Message}"), cancellationToken: cancellationToken))
{
    foreach ((string roomId, JoinedRoom room) in sync.Rooms.Join)
    {
        foreach (ClientEvent clientEvent in room.Timeline.Events)
        {
            if (clientEvent.Type != EventTypes.RoomMessage) continue;
            if (!clientEvent.TryGetContent(out MessageContent? message)) continue;
            Console.WriteLine($"[{roomId}] {clientEvent.Sender}: {message.Body}");
        }
    }

    foreach ((string roomId, InvitedRoom invite) in sync.Rooms.Invite)
        Console.WriteLine($"Invited to {roomId}");
}
```

The last `NextBatch`, stored with the session and passed as `since`, continues where the loop left off.

`room.Timeline.Limited` means the server skipped events; fetch them with [GetMessagesAsync](xref:Uniform.Matrix.Protocol.Client.MatrixClient.GetMessagesAsync*) starting from `room.Timeline.PrevBatch`.
