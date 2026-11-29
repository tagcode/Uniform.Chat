---
title: Run without the dashboard
uid: Uniform.Chat.Server.Service.Article
---
# Run without the dashboard

**`--Host:Ui=None`** runs the server without the dashboard, also writing its log to standard output:

```bash
./uniform-chat-server --Host:Ui=None
```

| `Host:Ui` | Mode |
|---|---|
| `Auto` (default) | The dashboard when input and output are a terminal; none when either is redirected, as under systemd or with `> server.log` |
| `Dashboard` | The dashboard, always |
| `None` | No dashboard |

Ctrl+C, or `SIGTERM` from a service manager, stops the server within a few seconds: clients waiting for new messages get their answer at once, and the database is written out. The log shows *Stopping…* and *Stopped*.

## From the apt package

**The package's service** is off after installing, as the server needs its name and address first. Write the settings, see [Serving on the internet](xref:Uniform.Chat.Server.Internet.Article), readable only by the service, as they hold secrets; then start the service, also at boot:

```bash
sudo nano /etc/uniform-chat-server/settings.json
sudo chown uniform-chat:uniform-chat /etc/uniform-chat-server/settings.json
sudo chmod 600 /etc/uniform-chat-server/settings.json
sudo systemctl enable --now uniform-chat-server
```

The service may listen on ports below 1024, such as 443, but cannot see the home folders, so keep certificates elsewhere. `sudo systemctl edit uniform-chat-server` changes the service, such as its environment variables, keeping the changes over updates. `sudo apt remove uniform-chat-server` removes the service and the program, but keeps the settings, the data and the user.

`sudo uniform-chat-server manage` opens the dashboard on the running service; see [A running server](xref:Uniform.Chat.Server.Dashboard.Article#a-running-server). The server's own dashboard runs only while the service is stopped, as one data folder takes one server at a time; another exits with *Another server (pid N) is using /var/lib/uniform-chat-server; stop it first.*

```bash
sudo systemctl stop uniform-chat-server
sudo -u uniform-chat XDG_CONFIG_HOME=/etc XDG_DATA_HOME=/var/lib uniform-chat-server --Host:Ui=Dashboard
sudo systemctl start uniform-chat-server
```

A service set up by hand before, as [below](#as-a-system-service-by-hand), moves to the package's: remove its unit file, which would otherwise be used in place of the package's, and give the settings to the new user. The service hands the data folder over itself at its next start.

```bash
sudo rm /etc/systemd/system/uniform-chat-server.service
sudo chown -R uniform-chat:uniform-chat /etc/uniform-chat-server
sudo systemctl daemon-reload
sudo systemctl restart uniform-chat-server
```

## As a user service

**A user unit** runs the server as your own user, with its settings in `~/.config/uniform-chat-server` and its data in `~/.local/share/uniform-chat-server`. Put the program in a folder of its own, from a release or from the source:

```bash
mkdir -p ~/uniform-chat-server
tar -xzf uniform-chat-server-<version>-linux-x64.tar.gz -C ~/uniform-chat-server --strip-components=1
```

```bash
dotnet publish src/Uniform.Chat.Server -c Release -o ~/uniform-chat-server
```

Then write the unit file, and start it:

```ini
# ~/.config/systemd/user/uniform-chat-server.service
[Unit]
Description=Uniform Chat homeserver

[Service]
ExecStart=%h/uniform-chat-server/uniform-chat-server
Restart=on-failure

[Install]
WantedBy=default.target
```

```bash
systemctl --user enable --now uniform-chat-server
journalctl --user -u uniform-chat-server -f
```

systemd connects the server's input to `/dev/null` and its output to the journal, so `Auto` runs without the dashboard. A user service stops when you log out, unless lingering is on: `sudo loginctl enable-linger $USER`.

## As a system service by hand

**Without the package**, these steps set up the system service `uniform-chat-server`, with the program in `/opt/uniform-chat-server`, the settings in `/etc/uniform-chat-server` and the data in `/var/lib/uniform-chat-server`.

1. Create a system user for the server, with no login:

   ```bash
   sudo useradd --system --home-dir /var/lib/uniform-chat-server --shell /usr/sbin/nologin uniform-chat-server
   ```

2. Unpack the release in `/opt/uniform-chat-server`, or publish it there from the source:

   ```bash
   sudo mkdir -p /opt/uniform-chat-server
   sudo tar -xzf uniform-chat-server-<version>-linux-x64.tar.gz -C /opt/uniform-chat-server --strip-components=1
   ```

   ```bash
   sudo dotnet publish src/Uniform.Chat.Server -c Release -o /opt/uniform-chat-server
   ```

3. Write the settings, see [Serving on the internet](xref:Uniform.Chat.Server.Internet.Article), readable only by the server:

   ```bash
   sudo mkdir -p /etc/uniform-chat-server
   sudo nano /etc/uniform-chat-server/settings.json
   sudo chown -R uniform-chat-server:uniform-chat-server /etc/uniform-chat-server
   sudo chmod 600 /etc/uniform-chat-server/settings.json
   ```

4. Write the unit file `/etc/systemd/system/uniform-chat-server.service`:

   ```ini
   [Unit]
   Description=Uniform Chat homeserver
   After=network-online.target
   Wants=network-online.target

   [Service]
   User=uniform-chat-server
   Group=uniform-chat-server
   ExecStart=/opt/uniform-chat-server/uniform-chat-server --Host:Ui=None
   WorkingDirectory=/var/lib/uniform-chat-server
   # Settings from /etc/uniform-chat-server, data in /var/lib/uniform-chat-server
   Environment=XDG_CONFIG_HOME=/etc
   Environment=XDG_DATA_HOME=/var/lib
   StateDirectory=uniform-chat-server
   StateDirectoryMode=0700
   Restart=on-failure
   RestartSec=5
   # Stop gracefully: SIGTERM, then wait for the database to close
   TimeoutStopSec=30
   # Hardening: no new privileges, read-only system, private /tmp
   NoNewPrivileges=true
   ProtectSystem=strict
   ProtectHome=true
   PrivateTmp=true
   ReadWritePaths=/var/lib/uniform-chat-server /etc/uniform-chat-server

   [Install]
   WantedBy=multi-user.target
   ```

   The server adds its own name to `XDG_CONFIG_HOME` and `XDG_DATA_HOME`, which gives the two folders above. `/etc/uniform-chat-server` is writable so that the settings window can save there, if you run the dashboard as this user; take it out of `ReadWritePaths` to keep the settings read-only.

5. Start it, also at boot:

   ```bash
   sudo systemctl daemon-reload
   sudo systemctl enable --now uniform-chat-server
   ```

## Controlling the service

| Command | Does |
|---|---|
| `sudo systemctl status uniform-chat-server` | Show whether it runs, and the latest log lines |
| `sudo systemctl stop uniform-chat-server` | Stop it |
| `sudo systemctl start uniform-chat-server` | Start it |
| `sudo systemctl restart uniform-chat-server` | Restart it, such as after changing the settings |
| `sudo systemctl disable uniform-chat-server` | Not start it at boot any more |
| `journalctl -u uniform-chat-server -f` | Follow the log |
| `journalctl -u uniform-chat-server --since today` | Today's log |
