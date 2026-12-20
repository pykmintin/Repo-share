# Screen Warmth 1.0.2

One slider adjusts the whole Windows desktop. At **70**, the app keeps the red channel, sets green to 55% and sets blue to zero. These are digital channel values. Physical light output depends on your panels. Pure blue text can disappear. Choose a lower setting for work that depends on colour.

## Get started on Windows 11 x64

1. Close older versions first. If you enabled login startup in an older folder, disable it there before moving. Keep a note of your preferred level.
2. Extract ScreenWarmth-1.0.2-x64.zip into a folder you plan to keep. Start ScreenWarmth.exe as a normal user. This unsigned app runs locally. It needs no subscription, network, service or elevation. Follow your device security policies. Compare Get-FileHash output with release/SHA256SUMS.txt from a trusted checkout or build the source yourself.
3. Compare Original and Amber 70 on a white page on each screen. Try a video too. Use the slider or arrow keys. Check HDR and graphics overrides if screens look different. Other colour utilities can compete with this desktop-wide effect.
4. Minimise or select Hide in tray to keep filtering. Find the sunset icon under the chevron by the clock. Click it or open the executable again to show the slider. **X restores colours and exits.**

## Everyday controls

- Right-click the tray icon to pause, resume, select amber, reapply or quit. Reapply explicitly takes over from another effect. If a different matrix is detected during normal use, the app leaves it alone on exit. A return to the captured starting colours can look like a display reset and trigger automatic reapplication. Pause first when switching colour tools.
- Settings offers hidden login startup and local daily hours. Both default off. The suggested 20:00–07:00 window crosses midnight. Select a nonzero level first. Manual changes last until the next detected boundary. Disabling the schedule preserves the current appearance. Leave the app running for automatic changes.
- Optional Ctrl+Alt+letter pauses or resumes. Leave Off on keyboards that use AltGr for that combination. A busy shortcut is retried about every 30 seconds. One copy runs per Windows user session.
- By default the app stores warmth.txt and settings.txt in %LOCALAPPDATA%\ScreenWarmth. For folder-local settings, create an empty portable.flag next to the executable **before launch** in a writable folder. Old folder-local preferences can be copied into an empty settings folder while stopped. Files are replaced individually. A forced stop may lose the last adjustment.
- To remove, turn off login startup, exit and remove the extracted folder and any shortcuts. If already moved, open shell:startup via Win+R and inspect ScreenWarmth-login.lnk before removing it. Remove only your own settings files if desired.

## If the window disappears

Open ScreenWarmth.exe again and check the taskbar. This dismisses unsaved settings edits. If still stuck, run **Turn off.cmd**. It waits for shutdown. The app asks the matching session to quit and can force-stop a hung instance only after checking its process marker and matching executable hash. An unverified or legacy copy may require manual exit. Check the executable path in Task Manager before ending it. If colours remain wrong, save your work and sign out and back in.

## Build and verify

Extract ScreenWarmth-1.0.2-source.zip. Keep ScreenWarmth.cs, Sun.ico and Build.cmd together in a fresh writable folder. Review them and double-click Build.cmd. The built-in x64 .NET Framework 4.x compiler produces ScreenWarmth.exe. The build runs --test without changing colours. It checks slider maths, schedule boundaries and basic form transitions. A passing self-test does not establish driver compatibility.

For a manual check, run at 70, minimise, reopen from a second launch, try Settings, close with X and verify both screens restore. Repeat with Turn off.cmd. Check wake and reconnect behaviour on your own hardware. The release targets x64 Windows 11. ARM, HDR, remote sessions and differing DPI may behave differently.

## Copy into an agent on your PC

> Help me set up Screen Warmth from https://github.com/pykmintin/Repo-share/tree/main/screen-warmth. Check Windows x64 and the local .NET Framework compiler. Review the source, icon and scripts. Use a fresh writable user folder. Run Build.cmd --quiet and check its exit code. Avoid elevation and security changes. Close older versions with me first. Tell me before changing colours. Start the app in my desktop session, compare Original and Amber 70 on each screen with me, test hide, reopen, X and Turn off.cmd. Wait for shutdown before relaunch. Leave startup, scheduling and hotkeys off unless requested. Show me the folder and how to remove it. Report any unverified steps.

MIT licence. See LICENSE.
