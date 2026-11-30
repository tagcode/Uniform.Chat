---
title: Installing
uid: Uniform.Chat.Desktop.Install.Article
---
# Installing

**Windows** 10 or later and **Linux**, on x64 or arm64. The app brings its own runtime.

## Debian and Ubuntu

The [releases](https://github.com/tagcode/Uniform.Chat/releases) are also an apt repository. Add it once, with its signing key:

```bash
sudo install -d -m 0755 /etc/apt/keyrings
curl -fsSL https://github.com/tagcode/Uniform.Chat/releases/latest/download/uniform-chat-archive-keyring.gpg | sudo tee /etc/apt/keyrings/uniform-chat.gpg > /dev/null
echo "deb [signed-by=/etc/apt/keyrings/uniform-chat.gpg] https://github.com/tagcode/Uniform.Chat/releases/ latest/download/" | sudo tee /etc/apt/sources.list.d/uniform-chat.list
sudo apt update
```

Then install the app. It appears in the application menu; the command is `uniform-chat`.

```bash
sudo apt install uniform-chat
```

`sudo apt upgrade` keeps it up to date. `sudo apt remove uniform-chat` leaves your [data](#where-things-are-kept) in place.

## Windows

Unpack `uniform-chat-desktop-<version>-win-x64.zip`, or `win-arm64`, from the [releases](https://github.com/tagcode/Uniform.Chat/releases), and run `Uniform.Chat.exe`. The app is not signed yet, so Windows may warn of an unknown publisher: choose *More info → Run anyway*.

## Other Linux systems

Unpack `uniform-chat-desktop-<version>-linux-x64.tar.gz`, or `linux-arm64`, from the [releases](https://github.com/tagcode/Uniform.Chat/releases), and run the app:

```bash
tar -xzf uniform-chat-desktop-*-linux-x64.tar.gz
cd uniform-chat-desktop-*-linux-x64
./Uniform.Chat
```

`./install-desktop-entry.sh` adds it to the application menu; run it again after moving the folder, and with `--uninstall` to remove the entry.

Both archives have the user guides in `docs/index.html`.

## From source

With the [.NET 10 SDK](https://dotnet.microsoft.com/download), from the repository root:

```bash
dotnet run --project src/Uniform.Chat.Desktop
```

## Where things are kept

| What | Where |
|---|---|
| Messages, keys and files | `~/.local/share/uniform-chat-desktop/` |
| Account and settings | `~/.config/uniform-chat-desktop/settings.json` |

On Windows, `~` is your user folder, such as `C:\Users\alice`.
