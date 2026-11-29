# Uniform.Matrix.Audio

**Uniform.Matrix.Audio** has voice audio for Matrix calls: 20 ms voice frames from a microphone and to a speaker over [NAudio](https://github.com/naudio/NAudio), with ALSA on Linux and WASAPI on Windows, and Opus encoding and decoding with [Concentus](https://github.com/lostromb/concentus) in pure C#. Also playing audio files and messages: WAV, MP3, FLAC, Ogg Opus and Ogg Vorbis, all decoded in C#.

```bash
dotnet add package Uniform.Matrix.Audio
```

## Audio test

**`VoiceLoopback`** plays the microphone back through Opus a second later, to test the microphone and speaker:

```csharp
using Uniform.Matrix.Audio;

IAudioDevices devices = AudioDevices.ForThisPlatform() ?? throw new PlatformNotSupportedException();
using VoiceLoopback loopback = new(devices, TimeSpan.FromSeconds(1));
loopback.Start();
Console.ReadLine();
```

## Voice frames

**`MicrophoneFrames`** delivers 960-sample frames from any NAudio `IWaveIn`, and `VoiceEncoder` and `VoiceDecoder` turn them into Opus packets and back:

```csharp
VoiceEncoder encoder = new();
VoiceDecoder decoder = new();
byte[] packet = encoder.Encode(frame);
short[] played = decoder.Decode(packet);
```

## Audio files

**`AudioFile`** decodes a file, such as a voice message, and `AudioClipPlayer` plays it:

```csharp
using Uniform.Matrix.Audio.Decoding;

AudioClip clip = await AudioFile.DecodeFileAsync("voice.ogg");
await using AudioClipPlayer player = new(devices.OpenMediaSpeaker);
await player.PlayAsync(clip);
```

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Matrix.Audio/index.md).
