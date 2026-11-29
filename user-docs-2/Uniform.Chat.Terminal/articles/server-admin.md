---
title: Server administration
uid: Uniform.Chat.Terminal.ServerAdmin.Article
---
# Server administration

**The Server menu** manages your homeserver remotely, if you are its admin, through the admin API Synapse defined, which Uniform Chat Server has too. Others get "You are not a server admin."

- **Accounts**, or `/accounts [text]`, lists the accounts whose user ID or name contains the text, with their devices, rooms and flags: admin, suspended, locked, deactivated. **+ New account** creates one with a password. For an account:
  - **Who is**, also `/whois @user`, shows its devices and the addresses they last connected from; anyone may look up themselves;
  - send it a server notice;
  - reset its password, which logs out its devices;
  - suspend or lock it, or end that;
  - make it a server admin, or take the rights away;
  - deactivate it for good.
- **Registration tokens**, or `/tokens`, lists the tokens new accounts register with, how often each was used and when it expires. **+ New token** takes its text, or none for a random one, then how many accounts may use it and for how many days. Choosing a token deletes it.
- **Reports**, or `/reports`, lists what users reported, newest first. A report can be deleted, its user suspended, or its room shut down.
- **Rooms**, or `/rooms [text]`, lists the server's rooms, most members first, to see their members or shut them down.
- **Server notice**, or `/notice @user text`, sends a message from the server, to the user's own *Server notices* room, where only the server writes.

Your own account cannot be suspended, locked, deactivated or made a non-admin, so you cannot shut yourself out.

## Suspend and lock

- **Suspended**: the user can still read, leave rooms and log out, but not send messages, join or create rooms, invite, change their profile or upload files. Use it while you look into a report. `/suspend @user` and `/unsuspend @user`.
- **Locked**: the server refuses every request of the account until unlocked. Its devices stay signed in and continue then; this client shows "Retrying: The account is locked by an admin." meanwhile. `/lock @user` and `/unlock @user`.

## Shutting down a room

**Shutting down** a room makes every member from your server leave and forget it, and deletes its addresses on your server; they see the reason you give. **Shut down and block** also keeps your server's users from joining again. Members from other servers stay, and the messages stay on your server.
