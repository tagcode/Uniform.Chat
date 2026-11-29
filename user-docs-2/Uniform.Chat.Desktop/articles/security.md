---
title: Security
uid: Uniform.Chat.Desktop.Security.Article
---
# Security

[!include[](../../Uniform.Matrix.Core/encryption.md)]

## Recovery

**⋮ → Security and recovery** at the top of the room list shows this device's keys and the account's state, and offers what is missing:

- **Set up recovery**, when the account has none. The server may ask for your password first.
- **Unlock encrypted history**, for messages from before this device signed in: enter the recovery key or passphrase and choose *Recover*. The app restores the keys from the backup, shows the messages and verifies this device.

## Devices

**Verify with another device** sends a request to your other sign-ins: accept it there, and when both show the same emoji, choose *They match* on both. A request from another device shows here; *Accept* it and compare the same way.

*Devices* lists where you are signed in. *Verify* asks an unverified device to compare emoji, and *Sign out…*, with your password, signs out a lost or old device.

## People

**Verify** next to a name in the room's *⋮* menu asks that person to compare emoji. In your direct chat with them, the request is a message in the chat, as Element sends it; elsewhere it goes to their devices. A request from someone else shows in your direct chat with them, where the app asks you to accept it.
