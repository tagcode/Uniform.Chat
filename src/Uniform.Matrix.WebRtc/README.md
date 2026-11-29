# Uniform.Matrix.WebRtc

**Uniform.Matrix.WebRtc** is the subset of WebRTC that a 1:1 call needs, in pure C#: SDP, ICE, DTLS-SRTP and RTP, with Opus audio and VP8 video both ways and RTCP feedback. It works with browsers, Element and LiveKit's SFU. DTLS uses BouncyCastle, and STUN and TURN come from [Uniform.Stun](https://www.nuget.org/packages/Uniform.Stun).

```bash
dotnet add package Uniform.Matrix.WebRtc
```

## A connection

**`AudioPeerConnection`** puts the layers together: the caller offers, the callee answers, both trickle their candidates to the other, and both connect.

```csharp
await using AudioPeerConnection caller = new(), callee = new();
caller.CandidateGathered += candidate => callee.AddRemoteCandidate(candidate.ToString());
callee.CandidateGathered += candidate => caller.AddRemoteCandidate(candidate.ToString());
callee.AudioReceived += packet => Play(decoder.Decode(packet.Payload));

string answer = callee.AcceptOffer(caller.CreateOffer());
caller.AcceptAnswer(answer);
await Task.WhenAll(caller.ConnectAsync(), callee.ConnectAsync());
await caller.SendAudioAsync(encoder.Encode(frame));
```

`CreateOffer(video: true)` adds video, sent with `SendVideoAsync` and received through `VideoReceived`. Nothing here knows about Matrix; [Uniform.Matrix.Calls](https://www.nuget.org/packages/Uniform.Matrix.Calls) builds calls on it.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Matrix.WebRtc/index.md).
