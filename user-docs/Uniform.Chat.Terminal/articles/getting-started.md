---
title: Getting started
uid: Uniform.Chat.Terminal.GettingStarted.Article
---
# Getting started

**A terminal** with UTF-8 and colours is needed, such as GNOME Terminal, Konsole, kitty, xterm, tmux, Windows Terminal or macOS Terminal.

## Run

```bash
./Uniform.Chat
```

On Windows the program is `Uniform.Chat.exe`, and with apt `uniform-chat-terminal`. Double-clicking `Uniform.Chat` on Linux opens it in a terminal window: the desktop's default terminal, or the one in the `TERMINAL` environment variable.

## Log in

**The first run** asks for your full user ID, such as `@alice:matrix.org`, then for your password. Give the server's address too only when it cannot be found from the user ID, such as `http://localhost:8008` for a server on this computer. The user ID and address are saved to your settings, and the session is remembered, so later runs start straight away.

`--Matrix:UserId=@alice:matrix.org`, with `--Matrix:Homeserver=http://localhost:8008` when needed, skips the questions. Without a terminal to ask in, such as with input redirected, the client prints its help instead.

*File → Log out* ends the session on the server; Ctrl+Q quits and keeps it.

## Create an account

**Create account**, at the first start, takes the user ID you want, such as `@alice:example.org`, where the part after `:` is the server. The client asks for a password twice, then for what the server needs: a registration token from its admin, and acceptance of its policies, shown with their addresses. Many servers allow accounts only from their own website; log in here afterwards.

## Delete the account

**File → Delete account…** asks you to confirm, then for your password. You leave every room, your name and picture are removed, and every device is signed out. Nobody can use the account or its user ID again. The client then quits and forgets the user ID.

## Troubleshooting

| Message | Meaning |
|---|---|
| `M_FORBIDDEN: Invalid username or password` | Wrong user ID or password. |
| `No valid m.homeserver.base_url for ...` | The server's discovery file is broken; tell its administrator. |
| `M_LIMIT_EXCEEDED ... (retry after N s)` | The server limits logins; wait N seconds. |
