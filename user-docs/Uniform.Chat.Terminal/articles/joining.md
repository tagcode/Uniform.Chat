---
title: Joining rooms
uid: Uniform.Chat.Terminal.Joining.Article
---
# Joining rooms

## By alias, ID or link

**Ctrl+O**, or `/join` followed by the room, joins it through your server, wherever the room is. A room you are already in opens instead.

| You give | Example |
|---|---|
| An alias | `/join #matrix:matrix.org` |
| A room ID | `/join !abc123:example.org` |
| A link | `/join https://matrix.to/#/#matrix:matrix.org` or `/join matrix:r/matrix:matrix.org` |

Rooms of newer versions have IDs without a server, such as `!abc123`, and joining them needs at least one server that is in the room. Links carry such servers, as `?via=` in a matrix.to link; after an ID, give them yourself. Aliases need none, as the alias's server knows the room.

```text
/join !abc123 matrix.org example.org
```

## Room directory

**Ctrl+R**, or `/list`, browses your server's public rooms; a search in **Search**, then Enter, narrows them. A server's name in **Server**, such as `matrix.org`, browses that server, as does `/list matrix.org`, until you quit. **Join** joins through the server that listed the room.

## Links in messages

**Open link**, in a message's actions, follows a room or user link; see [Acting on messages](xref:Uniform.Chat.Terminal.Messages.Article#acting-on-messages).
