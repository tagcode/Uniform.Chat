---
title: Uniform.Chat.Terminal
uid: Uniform.Chat.Terminal.Article
---
# Uniform.Chat.Terminal

**`Program.cs`** calls [`AddSettings`](xref:Uniform.Matrix.Hosting.HostingExtensions.AddSettings*) and [`AddMatrixClient`](xref:Uniform.Matrix.Client.ClientServiceExtensions.AddMatrixClient*), registers [`UiOptions`](xref:Uniform.Chat.Terminal.Configuration.UiOptions), creates the Terminal.Gui application, starts the host's background services, and runs [`MainWindow`](xref:Uniform.Chat.Terminal.Ui.MainWindow) on the main thread until the user quits. It sets the host's application name to `Uniform.Chat.Terminal`, which names the settings, data and log folders, as the program file is `Uniform.Chat`, like the desktop app's.

`TerminalWindow` opens the client in a terminal window when it was started without one, such as by a double-click in a Linux file manager. `Usage` prints the help, for `--help`, and instead of starting when the user ID is missing and the console is not interactive.

## Main window

**[`MainWindow`](xref:Uniform.Chat.Terminal.Ui.MainWindow)** lays out the menu bar, room list, [`TimelinePane`](xref:Uniform.Chat.Terminal.Ui.TimelinePane), member list, input line and status bar. Shortcuts are handled application-wide in one key handler; menu items only show them. Its partial files:

| File | Does |
|---|---|
| `MainWindow.cs` | Layout, menus, `/commands` and keys |
| `MainWindow.Messages.cs` | Message actions, compose modes, typing notifications, nick completion, sending files, the devices dialog |
| `MainWindow.Images.cs` | Image previews and the image viewer |
| `MainWindow.Audio.cs` | Playing audio messages, with the progress in the status line |
| `MainWindow.Calls.cs` | Voice calls and their state in the status bar |
| `MainWindow.Security.cs` | Encryption status, recovery and verification |
| `MainWindow.Admin.cs` | Room administration: name, avatar, public rooms, aliases, directory listing, kicks, bans and power levels |
| `MainWindow.Moderation.cs` | Reports, blocking, and deleting the account |
| `MainWindow.Server.cs` | Server administration: accounts, registration tokens, reports, rooms and server notices |
| `MainWindow.Tools.cs` | The settings and log windows, and the audio test |

Replies, edits and reactions go through the outbox like messages; uploads and redactions are sent directly.

**Background work** never touches views: sync changes, outbox changes and the connection status are marshalled with `IApplication.Invoke`, as is the password prompt's dialog. [`Room`](xref:Uniform.Matrix.Client.State.Room) state is read through [`SyncProcessor.Read`](xref:Uniform.Matrix.Client.Services.SyncProcessor.Read*), as [`RoomStore`](xref:Uniform.Matrix.Client.State.RoomStore) is not thread-safe; loading history and members fetches outside the lock and applies inside it.

**[`TimelinePane`](xref:Uniform.Chat.Terminal.Ui.TimelinePane)** is a `ListView` of wrapped lines. It rewraps on resize, colours lines by [`EntryKind`](xref:Uniform.Chat.Terminal.Ui.EntryKind), inserts day separators, keeps pending outbox messages last, and follows new lines while scrolled to the bottom. [`MessageFormatter`](xref:Uniform.Chat.Terminal.Ui.MessageFormatter) and [`TextWrapper`](xref:Uniform.Matrix.Gui.Terminal.TextWrapper), which counts terminal columns, are pure functions and unit-tested.

## Image previews

**An entry** with an `ImageUri` asks [`TimelinePane.PreviewProvider`](xref:Uniform.Chat.Terminal.Ui.TimelinePane.PreviewProvider) for lines on every rebuild; the first request starts a background load of an 800×600 thumbnail through [`MediaCache`](xref:Uniform.Matrix.Client.Services.MediaCache) (falling back to the full image), decodes it with StbImageSharp into [`DecodedImage`](xref:Uniform.Chat.Terminal.Ui.Images.DecodedImage), turned upright by a photo's Exif orientation with [`ImageOrientation`](xref:Uniform.Matrix.Hosting.Imaging.ImageOrientation), then refreshes the pane. [`AsciiArt.Render`](xref:Uniform.Chat.Terminal.Ui.Images.AsciiArt.Render*) samples a brightness grid (one value per cell, or 2×4 per cell for Braille), stretches its contrast, then maps it to shade blocks ` ░▒▓█` with Floyd–Steinberg dithering between the five levels, to the 70-step ASCII ramp, or to dithered Braille dots. It corrects for cells being about twice as tall as wide. Previews fill the pane unless limited in settings and are cached per image and size; the pane rebuilds on height changes while it shows images. The viewer feeds a downscaled image to Terminal.Gui's `ImageView`, which uses Kitty or Sixel graphics when available.

## Terminal.Gui

- A dialog opened from another dialog's result is queued with `IApplication.Invoke`; opened directly, it gets the key that closed the first one.
- Terminal.Gui 2.5 does not report F3 when the terminal sends `ESC O R`, as most xterm-style terminals do, so message selection is on Ctrl+Up.
