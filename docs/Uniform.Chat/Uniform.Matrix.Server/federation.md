---
title: Federation
uid: Uniform.Matrix.Server.Federation.Article
---
# Federation

**`Federation:Enabled`** turns on the federation that is being built, in `Federation/`.

## Servers

- [`ServerResolver`](xref:Uniform.Matrix.Server.Federation.ServerResolver) finds other servers as the spec's [server name resolution](https://spec.matrix.org/latest/server-server-api/#resolving-server-names) says: IP literals and names with a port directly, otherwise `/.well-known/matrix/server` delegation, then SRV records (`_matrix-fed._tcp`, then the deprecated `_matrix._tcp`), else port 8448. [`SrvLookup`](xref:Uniform.Matrix.Server.Federation.SrvLookup) asks the system's name servers over UDP with the messages of [`DnsSrv`](xref:Uniform.Matrix.Protocol.Server.DnsSrv); with an SRV record the connection goes to its target, while the `Host` header, and with it the TLS name, stays the server name.
- [`FederationClient`](xref:Uniform.Matrix.Server.Federation.FederationClient) sends requests signed with [`FederationAuth`](xref:Uniform.Matrix.Protocol.Server.FederationAuth) (in [`Uniform.Matrix.Protocol.Server`](xref:Uniform.Matrix.Protocol.Server.Article)) as an `X-Matrix` authorization, through the same public-addresses-only handler as push gateways and URL previews.
- [`RemoteServerKeys`](xref:Uniform.Matrix.Server.Federation.RemoteServerKeys) fetches other servers' keys from their `/_matrix/key/v2/server`, else from the key servers of `Federation:TrustedKeyServers` (whose own signature is checked too), accepts them only when every listed key signed the answer, and keeps the answer in `ServerKeyResponses` until `valid_until_ts`, at most a week. Old keys count for signatures too, and when nothing can be fetched the last answer is used even when expired. `/_matrix/key/v2/query` answers as a key server, each answer countersigned.
- [`ServerAuthentication`](xref:Uniform.Matrix.Server.Federation.ServerAuthentication) is middleware on endpoints marked [`RequireFederation()`](xref:Uniform.Matrix.Server.Federation.ServerAuthentication.RequireFederation*): it buffers the body, checks the signature over the raw request target, and gives the endpoint the origin with [`GetOrigin()`](xref:Uniform.Matrix.Server.Federation.ServerAuthentication.GetOrigin*).

[`FederationEndpoints`](xref:Uniform.Matrix.Server.Endpoints.FederationEndpoints) serves the keys and version, `query/profile` and `query/directory`, public rooms and `hierarchy`, `make_join`, `make_leave`, `send_join` and `send_leave` (v2), `invite` (v2), `send`, the room history requests of [`RoomHistory`](xref:Uniform.Matrix.Server.Federation.RoomHistory) (`get_missing_events`, `backfill`, `event`, `state` and `state_ids`, for servers with a member in the room), and the keys of [`RemoteDevices`](xref:Uniform.Matrix.Server.Federation.RemoteDevices) (`user/keys/query`, `user/keys/claim`, `user/devices`). [`ProfileService`](xref:Uniform.Matrix.Server.Accounts.ProfileService) asks other servers for their users' profiles, and [`RemoteJoins.ResolveAliasAsync`](xref:Uniform.Matrix.Server.Federation.RemoteJoins.ResolveAliasAsync*) for their aliases.

## Joining

**[`RoomService.JoinAsync`](xref:Uniform.Matrix.Server.Rooms.RoomService.JoinAsync*)** sends joins of rooms that are not here to [`RemoteJoins`](xref:Uniform.Matrix.Server.Federation.RemoteJoins), which:

1. asks the room's server for a `make_join` template, signs it, and sends it with `send_join`;
2. fetches the signing keys of every sending server at once, with [`RemoteServerKeys.PrefetchAsync`](xref:Uniform.Matrix.Server.Federation.RemoteServerKeys.PrefetchAsync*): the key servers first, in batches, then each server, 20 at a time, each waiting at most `Federation:KeyRequestTimeout`;
3. checks the content hash and signature of every returned event, and the auth rules against each event's own auth events ([`AuthRules.CheckAuthChains`](xref:Uniform.Matrix.Protocol.Server.AuthRules.CheckAuthChains*)), and drops the events that fail, as other servers do;
4. stores the room with [`EventSender.StoreJoinedRoomAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.StoreJoinedRoomAsync*). The returned state and auth chain get negative stream positions, so they sort as history before the join and never count as new.

[`RemoteJoins.RejectInviteAsync`](xref:Uniform.Matrix.Server.Federation.RemoteJoins.RejectInviteAsync*) rejects an invite to a room not here through the inviting server.

On the resident side, joins and leaves of other servers' users go through [`EventSender.MakeMembershipAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.MakeMembershipAsync*), which builds the template, and [`AcceptMembershipAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.AcceptMembershipAsync*), which checks the signed event (its ID, hash, origin and the auth rules) before storing it like a local event.

## Invites

**[`RemoteInvites`](xref:Uniform.Matrix.Server.Federation.RemoteInvites)** signs an invite of another server's user with [`EventSender.SignAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.SignAsync*) (built and checked, not stored), sends it with `invite` v2 and the stripped room state from [`EventSender.InviteRoomStateAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.InviteRoomStateAsync*), checks that the invitee's server signed the same event, and stores it through [`AcceptEventAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.AcceptEventAsync*). Invites to this server's users are signed here too, and kept as `RemoteInviteRow`s until the user joins or rejects them; a rejection does not tell the other server yet.

