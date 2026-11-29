---
title: Installing
uid: Uniform.Chat.Android.Install.Article
---
# Installing

**Android** 6 or later; Google's services are not needed.

## F-Droid

[F-Droid](https://f-droid.org), the app store for free and open-source apps, installs Uniform Chat from the app's own repository and keeps it up to date.

1. Install F-Droid from [f-droid.org](https://f-droid.org).
2. In F-Droid, *Settings → Repositories → +*: add [https://tagcode.github.io/fdroid/repo](https://tagcode.github.io/fdroid/repo), or scan its QR code.
3. Search for *Uniform Chat* and install it.

## ntfy

[ntfy](https://f-droid.org/packages/io.heckel.ntfy/), optional, saves battery when several of your apps support [UnifiedPush](https://unifiedpush.org), as *Notifications* tells.

1. Install ntfy from F-Droid.
2. In Uniform Chat, choose *ntfy* in *⋮ → Settings… → In the background*.

ntfy uses its public server `ntfy.sh`, unless you set another in ntfy's settings.

## Without F-Droid

**`uniform-chat-android-<version>.apk`** in each [release](https://github.com/tagcode/Uniform.Chat/releases), signed with the same key, installs when opened on the phone. Updates then don't come by themselves.

## Where things are kept

**The app's private storage**, which other apps cannot read, holds the messages, encryption keys, files, account and settings. Uninstalling removes everything. Android backups are off, so encryption keys never leave the phone.
