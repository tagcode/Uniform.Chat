---
title: Messages and files
uid: Uniform.Chat.Desktop.Messages.Article
---
# Messages and files

## Writing

**Enter** sends, Shift+Enter starts a new line. Markdown works: `**bold**`, `*italic*`, `` `code` ``, lists and quotes. `/me waves` sends an action.

A message waits as *Sending…* until the server has it. It is kept on the device, so it goes out later even if the connection drops or the app closes. Until then its menu has *Edit* and *Cancel sending*. Without a network the app shows your rooms as they were when last connected: you can read stored messages and write new ones.

## Reading

**Messages** from one person within a few minutes are grouped under one name. Edited messages say *(edited)*, and reactions are counted under the message. A deleted message shows as *Message deleted* for ten minutes, and is then left out. Scrolling to the top loads older messages.

Links open in the browser, except `matrix.to` links to rooms and people: a room you are in opens, and others go into the box above the room list, ready for *Join* or *Chat*.

## Message menu

**Right-click** a message, or press and hold it on a phone. A phone shows a sheet with the sender, the time and a row of reactions; *Details…* shows the same sheet on the desktop. Back, or a tap above the sheet, closes it.

- *Reply* quotes the message in your answer; Esc, or ✕ above the message box, stops replying.
- *React* adds 👍, ❤️, 😂, 🎉, 😮 or 😢.
- *Edit* puts your own message back in the message box; Enter sends the new text.
- *Copy image* copies a picture, to paste into another app or room.
- *Copy text* copies the text.
- *Copy link* copies a `matrix.to` link to the message, for people in the room.
- *Delete* removes your own message for everyone.
- *Report message* and *Report sender* report, with the reason you pick.
- *Block sender* blocks the person.

## Reporting and blocking

**Reports** of spam, harassment, sexual or violent content, or anything illegal go to the admins of your server, who can act on them; the reported person is not told. A room is reported with *Report room…* in its *⋮* menu, or from its menu in the room list.

**Blocking** hides a person's messages and invites on all your devices, without telling them: *Block sender* in a message's menu, or *Block* next to their name in the room's *⋮* menu. *Unblock* there, or under *Blocked users* in *⋮ → Security and recovery…*, shows their new messages again.

## Files

**📎** next to the message box sends files. On the desktop, files can also be dragged onto the room, or pasted into the message box with Ctrl+V, as can an image such as a screenshot. On Android, hold the message box and choose *Paste*.

Files wait like messages: until uploaded, the room shows them by name, and *Cancel sending* drops them. In encrypted rooms they are encrypted before upload.

Images show a preview; clicking it opens the image. *Open* opens a file in the app your system uses for its type, and *Save…* saves it where you choose; Android has only *Save…*.

## Audio

**▶** plays audio messages, such as Element's voice messages, and audio files in the room, and ⏸ pauses; the slider moves through it and the time shows where it is. A played message gets 🎧, on this device. WAV, MP3, FLAC, Ogg Opus and Ogg Vorbis play; other formats, such as M4A, keep *Open* and *Save…*.

On a phone, audio plays at the media volume, through headphones when connected, else the loudspeaker. Opening another room stops it.

## Video

**▶** plays a video in the message, with its sound and the same slider and time; a tap on the picture pauses it. What plays depends on the system:

- **Android**: every video the phone can play, such as the MP4 videos phones record.
- **Linux**: MP4, WebM and most others, through GStreamer, with its plugins `gstreamer1.0-plugins-good` and `gstreamer1.0-libav` installed. The apt package recommends them.
- **Windows**: the videos Windows plays, such as MP4. H.265 (HEVC), which some phones record, needs *HEVC Video Extensions* from the Microsoft Store.
- **Linux without GStreamer** and **Windows N** without the Media Feature Pack: WebM with VP8 only, as browsers record it. Other videos keep *Open*, which plays them in the system's player.

## Sharing from other apps

**Android's** share menu has *Uniform Chat*: share a link from a browser or a photo from the gallery, then choose a room, or *Cancel*. Text goes into the room's message box, to add to before *Send*; files wait above the message box with *Send* and *Cancel*.
