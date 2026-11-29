---
title: Notifications
uid: Uniform.Chat.Desktop.Notifications.Article
---
# Notifications

**Android** and **Linux** notify while the app is in the background; Windows does not yet. *⋮ → Settings…* chooses what notifies:

| Setting | Notifies of | Default |
|---|---|---|
| Incoming calls | A call: the phone rings and vibrates, also on the lock screen; Windows and Linux play a ring tone. Off, a call shows only in the open app. | On |
| Messages in direct chats | Each new message in a one-to-one chat | Off |
| Messages that mention you | A message that names you, in any room | Off |
| Invites | An invite to a room or a chat | On |

A newer message in the same chat replaces the previous notification.

## Permission on Android

**Android 13** and later ask for the notification permission after you sign in. Without it, a call rings with nothing on screen to tell which app or who calls, and messages don't notify. *⋮ → Settings…* then says so under *Notifications*, and *Allow notifications…* opens the phone's settings for the app.

## In the background on Android

**⋮ → Settings… → In the background** chooses how the app hears of messages and calls while off screen:

- **Own background connection**, the default, works with any server. Android requires a notification for the connection, *Keeps connected, swipe to dismiss*. It is silent, can be hidden in Android's settings of the app's *Connection* notifications, and swiping it away only hides it until you next open the app. The bottom of the room list shows *Online*, or what the app is doing to connect.
- **UnifiedPush**: a distributor app such as [ntfy](https://ntfy.sh) keeps one connection for all the apps that use it, and wakes this app when there is something new, which saves battery. Install the distributor first; *Look for distributors again* finds one installed while the settings were open.

With UnifiedPush, your server sends its notices through the distributor's server, or through the UnifiedPush project's public gateway when that server has no Matrix gateway. A notice says only that a room has a new event, never what was written or by whom; the app then fetches the message from your server. The distributor's server still learns when you get messages, so prefer one you trust, or run your own ntfy.

If the distributor is removed or stops, the app returns to its own connection the next time it opens.
