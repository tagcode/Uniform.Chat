---
title: Rooms and messages
uid: Uniform.Matrix.Protocol.Client.RoomsAndMessages.Article
---
# Rooms and messages

```csharp
string roomId = await client.JoinRoomAsync("#general:matrix.org");

await client.SendTextAsync(roomId, "hello");
await client.SendEmoteAsync(roomId, "waves");                // * alice waves
await client.SetRoomTopicAsync(roomId, "Friendly chat");

MessagesResponse page = await client.GetMessagesAsync(roomId, limit: 50);   // newest first
await client.SetReadMarkersAsync(roomId, page.Chunk[0].EventId, page.Chunk[0].EventId);

await client.LeaveRoomAsync(roomId);
```

Rich messages:

```csharp
await client.SendReplyAsync(roomId, originalEvent, "agreed");      // mentions the original sender
await client.SendEditAsync(roomId, myEventId, "fixed typo");
await client.SendReactionAsync(roomId, eventId, "👍");
await client.SendHtmlAsync(roomId, "hi Bob", "hi <b>Bob</b>", new Mentions { UserIds = ["@bob:matrix.org"] });
```

**Each send** gets a fresh transaction ID. Passing the same `transactionId` again retries a send safely after a network error: the server returns the original event instead of a duplicate.
