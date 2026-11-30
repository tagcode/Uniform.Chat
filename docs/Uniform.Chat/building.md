---
title: Building
uid: Uniform.Matrix.Building.Article
---
# Building

**`dotnet build`** builds the solution. Every library generates its XML documentation file, so a public member without a doc comment is a build warning. The desktop and Android apps have notes of their own: [Uniform.Chat.Desktop](xref:Uniform.Chat.Desktop.Article) and [Uniform.Chat.Android](xref:Uniform.Chat.Android.Article).

## Releasing

**A version tag** runs `.github/workflows/release.yml`; a tag with a suffix, such as `v0.2.0-alpha.1`, makes a prerelease:

```bash
git tag v0.1.0
git push origin v0.1.0
```

The workflow builds and tests, then:

1. packs the `Uniform.Matrix.*`, `Uniform.Stun.*`, `Uniform.MatrixRtc.*` and `Uniform.Turn` libraries, and the `Uniform` package that references the server ones, with the tag's version, and pushes them to NuGet.org;
2. publishes the desktop app, the terminal client, the server, the STUN and TURN server and the MatrixRTC authorization server for `linux-x64`, `linux-arm64`, `win-x64` and `win-arm64`, as self-contained single-file apps, each archived (`.tar.gz` for Linux, `.zip` for Windows) with the user guides;
3. builds the signed Android APK `uniform-chat-android-<version>.apk`, and the Debian packages;
4. creates a GitHub release with the archives, the APK, the packages and `SHA256SUMS.txt`;
5. for a release but not a prerelease: the apt index, the documentation on GitHub Pages, and the F-Droid repository.

## NuGet packages

**Trusted publishing** pushes the packages: the job exchanges GitHub's OIDC token for a short-lived NuGet API key, so no key is stored. It needs a [trusted publishing policy](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) on nuget.org for this repository and `release.yml`, and a `release` environment in the repository settings.

A library with code ported from others declares both licences, such as `MIT AND Apache-2.0`, and packs `THIRD-PARTY-NOTICES.md` and the other licence's text from `LICENSES/`: `Uniform.Matrix.Protocol.Crypto` (vodozemac), `Uniform.Matrix.Video` (the VP8 reference decoder) and `Uniform.MatrixRtc.Protocol` (LiveKit's protocol).

## Android

**The release key** signs the APK; Android installs an update only when it is signed with the same key. A local signed build takes the keystore and alias as properties, and the passwords from the environment, never the command line:

```bash
read -rs ANDROID_KEYSTORE_PASSWORD && export ANDROID_KEYSTORE_PASSWORD ANDROID_KEY_PASSWORD="$ANDROID_KEYSTORE_PASSWORD"
dotnet publish src/Uniform.Chat.Android -c Release -p:Version=0.1.0 \
  -p:AndroidSigningKeyStore=$HOME/uniform-chat-release.keystore -p:AndroidSigningKeyAlias=uniform-chat
```

The version code is major × 10000 + minor × 100 + patch, so `0.2.1` is 201; it must grow with every release the stores get.

`fastlane/metadata/android/en-US/` is the store listing, in the layout F-Droid and IzzyOnDroid read: the title, the short and full description, the icon, screenshots, and a changelog per version code, such as `changelogs/201.txt`, added before tagging.

## Debian packages

**`packaging/linux/build-deb.sh`** packages the five Linux apps for `amd64` and `arm64`, self-contained like the archives:

| Package | Installs |
|---|---|
| `uniform-chat` | The desktop app in `/opt/uniform-chat/desktop`, the command `uniform-chat`, a menu entry and an icon |
| `uniform-chat-terminal` | The terminal client in `/opt/uniform-chat/terminal`, the command `uniform-chat-terminal` |
| `uniform-chat-server` | The server in `/opt/uniform-chat/server`, the command `uniform-chat-server`, and the system service `uniform-chat-server` run by the user `uniform-chat`, off until enabled; settings in `/etc/uniform-chat-server`, data in `/var/lib/uniform-chat-server` |
| `uniform-stun-server` | The STUN and TURN server in `/opt/uniform-chat/stun`, the command `uniform-stun-server` |
| `uniform-matrixrtc-server` | The MatrixRTC authorization service in `/opt/uniform-chat/matrixrtc`, the command `uniform-matrixrtc-server` |

