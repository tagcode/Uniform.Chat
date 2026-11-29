---
title: Local storage
uid: Uniform.Matrix.Client.LocalStorage.Article
---
# Local storage

**Each account** has its own directory, `<data directory>/<localpart>_<server>/`, holding `client.db` and `media/`. Tables:

| Table | Contents |
|---|---|
| `Accounts` | Homeserver, device ID, access token and the last `next_batch` |
| `Events` | Every received timeline event as JSON, indexed by room and time; redactions strip stored content |
| `Outbox` | Messages written locally, with state Pending, Sent or Failed |
| `Media` | Downloaded files, stored under `media/` |
| `ListenedAudio` | Audio messages played on this device, which the apps mark 🎧 |
| `Crypto…` | The encryption state: account, Olm and Megolm sessions, device lists, named values; see [Encryption](xref:Uniform.Matrix.Client.Article#encryption) |

**[`ClientStore`](xref:Uniform.Matrix.Client.Storage.ClientStore)** is the store, over EF Core and SQLite. Events and the sync position are saved in one transaction before the in-memory state changes, so a crash can at worst re-apply a sync; events are deduplicated by ID. On start, the first sync asks for full state from the stored position, which rebuilds room names and members in memory without losing messages.
