---
title: Rooms
uid: Uniform.Chat.Desktop.Rooms.Article
---
# Rooms

**Invites** come first in the room list, then favourites, other rooms and low-priority rooms. A number counts the unread messages and calls, highlighted when someone mentions you, and the window title counts the rooms with unread ones, such as *Uniform Chat (2)*. Opening a room marks it read.

On phones, and in windows narrower than 720 pixels, the room list and the room take the whole width in turn; Back, or *‹* in the room header, returns to the list.

## Room menus

**Right-click** a room in the list, or press and hold it on a phone:

- *Mark as read* clears the unread count.
- *Favourite* lists the room first, *Low priority* last; *Remove from favourites* or *Remove low priority* returns it among the others. Other devices and Matrix apps sort it the same way.
- *Copy link* copies a `matrix.to` link, for inviting people.
- *Report room* reports it to the admins of your server.
- *Leave room* leaves it; an invite has *Join* and *Decline*.
- *Details…* shows its address, topic, members, encryption and ID. On a phone they show above the menu.

**⋮** in an open room sets the topic, invites people, lists the members, verifies or blocks them, reports the room and leaves it.

## Joining and creating

The box above the list does what its button says:

| Type | Button | Does |
|---|---|---|
| `#room:server`, `!id:server` or a room link | Join | Joins the room. |
| `@user:server` | Chat | Starts a direct chat and invites the user. |
| Anything else | Create | Creates a private room by that name. |

New private rooms and direct chats are end-to-end encrypted. A room opens once the server has it.

Rooms of newer versions have IDs without a server, such as `!abc123`. Joining one by ID needs a server that is in the room, after a space; links carry their servers.

```text
!abc123 matrix.org
```

## Room directory

**🔍** next to the box, or *Room directory…* in the *⋮* menu at the top, lists your server's public rooms. *Search*, then Enter, finds rooms by name, topic or address; *Server*, such as `matrix.org`, browses another server. *Join* joins a room and opens it.
