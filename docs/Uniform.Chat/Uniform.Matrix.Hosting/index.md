---
title: Uniform.Matrix.Hosting
uid: Uniform.Matrix.Hosting.Article
---
# Uniform.Matrix.Hosting

**Settings and logging** for every app on the .NET generic host, registered with `builder.AddSettings()`, `builder.AddSessionLogging(directory, keep)` and `services.AddOptionSection<T>(configuration, section)`; folders follow the XDG base directories through [`AppDirectories`](xref:Uniform.Matrix.Hosting.AppDirectories).

## Settings

**[`SettingsStore`](xref:Uniform.Matrix.Hosting.SettingsStore)** adds two configuration layers: the application's settings file (`$XDG_CONFIG_HOME/<app>/settings.json`, where `<app>` is the host's application name in kebab case, e.g. `uniform-chat-terminal`) right after `appsettings.json`, so environment and command line still win, and an in-memory *applied* layer on top. Applying sets the top layer and reloads the configuration; saving merges into the file, clears those keys from the applied layer and reloads. Options read through `IOptionsMonitor<UiOptions>` change at once; the others are marked `[RestartRequired]` and read at start. Each application registers its option records with `AddOptionSection<T>`, and [`OptionCatalog`](xref:Uniform.Matrix.Hosting.OptionCatalog) lists their properties by reflection, with descriptions read from the XML documentation of each record's assembly, so the settings window and the API reference say the same. `[Secret]` options are not shown, saved or exported. [`SettingsEditor`](xref:Uniform.Matrix.Hosting.SettingsEditor) holds the window's edits and is tested without the UI.

## Logs

**[`FileLoggerProvider`](xref:Uniform.Matrix.Hosting.FileLoggerProvider)** writes one file per session, named by the app and the start time, such as `server-20261110-104027.log`, and prunes the oldest beyond the number kept. [`LogFiles`](xref:Uniform.Matrix.Hosting.LogFiles) lists and parses them: a line with time and level starts an entry, other lines (stack traces) continue it.

## Image orientation

**Phones** store a photo as the camera's sensor sees it and write how to turn it into the Exif orientation tag, 1 to 8, instead of turning the pixels. Decoders such as StbImageSharp and Avalonia's show the pixels as stored, so a photo taken upright shows on its side. [`ImageOrientation.Read`](xref:Uniform.Matrix.Hosting.Imaging.ImageOrientation.Read(System.ReadOnlySpan{System.Byte})) finds the tag in a JPEG's Exif segment, and [`ImageOrientation.Apply`](xref:Uniform.Matrix.Hosting.Imaging.ImageOrientation.Apply(System.Byte[],System.Int32,System.Int32,System.Int32)) turns and mirrors decoded 32-bit pixels to match. Three places use it: the server's thumbnails, which no longer carry the tag; the terminal client's image previews; and the Avalonia apps' pictures, through [`Pictures`](xref:Uniform.Chat.Avalonia.Services.Pictures), which scale a turned photo by its width as shown.

## Version and languages

**[`AppVersion.Describe`](xref:Uniform.Matrix.Hosting.AppVersion.Describe*)** names the running app and its version as people see it, such as `Uniform.Chat.Server 0.1.36 (6078a19)`: the release and the commit the build stamped in. The languages and plural rules the apps share are here too; see [Localization](xref:Uniform.Matrix.Localization.Article).
