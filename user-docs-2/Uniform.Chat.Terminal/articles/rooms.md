---
title: Room administration
uid: Uniform.Chat.Terminal.Rooms.Article
---
# Room administration

**Admins and moderators** change the room and its members from the *Room* menu or with [commands](xref:Uniform.Chat.Terminal.Commands.Article); the server refuses what your power level does not allow. Members are given by user ID or, when unique in the room, by display name.

- **Set name**, **Set topic** and **Set avatar**, an image file; `/avatar none` removes the avatar.
- **Kick** removes a member, who may join again; **Ban** also keeps them out, until **Unban**. A reason is optional.
- **Power level** makes a member an admin (100), a moderator (50) or an ordinary member (0), or gives any level. Lowering your own asks first, as you cannot raise it back.

## Public rooms and addresses

**Room → New public room**, or `/create #room Room name`, creates a room anyone can join, also from other servers, with the address `#room:yourserver`, listed in your server's room directory. Public rooms are not encrypted, as anyone can read them.

- **Add alias**, or `/alias #room`, gives the room another address. The first address becomes the main one, which clients show. `/unalias #room` removes one.
- **Directory listing**, or `/publish` and `/unpublish`, lists the room in your server's public room directory, or removes it. The room's join rule, not the listing, decides who may join.

Addresses are made only on your own server. People on other servers find listed rooms by browsing your server's directory; see [Joining rooms](xref:Uniform.Chat.Terminal.Joining.Article#room-directory).
