---
title: Installing
uid: Uniform.Chat.Terminal.Install.Article
---
# Installing

**Linux** and **Windows**, on x64 or arm64. The client brings its own runtime.

## Debian and Ubuntu

The [releases](https://github.com/tagcode/Uniform.Chat/releases) are also an apt repository. Add it once, with its signing key:

```bash
sudo install -d -m 0755 /etc/apt/keyrings
curl -fsSL https://github.com/tagcode/Uniform.Chat/releases/latest/download/uniform-chat-archive-keyring.gpg | sudo tee /etc/apt/keyrings/uniform-chat.gpg > /dev/null
echo "deb [signed-by=/etc/apt/keyrings/uniform-chat.gpg] https://github.com/tagcode/Uniform.Chat/releases/ latest/download/" | sudo tee /etc/apt/sources.list.d/uniform-chat.list
sudo apt update
```

Then install the client; the command is `uniform-chat-terminal`.

```bash
sudo apt install uniform-chat-terminal
```

`sudo apt upgrade` keeps it up to date. `sudo apt remove uniform-chat-terminal` leaves your messages and keys in `~/.local/share/uniform-chat-terminal`.

## Release archives

**`uniform-chat-terminal-<version>-linux-x64.tar.gz`**, or `linux-arm64`, `win-x64.zip` or `win-arm64.zip`, from the [releases](https://github.com/tagcode/Uniform.Chat/releases), unpacks anywhere. The program is `Uniform.Chat`, or `Uniform.Chat.exe`; `docs/index.html` has the user guides.

## From source

With the [.NET 10 SDK](https://dotnet.microsoft.com/download), `dotnet run --project src/Uniform.Chat.Terminal --` in the repository root stands for the program in this guide.
