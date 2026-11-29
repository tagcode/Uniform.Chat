# Uniform.Matrix.Video

**Uniform.Matrix.Video** has video for Matrix calls and messages in pure C#, with no native libraries: a VP8 decoder and encoder, and a WebM reader.

```bash
dotnet add package Uniform.Matrix.Video
```

## VP8

**`Vp8Decoder`** is ported from the reference decoder of [RFC 6386](https://www.rfc-editor.org/rfc/rfc6386), and decodes the VP8 test vectors exactly as libvpx does:

```csharp
Vp8Decoder decoder = new();
VideoFrame? picture = decoder.Decode(frame);   // I420, or null for a frame that is not shown
```

`Vp8Encoder` makes VP8 frames of I420 pictures, such as a camera's, with keyframes at an interval or on request:

```csharp
Vp8Encoder encoder = new(quantizer: 40);
byte[] frame = encoder.Encode(picture);
```

## WebM

**`WebmFile`** reads WebM files, as browsers and phones record them, into tracks and frames:

```csharp
WebmFile file = WebmFile.Parse(File.ReadAllBytes("clip.webm"));
WebmTrack video = file.Tracks.First(t => t.Kind == WebmTrackKind.Video);   // e.g. V_VP8
foreach (WebmFrame frame in file.Frames.Where(f => f.Track == video.Number)) decoder.Decode(frame.Data.Span);
```

## Licence

`MIT AND BSD-3-Clause`: the decoder is a port of the reference decoder, Copyright (c) 2010, 2011, Google Inc., under the BSD 3-clause licence, which the encoder builds on too. The licence and the [third-party notices](https://github.com/tagcode/Uniform.Chat/blob/main/THIRD-PARTY-NOTICES.md#vp8-reference-decoder) are in the package.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Matrix.Video/index.md).
