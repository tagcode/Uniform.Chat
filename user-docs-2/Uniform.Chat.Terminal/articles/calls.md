---
title: Voice calls
uid: Uniform.Chat.Terminal.Calls.Article
---
# Voice calls

**Room → Call**, or `/call`, in a direct chat calls the other member; a ringback tone plays until they answer. The status bar follows the call, from `Call: Calling bob…` to `Call: In a call with bob  /mute /hangup`, and tells why it ended.

**An incoming call** shows `Call: bob is calling: /answer or /reject`, whichever room is open.

`/mute` mutes and unmutes the microphone. **Room → Hang up**, or `/hangup`, ends the call, or cancels one that rings.

**View → Audio test**, or `/audiotest`, plays your microphone back a second later, through the Opus codec of calls, and lists the microphones and speakers; closing it stops. Silence means the input is not a microphone. `Audio:Microphone` and `Audio:Speaker` in the [settings](xref:Uniform.Chat.Terminal.Settings.Article) choose others than the system's defaults.
