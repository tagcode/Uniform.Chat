---
title: Uniform.Matrix.Client
uid: Uniform.Matrix.Client.Article
---
# Uniform.Matrix.Client

**`builder.AddMatrixClient()`** registers the headless client: the Matrix and storage options, session logging under the data directory, storage, encryption, sync and the outbox. The app adds its own [`ICredentialPrompt`](xref:Uniform.Matrix.Client.Services.ICredentialPrompt) for the first login. The data directory is `~/.local/share/<app>`, by the host's application name, unless set.

```text
MatrixWorker (hosted service)
  ├─ ClientStore.MigrateAsync      create or upgrade the SQLite schema
  ├─ ClientSession.ConnectAsync    resume stored token, or log in and store it
  ├─ sync                          full-state sync from stored position, then SyncLoopAsync
  │    └─ SyncProcessor            save events + position, apply to RoomStore, publish SyncChanges
  └─ OutboxSender.RunAsync         send queued messages in order
a frontend reads SyncChanges and queues messages via OutboxSender
```

| Service | Does |
|---|---|
| [`ClientSession`](xref:Uniform.Matrix.Client.Services.ClientSession) | Owns the `MatrixClient`: resumes the stored session or logs in, and stores new sessions |
| [`SyncProcessor`](xref:Uniform.Matrix.Client.Services.SyncProcessor) | Applies each sync to the database and the [room state](xref:Uniform.Matrix.Client.RoomState.Article), and publishes the changes |
| [`OutboxSender`](xref:Uniform.Matrix.Client.Services.OutboxSender) | Sends queued messages and files in order; see [Outbox](xref:Uniform.Matrix.Client.Outbox.Article) |
| [`MediaCache`](xref:Uniform.Matrix.Client.Services.MediaCache) | Downloads media and thumbnails once, and serves them from the account's media folder |
| [`CryptoService`](xref:Uniform.Matrix.Client.Services.CryptoService) | Owns the `OlmMachine`: decrypts syncs, encrypts outgoing events, backs up new room keys after each sync |
| [`NetworkMonitor`](xref:Uniform.Matrix.Client.Services.NetworkMonitor) | Tells when the device's network changed, so sync and calls move to it at once instead of waiting for timeouts |
| [`AccountRegistration`](xref:Uniform.Matrix.Client.Services.AccountRegistration) | Creates an account before the first sign-in: finds the server, learns what registering needs there, and registers without logging in |

## Encryption

**[`EfCryptoStore`](xref:Uniform.Matrix.Client.Storage.EfCryptoStore)** keeps the encryption state in the account's SQLite database, with the 32-byte pickle key in `crypto.key`, mode 0600. [`SyncProcessor`](xref:Uniform.Matrix.Client.Services.SyncProcessor) decrypts each sync before storing it, and decrypts stored events again when late keys arrive. [`OutboxSender`](xref:Uniform.Matrix.Client.Services.OutboxSender) encrypts for encrypted rooms after loading the full member list, and fails a message rather than send it in the clear when encryption is unavailable. Files for encrypted rooms are encrypted before upload; [`MediaCache`](xref:Uniform.Matrix.Client.Services.MediaCache) decrypts them after the hash check, and asks the server for no thumbnails of ciphertext.

## Not yet covered

Refresh tokens, push rules, spaces and threads.