## Sending

**[`FederationSender`](xref:Uniform.Matrix.Server.Federation.FederationSender)** follows [`ServerStream`](xref:Uniform.Matrix.Server.Sync.ServerStream), and hands to [`FederationQueue`](xref:Uniform.Matrix.Server.Federation.FederationQueue) the events of local users, the joins of remote users this server accepted, and local users' device changes (`m.device_list_update`) and presence (`m.presence`). It keeps how far it got in `FederationProgress`, so events stored just before a stop are still sent after the restart.

The queue keeps one batch per destination, up to 50 PDUs and 100 EDUs per transaction, and retries failures with pauses doubling from 2 seconds to 5 minutes; a 4xx refusal other than 429 drops the batch. PDUs and the EDUs that matter later are also kept in the `FederationOutbox` table until sent, and [`FederationQueue.ResumeAsync`](xref:Uniform.Matrix.Server.Federation.FederationQueue.ResumeAsync*) queues them again at start; typing and presence stay in memory.

[`RemoteActivity`](xref:Uniform.Matrix.Server.Federation.RemoteActivity) sends and receives typing (`m.typing`) and public read receipts (`m.receipt`), and `RemoteDevices` to-device messages (`m.direct_to_device`). [`PresenceService.SetRemoteAsync`](xref:Uniform.Matrix.Server.Accounts.PresenceService.SetRemoteAsync*) keeps remote users' presence, which their server ends.

## Receiving events

**`/send`** hands each PDU to [`RemoteEvents`](xref:Uniform.Matrix.Server.Federation.RemoteEvents), which first asks the sending server for up to 20 events missing before it (`get_missing_events`), accepts them oldest first, then accepts the PDU. When previous or auth events are still missing, it asks for the state before the event with `/state_ids`, fetches the events of it that are not here with `/event`, and stores them as history.

**[`EventSender.AcceptEventAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.AcceptEventAsync*)** (in `EventSender.Remote.cs`) checks a received event in the spec's order:

1. Its content hash, and the sender server's signature.
2. Its own auth events: all stored here, of this room, each once, and of the kinds its type needs; the auth rules must allow it against them.
3. The state before it: the state after each of its previous events, merged when they differ, with the state its server reported for previous events not here. The auth rules must allow it against that state. Events failing 1–3 are rejected and not stored.
4. The room's current state: when that no longer allows the event, as when its sender was banned meanwhile on another server, the event is stored [soft-failed](https://spec.matrix.org/latest/server-server-api/#soft-failure). Soft-failed events stay in the room graph but are not shown and not built on; a global query filter on `EventRow.SoftFailed` hides them, and the few queries that need them ignore it.

Each event keeps the state groups before and after it (`StateGroupBefore`, `StateGroup`); `/state_ids` answers with the state before, as other servers expect. When the room has several forward extremities, its current state is merged from their states by [`StateResolution`](xref:Uniform.Matrix.Protocol.Server.StateResolution) in [`Uniform.Matrix.Protocol.Server`](xref:Uniform.Matrix.Protocol.Server.Article). Sync sends state that changed without the timeline showing it, as after such a merge, in the room's `state`.

Room ACLs (`m.room.server_acl`) are checked by [`RoomAcls`](xref:Uniform.Matrix.Server.Federation.RoomAcls) for the requesting server: joins, leaves, invites and history are refused, and its events, typing and receipts in `/send` are dropped for rooms whose ACL denies it.

## Room version 12

**[`RoomVersion.V12`](xref:Uniform.Matrix.Protocol.Server.RoomVersion.V12)** is the default for new rooms. Its room ID is `!` and the create event's hash ([`RoomIdIsCreateHash`](xref:Uniform.Matrix.Protocol.Server.RoomVersion.RoomIdIsCreateHash)), so [`EventSender.CreateHashedRoomAsync`](xref:Uniform.Matrix.Server.Rooms.EventSender.CreateHashedRoomAsync*) signs the create event before the room's row exists. The create event has no `room_id` and is left out of `auth_events`, and the creators, the sender and `additional_creators` ([`AuthRules.Creators`](xref:Uniform.Matrix.Protocol.Server.AuthRules.Creators*)), have unlimited power and cannot be listed in power levels. The IDs name no server, so joining by ID needs `via` servers, which both clients send.

## Media

**[`MediaService`](xref:Uniform.Matrix.Server.Media.MediaService)** fetches it on first use with [`FederationClient.DownloadAsync`](xref:Uniform.Matrix.Server.Federation.FederationClient.DownloadAsync*) from `/_matrix/federation/v1/media/download` (a `multipart/mixed` answer: metadata, then the file; redirects to elsewhere are not followed), falling back to the legacy unsigned `/_matrix/media/v3/download` of older servers, and keeps it under an ID of its own in `RemoteMedia`; thumbnails of it are made here. The federation media endpoints serve local media the same way. The unauthenticated legacy reads, when turned on, serve local media only, so nobody without an account can make the server fetch from others.

`FederationTests` run two servers in memory, whose federation clients reach each other through a test handler; see [Testing](xref:Uniform.Matrix.Server.Testing.Article).
