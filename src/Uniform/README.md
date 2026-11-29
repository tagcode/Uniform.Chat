# Uniform

**Uniform** is one package reference for the server packages; later ones join it:

- [Uniform.Matrix.Server](https://www.nuget.org/packages/Uniform.Matrix.Server): the [Matrix](https://matrix.org/) homeserver engine.
- [Uniform.Matrix.Hosting](https://www.nuget.org/packages/Uniform.Matrix.Hosting): layered settings, the option catalog, and session logs.
- [Uniform.Stun.Hosting](https://www.nuget.org/packages/Uniform.Stun.Hosting): the Uniform.Turn STUN and TURN server in a .NET host.

```bash
dotnet add package Uniform
```

All of them are MIT licensed.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change.
