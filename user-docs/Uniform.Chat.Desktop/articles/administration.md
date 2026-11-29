---
title: Server administration
uid: Uniform.Chat.Desktop.Administration.Article
---
# Server administration

**⋮ → Server administration…** shows for the admins of your homeserver. It works with servers that have Synapse's admin API, as Uniform Chat Server does.

- **Reports** lists what users reported, newest first, with the reason and, for unencrypted messages, the message. Delete a report once dealt with, suspend the reported user, or shut the room down.
- **Accounts** finds accounts by part of their user ID or name, and shows their devices and where these last connected from. For an account:
  - **Suspend**: the user can still read and leave rooms, but not send, join or invite. Their app tells them.
  - **Lock**: the server refuses their devices until unlocked; they stay signed in.
  - **Make admin**, or take the rights away.
  - **New password**, which logs out their devices.
  - **Server notice**, which arrives in their *Server notices* room.
  - **Deactivate**, for good.
- **Registration tokens** lists the tokens new accounts register with. A new one has a number of uses or days; copy it to share. Deleting one stops it working.

Shutting a room down and deactivating an account cannot be undone, so the app asks first. Your own account cannot be suspended, locked, deactivated or made a non-admin.

## Server notices

**Server notices**, the room where your server's admins write to you, is listed first and marked *From your server*. It takes no replies.
