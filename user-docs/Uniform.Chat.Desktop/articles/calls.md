---
title: Voice and video calls
uid: Uniform.Chat.Desktop.Calls.Article
---
# Voice and video calls

**Direct chats** have calls with the other person. When your homeserver has a LiveKit server, calls go through it, as Element X and Element Call make them; otherwise they go directly between the apps, as Element on the desktop and Element Classic make them. Both kinds ring here.

## Calling

**📞** in the direct chat's header calls; **📹** calls with video, on a device with a camera. A bar at the top of the window says *Calling…*, then shows the call's length once connected. Until then a ringback beep sounds every five seconds on the call's speaker, a phone's earpiece unless you chose another.

## Answering

**Answer** and **Decline** show in the bar, whichever room is open; for a video call the bar says *Incoming video call*, and **Answer with video** also sends your camera. Windows and Linux play a ring tone on the system's default speaker. In the background, a notification tells of the call. All your devices ring; answering on one stops the others.

## During a call

- **Mute** stops sending your voice; the bar says *muted*.
- **Microphone ▽** chooses the default, the built-in microphone, or a wired, USB or Bluetooth headset.
- **Speaker ▽** chooses the default, a phone's earpiece or loudspeaker, or wired, USB or Bluetooth headphones, headsets and speakers.
- **Hang up** ends the call, or cancels one that still rings.

The next call starts with the camera, microphone and speaker you chose, if they are there. A Bluetooth headset made for calls brings its microphone too. A Bluetooth speaker connected only for music plays the call as media; the phone's microphone hears it, so keep the volume moderate to spare the other side an echo.

The bar says *relayed* when the call goes through your server's relay (TURN), as when a firewall is in between, and *Reconnecting…* while the network is down. After the call, it tells for a few seconds why the call ended.

## Video

**The video** fills the screen, with your own camera small in a corner. **Chat** shows the rooms under a smaller call bar, and **Video** brings the full screen back.

**Camera ▽** lists your cameras, such as a phone's front and back ones, with a check by the one in use. *Turn camera off* at its end stops sending video until you turn it on again; the call goes on with voice.

The picture turns upright when either phone is held sideways. A phone that cannot keep up asks the other side for 320x240 at 10 frames per second, and for full quality again once it can.

On Linux, the webcam needs your user to have access to it, usually as a member of the `video` group. Windows shows the other side's video but does not send video yet.

## Permissions on phones

**Microphone** permission is asked at the first call, the camera's at the first video, and on Android 13 and later the notifications'. During a call a notification stays in the status bar, so the call goes on in the background.

## No sound

**Test audio…** in the settings tries the microphone and speaker without a call; see *Settings*.
