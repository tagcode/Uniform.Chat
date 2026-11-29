---
title: Files and images
uid: Uniform.Chat.Terminal.Files.Article
---
# Files and images

## Sending

**Room → Send file**, or `/upload`, opens a file browser, and sends the file as an image, video, audio or file message. Files can also be dragged onto the terminal window, or their paths pasted: when the input line holds only paths of existing files, Enter asks whether to send them, and *No* gives the text back to edit.

## Saving

**Save file**, in a message's actions, asks where to save, offering a free name in `Ui:DownloadDirectory`, or `~/Downloads`; give a file, or a folder to save into. With `Ui:AskWhereToSave` off, files go there without asking. Attachments show as `[image: cat.png, 120 KB]`.

## Audio

**Play**, in the actions of an audio message, such as Element's voice messages, or an audio file, plays it on the speaker of `Audio:Speaker`; while it plays, the action is **Stop**. The status line shows `Playing voice.ogg  0:12 / 1:03`. WAV, MP3, FLAC, Ogg Opus and Ogg Vorbis play; other formats, such as M4A, can be saved.

## Images

**Previews** of images show under the message, drawn with shade blocks:

```text
20:01 <alice> [image: ring.png, 1 KB]
      ░▒▓▓█████▓▓▒░
    ░▓██▓▒░    ░▒▓██▓░
    ▓██░          ░██▓
    ▓██░          ░██▓
    ░▓██▓▒░    ░▒▓██▓░
      ░▒▓▓█████▓▓▒░
```

A preview uses the full width of the message log and up to three quarters of its height, and is redrawn when the terminal is resized. It is made from an 800×600 thumbnail, so it loads quickly. The `Ui:ImagePreview…` settings and `Ui:DarkBackground` change its size and style, and `Ui:InlineImages` turns previews off; see [Settings](xref:Uniform.Chat.Terminal.Settings.Article).

**View image**, in a message's actions, shows the full image: in real pixels on terminals with the Kitty or Sixel graphics protocol, such as kitty, WezTerm, foot, Konsole and recent xterm, and in coloured blocks elsewhere. PNG, JPEG, GIF, BMP and TGA show; other formats, such as WebP, show `[no preview]` and can still be saved.
