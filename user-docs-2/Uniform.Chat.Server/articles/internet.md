---
title: Serving on the internet
uid: Uniform.Chat.Server.Internet.Article
---
# Serving on the internet

**A reverse proxy**, such as nginx, usually holds the HTTPS certificate, and the server listens on plain HTTP on the same machine only. The example is for `example.org`, with federation, sign-up by registration token and calls through a TURN server; change the names, and leave out what you don't use.

## Settings

**`settings.json`** is `~/.config/uniform-chat-server/settings.json` of the user that runs the server, or `/etc/uniform-chat-server/settings.json` for a system service. Make it readable only by that user, as it holds secrets.

```json
{
  "Host": { "Ui": "None" },
  "Urls": "http://127.0.0.1:8008",
  "Server": {
    "ServerName": "example.org",
    "PublicBaseUrl": "https://example.org",
    "TrustedProxies": "127.0.0.1",
    "Registration": "Token",
    "RegistrationTokens": "a-long-random-token"
  },
  "Federation": {
    "Enabled": true,
    "WellKnownServer": "example.org:443"
  },
  "Calls": {
    "TurnUris": "turn:turn.example.org:3478?transport=udp,turn:turn.example.org:3478?transport=tcp",
    "TurnSharedSecret": "the TURN server's static-auth-secret"
  }
}
```

| Part | Why |
|---|---|
| `Urls` | Plain HTTP on this machine only; nginx in front serves HTTPS. Another port than 8008 if something, such as Synapse, uses it. |
| `ServerName`, `PublicBaseUrl` | The name in user IDs, and the address clients reach; the server announces it in `/.well-known/matrix/client`. Choose the name before creating accounts. |
| `TrustedProxies` | nginx's address, so that rate limits and logs see each client's own address. |
| `Registration`, `RegistrationTokens` | Anyone with a token can sign up; share the token with the people you invite. `Open` lets anyone sign up, `Disabled` no one. |
| `Federation` | Talk with other Matrix servers. `WellKnownServer` is announced in `/.well-known/matrix/server`, so other servers reach this one on port 443 through nginx, and port 8448 need not be open. |
| `Calls` | TURN servers for 1:1 calls, e.g. coturn with `use-auth-secret` and the same `static-auth-secret`; the server hands clients time-limited credentials. Leave the section out without a TURN server, or use the built-in one, see [Calls through firewalls](xref:Uniform.Chat.Server.Turn.Article). |

[Settings](xref:Uniform.Chat.Server.Settings.Article) lists every option.

## nginx

**The site**, such as `/etc/nginx/sites-available/example.org`, linked in `sites-enabled`, passes Matrix's paths to the server, with a certificate from certbot:

```nginx
# HTTP: certbot's challenges, everything else to HTTPS
server {
    listen 80;
    listen [::]:80;
    server_name example.org;

    location /.well-known/acme-challenge/ { root /var/www/html; }
    location / { return 301 https://$host$request_uri; }
}

# HTTPS: clients and other servers
server {
    # HTTP/2 as a listen flag, which nginx before 1.25.1 needs, e.g. Ubuntu's; newer ones prefer "http2 on;"
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name example.org;

    ssl_certificate     /etc/letsencrypt/live/example.org/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/example.org/privkey.pem;

    # Files people upload; at least Media:MaxUploadSize
    client_max_body_size 100M;

    location ~ ^/(_matrix|\.well-known/matrix)/ {
        proxy_pass http://127.0.0.1:8008;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Forwarded-Host $host;

        # Sync waits for new messages, and joining rooms on other servers can be slow
        proxy_read_timeout 600s;
        proxy_send_timeout 600s;
        proxy_buffering off;
    }
}
```

Leave out the `[::]` lines when the name has no IPv6 address.

## Certificate

**certbot** needs only the HTTP part of the site enabled at first:

```bash
sudo certbot certonly --webroot -w /var/www/html -d example.org
sudo nginx -t && sudo systemctl reload nginx
```

Then enable the HTTPS part, reload nginx again, and start the server. From another computer, `https://example.org/.well-known/matrix/server` should answer `{"m.server":"example.org:443"}`; the [federation tester](https://federationtester.matrix.org) then shows whether other servers reach yours.

## HTTPS without a proxy

> [!WARNING]
> Without `Tls:*` the server speaks plain HTTP. Keep it on `localhost`, or behind a reverse proxy, before other computers connect: listening on all interfaces without HTTPS, as with `--Urls=http://0.0.0.0:8008`, sends passwords unencrypted.

**`Tls:CertificatePath`** and `Tls:KeyPath`, with `https://` addresses in `Urls`, make the server serve HTTPS itself:

```bash
./uniform-chat-server --Urls="https://0.0.0.0:8448" \
  --Tls:CertificatePath=/path/to/fullchain.pem --Tls:KeyPath=/path/to/privkey.pem
```

Ports below 1024, such as 443, need `AmbientCapabilities=CAP_NET_BIND_SERVICE` in the service's `[Service]` section, which the package's service has; or listen on 8448 instead.

certbot keeps its files readable only by root. A deploy hook, such as `/etc/letsencrypt/renewal-hooks/deploy/uniform-chat-server.sh`, copies them where the server can read them; with the package, the user is `uniform-chat`:

```bash
#!/bin/sh
install -o uniform-chat-server -g uniform-chat-server -m 600 "$RENEWED_LINEAGE/fullchain.pem" "$RENEWED_LINEAGE/privkey.pem" /etc/uniform-chat-server/tls/
```

Then point `Tls:CertificatePath` and `Tls:KeyPath` at `/etc/uniform-chat-server/tls/`. Renewed files are picked up without a restart.
