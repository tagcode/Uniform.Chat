---
title: Uniform.Matrix.Protocol.Client
uid: Uniform.Matrix.Protocol.Client.Article
---
# Uniform.Matrix.Protocol.Client

**[MatrixClient](xref:Uniform.Matrix.Protocol.Client.MatrixClient)** wraps one homeserver and one session, split into partial files by spec area; each endpoint is one method that sends a request and returns its response record. The caller owns the [`HttpClient`](xref:System.Net.Http.HttpClient), so the client works with [`IHttpClientFactory`](xref:System.Net.Http.IHttpClientFactory), custom handlers and test stubs.

Every request goes through one private `SendAsync`, which:

1. adds the bearer token on authenticated endpoints, and refuses to send without a login;
2. percent-escapes path segments such as room IDs (`!abc:server`), aliases (`#room:server`) and event IDs;
3. serializes the body with [MatrixJson.Options](xref:Uniform.Matrix.Protocol.Core.MatrixJson.Options);
4. retries rate-limited requests, and turns other failures into exceptions; see [Errors](xref:Uniform.Matrix.Protocol.Client.Errors.Article).
