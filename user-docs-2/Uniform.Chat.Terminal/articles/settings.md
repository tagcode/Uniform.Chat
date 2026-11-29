---
title: Settings
uid: Uniform.Chat.Terminal.Settings.Article
---
# Settings

**Settings** come from these places, later ones overriding earlier ones:

1. `appsettings.json` next to the program, such as `"Matrix": { "UserId": "@alice:matrix.org" }`
2. `~/.config/uniform-chat-terminal/settings.json`, or under `$XDG_CONFIG_HOME`, written by the settings window
3. Environment variables, with `__` between parts: `Matrix__UserId=@alice:matrix.org`
4. The command line: `--Matrix:UserId=@alice:matrix.org`
5. Changes applied in the settings window, until the client exits

`--help` lists every parameter with its default.

## Parameters

| Parameter | Default | Meaning |
|---|---|---|
| `Matrix:UserId` | not set | Your full Matrix ID, such as `@alice:matrix.org`. Needed at every start, as it chooses your local data; asked for when not set. |
| `Matrix:Password` | not set | Password of the first login; asked for when not given, which keeps it out of your shell history. |
| `Matrix:Homeserver` | not set | Server address, when it cannot be found from the user ID, such as `http://localhost:8008` for a server on this computer. |
| `Matrix:DeviceName` | `Uniform Chat Terminal` | Display name of the device created at login. |
| `Matrix:SyncTimeout` | `00:00:30` | Long-poll time of each sync request. |
| `Matrix:RequestTimeout` | `00:05:00` | How long to wait for the server's answer; joining a large room on another server can take minutes. |
| `Matrix:TimelineLimit` | `50` | Timeline events per room in each sync. |
| `Matrix:OutboxRetryInterval` | `00:00:15` | Wait before retrying unsent messages after a transient failure. |
| `Storage:DataDirectory` | not set | Root directory, with a directory of messages, keys and media per account, and the logs; `~/.local/share/uniform-chat-terminal` when not set. |
| `Storage:DatabaseFileName` | `client.db` | Database file in each account directory. |
| `Storage:MediaDirectoryName` | `media` | Media cache directory in each account directory. |
| `Storage:LogDirectoryName` | `logs` | Directory in `Storage:DataDirectory` with one log file per run. |
| `Storage:LogFilesKept` | `20` | Log files to keep; older ones are deleted at start. |
| `Ui:Language` | not set | Language of the texts, by culture name, such as `de`; when not set, the system's, or English if the client lacks it. See [Language](#language). |
| `Ui:StartRoom` | not set | Room ID or alias to open at start; the first room in the list when not set. |
| `Ui:InlineImages` | `true` | Show previews of images in the message log. |
| `Ui:ImagePreviewColumns` | `0` | Widest preview in terminal columns; `0` fills the width of the message log. |
| `Ui:ImagePreviewRows` | `0` | Tallest preview in terminal rows; `0` allows three quarters of the message log's height. |
| `Ui:ImagePreviewStyle` | `Blocks` | Drawing style: `Blocks` shades (` ░▒▓█`, dithered), `Ascii` characters (70, from ` .` to `@$`) or `Braille` dots (2×4 per cell, the most detail). |
| `Ui:DarkBackground` | `true` | The terminal's background is dark; `false` on a light terminal, so dark parts of images are drawn. |
| `Ui:DownloadDirectory` | not set | Folder of saved files; when not set, `~/Downloads` if it exists, otherwise the home folder. |
| `Ui:AskWhereToSave` | `true` | Save file asks where to save, starting from `Ui:DownloadDirectory`; otherwise files are saved there under a free name. |
| `Audio:Microphone` | not set | Microphone: an ALSA device name on Linux, such as `pulse`, or part of the device's name on Windows; the system's default when not set. The audio test lists the choices. |
| `Audio:Speaker` | not set | Speaker, given the same way as the microphone. |
| `Logging:LogLevel:Default` | `Information` | Lowest level written to the log, for categories without their own setting. |

## Settings window

**File → Settings**, or `/settings`, lists every option with its value, where the value comes from, and a description of the selected option.

- **Edit**, or Enter, changes the selected option; options with fixed values, such as yes/no or the image preview style, offer a list.
- **Apply** uses the changes until the client exits. Options marked ↻ take effect after a restart.
- **Save** writes the changes to `settings.json`.
- **Reset** undoes one step at a time: an edit not applied, then a change not saved. Pressed again, it removes the option from `settings.json` on save, so the default applies.
- **Load** reads another settings file as changes to apply or save; **Export** writes the current settings to a file.

Edited options are marked `*`, applied but unsaved ones `+`. Command-line values show `command line` as their source, and override the settings file. The password is never shown or saved.

## Logs

**View → Logs**, or `/logs`, shows the log of this run and earlier ones; pick a run on the left. **Level** cycles the lowest level shown, Alt+F focuses the text filter (another letter in some languages, as the status line shows), and Enter shows a whole entry, such as an error with its stack trace. Warnings are yellow and errors red; the current run's log follows new lines while scrolled to the end.

## Language

**`Ui:Language`** takes effect at the next start:

```bash
./Uniform.Chat --Ui:Language=de
```

| Languages | Culture names |
| --- | --- |
| Bahasa Indonesia, Čeština, Dansk, Deutsch, English, Français, Magyar, Nederlands, Norsk bokmål, Polski, Português, Română, Suomi, Svenska, Tiếng Việt, Türkçe | `id`, `cs`, `da`, `de`, `en`, `fr`, `hu`, `nl`, `nb`, `pl`, `pt`, `ro`, `fi`, `sv`, `vi`, `tr` |
| Ελληνικά, Български, Русский, Українська | `el`, `bg`, `ru`, `uk` |
| मराठी, हिन्दी, বাংলা, తెలుగు | `mr`, `hi`, `bn`, `te` |
| 中文（简体）, 日本語 | `zh-Hans`, `ja` |

Terminals don't lay out right-to-left text, so Arabic and Urdu show English here. Chinese, Japanese and the Indic scripts need a terminal font with their characters; their menus keep a Latin hotkey letter, as in `文件(_F)`.

The translations other than English and Finnish are machine-written and not yet reviewed by native speakers.
