---
title: Updating
uid: Uniform.Chat.Server.Updating.Article
---
# Updating

**The database** is updated to the new version's layout when the server starts, and an earlier version may not read it after that. Back up the data folder first; see [Files and backups](xref:Uniform.Chat.Server.Files.Article).

## From the apt package

**Back up**, then update; a running service restarts with the new version:

```bash
sudo tar -czf ~/uniform-chat-server-backup.tar.gz -C /var/lib uniform-chat-server
sudo apt update
sudo apt upgrade
```

`sudo apt install uniform-chat-server=0.2.0` goes back to an earlier version, with the backup restored; `apt list -a uniform-chat-server` lists the versions.

## As a system service by hand

**Stop the server**, back up, unpack the new release over the program, and start it:

```bash
sudo systemctl stop uniform-chat-server
sudo tar -czf ~/uniform-chat-server-backup.tar.gz -C /var/lib uniform-chat-server
sudo tar -xzf uniform-chat-server-<version>-linux-x64.tar.gz -C /opt/uniform-chat-server --strip-components=1
sudo systemctl start uniform-chat-server
```

## Run by hand or as a user service

**Stop the server**, back up `~/.local/share/uniform-chat-server`, unpack the new release over the program's folder, and start the server again.

## From a version before the name Uniform Chat

**`Uniform.Matrix.Server.Host`** was the program's name before, with folders named `uniform-matrix-server-host`. The new version does not look in the old folders, and would start with an empty database and a new signing key, so move them first.

### Run by hand or as a user service

**Stop the server**, then rename its settings and data folders:

```bash
mv ~/.config/uniform-matrix-server-host ~/.config/uniform-chat-server
mv ~/.local/share/uniform-matrix-server-host ~/.local/share/uniform-chat-server
```

Unpack the new release, and start `uniform-chat-server` where you started `Uniform.Matrix.Server.Host`, e.g. in the `ExecStart` of a user unit. Settings that name files in the old folders, such as `Tls:CertificatePath`, need the new folder too.

### As a system service

**A system service** set up with the earlier guide is named `uniform-matrix`, runs as the user `uniform-matrix`, and keeps its program in `/opt/uniform-matrix`, its settings in `/etc/uniform-matrix/uniform-matrix-server-host` and its data in `/var/lib/uniform-matrix/uniform-matrix-server-host`. To move it to the names of [As a system service by hand](xref:Uniform.Chat.Server.Service.Article#as-a-system-service-by-hand):

1. Stop and disable the old service, and back up its data:

   ```bash
   sudo systemctl disable --now uniform-matrix
   sudo tar -czf ~/uniform-matrix-backup.tar.gz -C /var/lib uniform-matrix -C /etc uniform-matrix
   ```

2. Rename the user and its group, which keeps the owner of the files:

   ```bash
   sudo usermod -l uniform-chat-server -d /var/lib/uniform-chat-server uniform-matrix
   sudo groupmod -n uniform-chat-server uniform-matrix
   ```

3. Move the settings and the data; TLS files too, if the server reads them itself:

   ```bash
   sudo mv /etc/uniform-matrix/uniform-matrix-server-host /etc/uniform-chat-server
   sudo mv /var/lib/uniform-matrix/uniform-matrix-server-host /var/lib/uniform-chat-server
   sudo mv /etc/uniform-matrix/tls /etc/uniform-chat-server/tls
   ```

   Then change paths in `/etc/uniform-chat-server/settings.json` that point into the old folders, such as `Tls:CertificatePath` and `Tls:KeyPath`, and the certbot deploy hook, if there is one.

4. Unpack the new release in `/opt/uniform-chat-server`:

   ```bash
   sudo mkdir -p /opt/uniform-chat-server
   sudo tar -xzf uniform-chat-server-<version>-linux-x64.tar.gz -C /opt/uniform-chat-server --strip-components=1
   ```

5. Replace the unit file: remove `/etc/systemd/system/uniform-matrix.service`, write `/etc/systemd/system/uniform-chat-server.service` as in [As a system service by hand](xref:Uniform.Chat.Server.Service.Article#as-a-system-service-by-hand), and start it:

   ```bash
   sudo rm /etc/systemd/system/uniform-matrix.service
   sudo systemctl daemon-reload
   sudo systemctl enable --now uniform-chat-server
   sudo systemctl status uniform-chat-server
   ```

6. Once it runs with your accounts and rooms, remove what is left of the old layout:

   ```bash
   sudo rm -r /opt/uniform-matrix /etc/uniform-matrix /var/lib/uniform-matrix
   ```

The nginx site needs no change, as long as the server listens at the same address.
