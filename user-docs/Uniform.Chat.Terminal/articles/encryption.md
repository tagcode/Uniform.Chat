---
title: Encryption and devices
uid: Uniform.Chat.Terminal.Encryption.Article
---
# Encryption and devices

[!include[](../../Uniform.Matrix.Core/encryption.md)]

## Encrypted rooms

**`[encrypted]`** in the room's frame marks an encrypted room; *Room → Enable encryption* turns encryption on for an existing one.

**File → Encryption**, or `/encryption`, shows this device's ID and fingerprint, the same that Element lists for this session, and whether cross-signing, key backup and recovery are set up.

A message that arrived before its key shows `[encrypted message; the key has not arrived]`, and is decrypted when the key comes; your other verified devices are asked for it automatically. Files are encrypted too, and previews and *Save file* decrypt them on this device.

If encryption is not available on this computer, messages to encrypted rooms are not sent but shown in red with the reason, so nothing goes out unencrypted by mistake.

## Recovery

**Set up recovery**, in *File → Encryption*, shows only when the account has no cross-signing yet; the server may ask for your password. While the backup is on, new room keys are uploaded to it.

**Recover**, in *File → Encryption* or `/recover`, takes the recovery key, or the passphrase set in another client. It verifies this device, restores the backup and decrypts the stored messages that waited for keys.

## Verification

**File → Verify this device**, or `/verify`, asks your other devices to verify this one; *Verify selected* in *File → Devices* verifies the device you pick, and `/verify @user:server` another person. Accept on the other side; when both show the same emoji, choose **They match** on both, otherwise **They don't match**.

A request from someone else's app, such as Element, shows as a message in your direct chat, and the client asks you to accept it.

## Devices

**File → Devices**, or `/devices`, lists your sessions with their last activity, this one marked `*`, each as verified, cross-signed (verified through your cross-signing keys) or unverified. Room keys and secrets go only to verified or cross-signed devices.

*Not trusted*, on red, marks a device your current identity has not signed. Only a trusted device can vouch for another, so verify it from a trusted one, or use the recovery key.

A device can be renamed, and one or all other devices logged out, with your password.
