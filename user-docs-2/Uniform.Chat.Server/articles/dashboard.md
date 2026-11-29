---
title: Run with the dashboard
uid: Uniform.Chat.Server.Dashboard.Article
---
# Run with the dashboard

**`./uniform-chat-server`**, started from a terminal, opens the dashboard and serves at `http://localhost:8008`:

```text
┌Matrix server localhost───────────────────────────────────────────────────────────┐
│ File  Server                                                                     │
│ Listening:  http://localhost:8008                                                │
│ Uptime:     0:12:31                                                              │
│ Requests:   1520 answered, 3 in progress, 2 failed                               │
│ Accounts:   4 users, 3 rooms                                                     │
│                                                                                  │
│ Data:       /home/alice/.local/share/uniform-chat-server                         │
│ Log:        /home/alice/.local/share/uniform-chat-server/logs/2026-10-26…        │
│                                                                                  │
│ F9 or Alt+F for the menu; Server → Users to create accounts. Ctrl+Q stops it.    │
└──────────────────────────────────────────────────────────────────────────────────┘
```

- **Listening**: the addresses clients connect to.
- **Requests**: client requests answered, being answered now (syncing clients wait here for news), and failed with a server error.
- **Accounts**: users and rooms, counted every few seconds.
- **Data**: the data folder, see [Files and backups](xref:Uniform.Chat.Server.Files.Article).
- **Log**: this run's log file.

The dashboard refreshes every second, and the server keeps serving while menus and windows are open.

**F9** or Alt+F opens the menu. *Help → About* shows the server's version, also in the window's title. Ctrl+Q, or *File → Quit*, stops the server.

## Settings window

**File → Settings** lists every option with its value, where the value comes from, and a description of the selected option.

- **Edit**, or Enter, changes the selected option; options with fixed values offer a list.
- **Apply** uses a change at once, until the server stops. Options marked ↻, such as the server name and the data folder, take effect after a restart.
- **Save** writes the changes to `settings.json`, read at every start.
- **Reset** undoes one step at a time: an edit not applied, then a change not saved. Pressed again, it removes the option from `settings.json` on save, so the default applies.

Edited options are marked `*`, applied but unsaved ones `+`. Command-line values override the settings file. Registration tokens are secret, and never shown.

Apply without Save suits a temporary change, such as `Server:Registration` set to `Open` while people register.

## Users window

**Server → Users** lists every account with its display name, devices, joined rooms, and whether it is an admin, suspended, locked or deactivated.

- **New** asks for the user name, such as `alice` for `@alice:localhost`, the password twice, and whether the user is a server admin. Registration need not be open.
- **Password** sets a new password, such as when the user forgot theirs, and logs out all their devices.
- **Admin** gives or takes server admin rights. Admins may delete any room alias, change any room's directory listing, and manage the server from a client; see [Remote administration](xref:Uniform.Chat.Server.RemoteAdmin.Article).
- **Suspend** lets the user read and leave rooms, but not send, join, invite or upload.
- **Lock** makes the server refuse the user's devices; they stay signed in.
- **Deactivate** logs out every device of the user and stops them logging in. Their rooms and messages stay.

Suspend, Lock and Deactivate pressed again undo themselves.

## Rooms window

**Server → Rooms** lists every room with its name, alias, joined members, and whether it is public or encrypted. **Publish** lists the selected room in the public room directory, or removes it; the room's join rule, not the listing, decides who may join.

## Reports window

**Server → Reports** lists the open reports of messages, rooms and users, newest first, with who reported, what about and why; the dashboard shows how many are open. Below the list are the whole reason, and the reported message's text when the room is not encrypted.

- **Resolve** marks the selected report dealt with, so it leaves the list; on a resolved report, it opens it again.
- **Show resolved** shows or hides the resolved reports.
- **Delete** removes a report for good, after you confirm.

## Logs window

**File → Logs** shows this run's log, and earlier runs'. Changes made in the Users and Rooms windows are logged, such as `Admin created user @alice:localhost`; passwords never are.

## A running server

**`sudo uniform-chat-server manage`** opens the dashboard on the apt package's running service, without stopping it. It connects through the service's admin socket, `/run/uniform-chat-server/admin.sock`, which only root and the `uniform-chat` group may open, so it needs no account. Other setups set the socket with `Host:AdminSocket`, and connect with `manage --socket=PATH`.

The windows work as above, through the service: **Apply** changes the running service, and **Save** has it write its settings file. Options marked ↻ wait for `sudo systemctl restart uniform-chat-server`. Secrets, such as registration tokens, show hidden, and change only in the file. Ctrl+Q closes the manager, not the server.