A prerelease's version gets a tilde, so that it sorts before its release: `0.2.0-rc.1` is `0.2.0~rc.1`. A local package is built from a published app:

```bash
packaging/linux/build-deb.sh server publish/uniform-chat-server-0.2.0-linux-x64 0.2.0 linux-x64 out
```

**The releases are the apt repository**, with no other hosting. `packaging/linux/build-apt-index.sh` gives each release an index as its assets: `Packages` lists its own packages and, from the previous release's index, those of all earlier releases; `Release` has the hashes, `InRelease` and `Release.gpg` sign it, and `uniform-chat-archive-keyring.gpg` is the public key. apt reads the suite `latest/download/` of `https://github.com/tagcode/Uniform.Chat/releases/`, which GitHub serves from the newest release, and fetches each package from `download/<tag>/`, so earlier versions install as long as their releases exist. Prereleases have packages but are not in the index.

## GitHub Pages and F-Droid

**[tagcode.github.io](https://github.com/tagcode/tagcode.github.io)** serves both, updated in one commit that replaces the repository's history, so dropped APKs and old documentation don't make it grow; its other files stay.

| Address | Content |
|---|---|
| `https://tagcode.github.io/Uniform.Chat/docs/` | This developer site, with the API reference |
| `https://tagcode.github.io/Uniform.Chat/user-docs/` | The user guides; each in its folder of `user-docs/`, such as `Uniform.Chat.Server/` |
| `https://tagcode.github.io/fdroid/repo` | The app's F-Droid repository |

Each release replaces the previous documentation. [fdroidserver](https://f-droid.org/docs/Setup_an_F-Droid_App_Repo/) builds the F-Droid repository from the APK, the store listing and the app's entry in `fdroid/metadata/rip.uniform.chat.yml`, and signs its index. It keeps only the newest version, as the site's space is limited, and leaves out prereleases, which share their release's version code. Users add it by scanning or tapping the link on its page, which carries the key's fingerprint.

## Keys and secrets

**Repository secrets** hold the keys; the workflow writes keystores to the runner's temporary folder and deletes them after the build. A missing secret skips its step only.

| Secret | Value | Without it |
|---|---|---|
| `NUGET_USER` | The nuget.org user name | No NuGet packages |
| `ANDROID_KEYSTORE_BASE64` | The release keystore, from `base64 -w0 ~/uniform-chat-release.keystore` | No APK |
| `ANDROID_KEY_ALIAS` | Its alias, such as `uniform-chat` | |
| `ANDROID_KEYSTORE_PASSWORD`, `ANDROID_KEY_PASSWORD` | The keystore's and the key's passwords | |
| `APT_GPG_PRIVATE_KEY` | The apt signing key, `uniform-chat-apt-key.asc` | Packages, but no apt index |
| `APT_GPG_PASSPHRASE` | Its passphrase | |
| `FDROID_KEYSTORE_BASE64` | The F-Droid repository keystore, from `base64 -w0 ~/uniform-chat-fdroid.keystore` | No F-Droid update |
| `FDROID_KEY_ALIAS` | Its alias, such as `fdroid-repo` | |
| `FDROID_KEYSTORE_PASSWORD` | The keystore's password, which the key shares | |
| `PAGES_TOKEN` | A fine-grained token for `tagcode/tagcode.github.io` only, with *Contents: Read and write* | Nothing on GitHub Pages |

Each key is created once, outside the repository, and kept backed up: a new release key makes users uninstall the app to get updates, a new apt key makes them add the repository again, and so does a new F-Droid key, which they trust by its fingerprint. The tools ask for the passwords:

```bash
keytool -genkeypair -keystore ~/uniform-chat-release.keystore -alias uniform-chat -keyalg RSA -keysize 4096 -validity 10000 -dname "CN=Uniform Chat"
gpg --quick-generate-key "Uniform Chat packages <tagcode@users.noreply.github.com>" rsa4096 sign never
gpg --armor --export-secret-keys "Uniform Chat packages" > uniform-chat-apt-key.asc
keytool -genkeypair -keystore ~/uniform-chat-fdroid.keystore -alias fdroid-repo -keyalg RSA -keysize 4096 -sigalg SHA256withRSA -validity 10000 -dname "CN=Uniform Chat F-Droid repository"
```
