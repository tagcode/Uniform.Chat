---
title: Installing
uid: Uniform.Chat.Server.Install.Article
---
# Installing

**Linux** and **Windows**, on x64 or arm64; the dashboard needs a terminal with UTF-8 and colours. The server brings its own runtime.

## Debian and Ubuntu

The [releases](https://github.com/tagcode/Uniform.Chat/releases) are also an apt repository. Add it once, with its signing key:

```bash
sudo install -d -m 0755 /etc/apt/keyrings
curl -fsSL https://github.com/tagcode/Uniform.Chat/releases/latest/download/uniform-chat-archive-keyring.gpg | sudo tee /etc/apt/keyrings/uniform-chat.gpg > /dev/null
echo "deb [signed-by=/etc/apt/keyrings/uniform-chat.gpg] https://github.com/tagcode/Uniform.Chat/releases/ latest/download/" | sudo tee /etc/apt/sources.list.d/uniform-chat.list
sudo apt update
```

Then install the server:

```bash
sudo apt install uniform-chat-server
```

The package sets up the system service `uniform-chat-server`, run by the system user `uniform-chat`, which it creates. The service is off until you write its settings; see [From the apt package](xref:Uniform.Chat.Server.Service.Article#from-the-apt-package).

| What | Where |
|---|---|
| Program | `/opt/uniform-chat/server`, also as the command `uniform-chat-server` |
| Settings | `/etc/uniform-chat-server/settings.json` |
| Database, signing key and files | `/var/lib/uniform-chat-server` |
| Logs, also in the journal | `/var/log/uniform-chat-server` |

`sudo apt upgrade` updates the server and restarts a running service; back up first, see [Updating](xref:Uniform.Chat.Server.Updating.Article).

## Release archives

**`uniform-chat-server-<version>-linux-x64.tar.gz`**, or `linux-arm64`, `win-x64.zip` or `win-arm64.zip`, from the [releases](https://github.com/tagcode/Uniform.Chat/releases), unpacks anywhere. The program is `uniform-chat-server`, or `uniform-chat-server.exe`; `docs/index.html` has the user guides.

## From source

With the [.NET 10 SDK](https://dotnet.microsoft.com/download), `dotnet run --project src/Uniform.Chat.Server --` in the repository root stands for the program in this guide.
