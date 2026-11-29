---
title: Remote administration
uid: Uniform.Chat.Server.RemoteAdmin.Article
---
# Remote administration

**Admins** manage the server from a client, over the address clients use, such as with the Server menu of the Uniform Chat terminal client. Admin rights are given in the dashboard's Users window, and then by admins remotely.

## The dashboard over the network

**`uniform-chat-server manage`** with an address opens the dashboard's users, rooms and reports windows on a server elsewhere. It asks for an admin's password, and logs that session out when it closes:

```bash
uniform-chat-server manage https://matrix.example.org --user=@admin:example.org
```

Settings and logs are never reachable over the network, only through the [admin socket](xref:Uniform.Chat.Server.Dashboard.Article#a-running-server) on the server's machine.

## Admin API

**`/_synapse/admin/`** has the admin API, at the addresses of Synapse's, with the same requests and answers. Tools made for Synapse can use what is listed below, though untested with them; what is not listed is missing.

A reverse proxy must forward that path too, which the [nginx example](xref:Uniform.Chat.Server.Internet.Article#nginx) does not; add it to its `location` line. Leave it out to allow administration only on the server's machine.

```nginx
location ~ ^/(_matrix|_synapse/admin|\.well-known/matrix)/ {
```

| Area | What | Address |
|---|---|---|
| Accounts | List, search, show | `GET /_synapse/admin/v2/users`, `GET /_synapse/admin/v2/users/{userId}` |
| | Create, or change the password, name, admin rights, lock or deactivation | `PUT /_synapse/admin/v2/users/{userId}` |
| | Reset the password, logging out the devices | `POST /_synapse/admin/v1/reset_password/{userId}` |
| | Admin rights | `GET`/`PUT /_synapse/admin/v1/users/{userId}/admin` |
| | Deactivate: leave every room and never log in again | `POST /_synapse/admin/v1/deactivate/{userId}` |
| | Devices, and where they last connected from | `GET /_matrix/client/v3/admin/whois/{userId}`, also at `/_synapse/admin/v1/whois/{userId}` |
| | Suspend: may read, not send | `GET`/`PUT /_matrix/client/v1/admin/suspend/{userId}`, also `PUT /_synapse/admin/v1/suspend/{userId}` |
| | Lock: every request refused until unlocked | `GET`/`PUT /_matrix/client/v1/admin/lock/{userId}` |
| | Joined rooms, uploaded files | `GET /_synapse/admin/v1/users/{userId}/joined_rooms`, `…/media` |
| Registration tokens | List, show, create, change, delete | `/_synapse/admin/v1/registration_tokens`, `…/new`, `…/{token}` |
| Reports | List, show, delete | `/_synapse/admin/v1/event_reports`, `…/{id}` |
| | Resolve, or open again; not in Synapse | `PUT /_synapse/admin/v1/event_reports/{id}` with `{"resolved": true}` |
| Rooms | List, search, show, members | `GET /_synapse/admin/v1/rooms`, `…/{roomId}`, `…/{roomId}/members` |
| | Block, so local users cannot join | `GET`/`PUT /_synapse/admin/v1/rooms/{roomId}/block` |
| | Shut down | `DELETE /_synapse/admin/v1/rooms/{roomId}` |
| Files | Delete an uploaded file | `DELETE /_synapse/admin/v1/media/{serverName}/{mediaId}` |
| Notices | Send a server notice | `POST /_synapse/admin/v1/send_server_notice` |

Every change is logged, with the admin who made it. Admins cannot suspend, lock, deactivate or take admin rights from their own account, so they cannot shut themselves out.

## Suspending and locking

**The Matrix specification** defines two ways to stop an account without deleting it:

- **Suspended**: the user can still read, leave rooms, delete their own messages and log out. Sending, joining or creating rooms, inviting, changing the profile and uploading fail with `M_USER_SUSPENDED`. Use it while you look into a report.
- **Locked**: every request of the account, and logging in, fails with `M_USER_LOCKED`, except logging out. Clients keep their session, and continue once the account is unlocked.

## Registration tokens

**`Server:RegistrationTokens`** in the settings can be used any number of times and never expire. Tokens admins create remotely are kept in the database, each with an optional number of uses and expiry time; it stops working when either runs out. A use counts once a registration gets past the token step, even if the user does not finish.

## Shutting down a room

**Shutting down** a room makes every member from this server leave and forget it, takes it out of the public room directory and deletes its addresses on this server. Blocking it also keeps this server's users from joining or being invited again. Members from other servers stay in the room, and its events stay in the database.

## Server notices

**A server notice** is a message from the server to one of its users, such as about maintenance or changed terms. The first notice to a user creates a room named "Server notices" for them, tagged so that clients can show it apart, where only the server writes; later notices go there while the user is in it. They are sent by `@notices:` and your server name, an account created without a password on the first notice; `Server:ServerNoticesLocalpart` names it otherwise.
