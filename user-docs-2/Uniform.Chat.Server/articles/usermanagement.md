---
title: Accounts
uid: Uniform.Chat.Server.UserManagement.Article
---
# Accounts

## Registration

**Registration** is disabled at first, so nobody can create an account by themselves; the dashboard's [Users window](xref:Uniform.Chat.Server.Dashboard.Article#users-window) creates accounts anyway. To let people register, start the server with registration open, or with tokens, or change `Server:Registration` in the settings window:

```bash
./uniform-chat-server --Server:Registration=Open
./uniform-chat-server --Server:Registration=Token --Server:RegistrationTokens=let-me-in
```

People then choose *Create account* in a client that takes a homeserver address, such as the Uniform Chat apps or Element, and give the token with `Token`. Close registration again when they are done.

`Server:TermsUrl` and `Server:PrivacyPolicyUrl` name terms of service and a privacy policy that new users must accept; registering shows their links. Raise `Server:PoliciesVersion` when the documents change.

Registration works without a client too:

```bash
curl -X POST http://localhost:8008/_matrix/client/v3/register \
  -H 'Content-Type: application/json' \
  -d '{"username":"alice","password":"choose-a-password","auth":{"type":"m.login.dummy"}}'
```

With `Token`, the `auth` is `{"type":"m.login.registration_token","token":"let-me-in"}`. The new user is `@alice:` and the server name, and their display name starts out as their user name.

## Connecting clients

**Clients** log in with the full user ID, such as `@alice:localhost`, and the homeserver address `http://localhost:8008`. In Element, edit the homeserver on the sign-in page; the terminal client takes `--Matrix:Homeserver`:

```bash
./Uniform.Chat --Matrix:UserId=@alice:localhost --Matrix:Homeserver=http://localhost:8008
```

Without an address, clients find the server from the user ID, at `https://<server name>/.well-known/matrix/client`. That needs a real server name, HTTPS and `Server:PublicBaseUrl`; see [Serving on the internet](xref:Uniform.Chat.Server.Internet.Article).

## Deleting accounts

**Users** delete their own account in their client, with their password. The account is deactivated: the user leaves every room, their display name and avatar are cleared, every device is logged out, and the password stops working. The user ID stays taken, so nobody can register it and pose as them. Their messages stay in the rooms.

The dashboard's Users window deactivates and reactivates accounts too.
