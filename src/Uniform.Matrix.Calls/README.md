# Uniform.Matrix.Calls

**Uniform.Matrix.Calls** has Matrix 1:1 voice and video calls for the [Uniform.Matrix.Client](https://www.nuget.org/packages/Uniform.Matrix.Client) engine, of two kinds:

- `RtcCall`: MatrixRTC calls through an SFU, as Element X and Element Call make them, over [Uniform.MatrixRtc](https://www.nuget.org/packages/Uniform.MatrixRtc).
- `LegacyCall`: calls of `m.call.*` events, directly between the apps, as Element on the desktop and Element Classic make them.

Media goes over [Uniform.Matrix.WebRtc](https://www.nuget.org/packages/Uniform.Matrix.WebRtc), voice through [Uniform.Matrix.Audio](https://www.nuget.org/packages/Uniform.Matrix.Audio), and video through [Uniform.Matrix.Video](https://www.nuget.org/packages/Uniform.Matrix.Video).

```bash
dotnet add package Uniform.Matrix.Calls
```

## Calls

**`CallService`**, beside the client engine, places MatrixRTC calls when the homeserver has an SFU, and legacy calls otherwise, and raises `IncomingCall` for calls to this user:

```csharp
builder.Services.AddSingleton<CallService>();
// …
calls.Devices = () => AudioDevices.ForThisPlatform(microphone, speaker);
calls.IncomingCall += call => ShowRinging(call);
VoiceCall call = await calls.PlaceVideoCallAsync(roomId);
```

Both kinds are a `VoiceCall`: `AnswerAsync` or `AnswerWithVideoAsync` answers one that rings.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Matrix.Calls/index.md).
