# Uniform.MatrixRtc

**Uniform.MatrixRtc** is an SFU client in pure C#, for MatrixRTC calls:

```bash
dotnet add package Uniform.MatrixRtc
```


- `SfuRoom` joins a room over the SFU's signalling, publishes the microphone and camera, and receives the others' tracks, over WebRTC connections of Uniform.Matrix.WebRtc.
- `FrameCryptor` encrypts and decrypts frames end to end, as the SFU's clients and Element Call do.
- `SfuMedia` puts a call's rooms and keys together as one media connection.
- `MatrixRtcAuthorizationClient` exchanges a Matrix OpenID token for the SFU's URL and an access token, at a homeserver's MatrixRTC authorization service, such as lk-jwt-service.
- `SfuRoomService` calls the SFU's room service over Twirp, such as to create a call's room.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.MatrixRtc/index.md).
