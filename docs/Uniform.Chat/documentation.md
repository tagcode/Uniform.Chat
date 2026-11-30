---
title: Documentation
uid: Uniform.Matrix.Documentation.Article
---
# Documentation

**DocFX** is a local tool pinned in `dotnet-tools.json`. Each site builds into its own `_site/`, and the API reference into `docs/api/`; git ignores both. `--serve` also hosts a site at <http://localhost:8080>, and `--warningsAsErrors`, as the release uses, fails on broken links and missing uids.

```bash
dotnet tool restore
dotnet docfx docs/docfx.json --serve
dotnet docfx user-docs/docfx.json --serve
```

## User guides

**`user-docs/`** is one site with a guide per app, in a folder named after its project: `Uniform.Chat.Desktop`, `Uniform.Chat.Terminal`, `Uniform.Chat.Android`, `Uniform.Chat.Server`, `Uniform.Stun.Server` and `Uniform.MatrixRtc.Server`. The root `toc.yml` makes each guide a navbar item, and each folder's `toc.yml` its sidebar, which starts with the guide's `index.md` as *Introduction*. Every release archive carries the whole site as its `docs` folder, and GitHub Pages serves it.

The Android guide has its own front page, installing page and policies, and includes the rest from the desktop guide, as it is the same app. Those shared pages name other pages in plain text, as an xref would lead Android's readers into the desktop guide. Text that several guides need, such as how encryption, the recovery key and verification work, is written once in `user-docs/Uniform.Matrix.Core` and included with `[!include[](../../Uniform.Matrix.Core/encryption.md)]`; `docfx.json` leaves it out as a page.

`Uniform.Matrix.Docs.Tests` checks the front matter of every article, and that the settings tables of the terminal client and the three servers list exactly the options the code registers, with their defaults.

## Theme

All sites use DocFX's built-in `statictoc` template, which writes the table of contents into every page, so the guides also work opened from disk. `theme/` holds only what differs from it, as each `docfx.json` layers it on top (`"template": [ "statictoc", "../theme" ]`): the logo, `logo_blue.svg` (the source of the logo and app icons), the favicon, `styles/main.css` with the dark look, and `styles/main.js` with the table of contents highlighting. The top of `main.css` also keeps a few styles of the older DocFX version the theme was made with; when upgrading DocFX, rebuild and look at the sites, as files of the built-in template change under it.
