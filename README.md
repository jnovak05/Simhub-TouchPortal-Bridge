This is a custom SimHub-to-Touch Portal bridge that watches live iRacing telemetry and automatically starts playing Spotify the moment you exit the car (such as returning to the garage, replay, or pits).

How It Works
Telemetry Detection: A custom C# plugin (SimHubTouchPortalBridge.dll) runs inside SimHub and checks data.GameInMenu along with active iRacing telemetry.

Local Socket Bridge: When your status shifts to "Out of Car", SimHub sends a JSON state update (sh_iracing_car_status) over a local TCP connection (127.0.0.1:12136) to Touch Portal, kept alive by a lightweight entry.tp plugin and background keep-alive loop.

Spotify Trigger: Inside Touch Portal's Events tab, an event set to When iRacing status becomes Out of Car fires a Play/Resume action for Spotify (either via Touch Portal's media/Spotify controls, a global media play key, or a quick hotkey/script).

Why It Is Useful
Zero Manual Fumbling: You can focus on driving, towing, or reviewing telemetry without reaching for a keyboard, mouse, or phone screen between stints.

Clean Cockpit Transitions: Music stays out of the way while you are focused in the car, then automatically kicks back in the moment you step out into the menus or garage.

Easy to Extend: Because it uses a standard state change in Touch Portal, you can pair the same "Out of Car" trigger with other actions—like unmuting voice chat, switching pages, or pausing Spotify again when you jump back into the seat.
![Simhub-TouchPortal-Bridge](assets/event.jpg)
![Simhub-TouchPortal-Bridge](assets/plugin.jpg)
![Simhub-TouchPortal-Bridge](assets/when.jpg)
