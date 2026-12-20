# Screen warmth for Windows

One slider adjusts the whole Windows desktop. Start at 70 for deep amber, then move left until text and images feel comfortable. This tool runs locally without accounts, subscriptions, telemetry or an internet connection. Startup, scheduling and shortcuts are opt-in.

## Portable edition

Extract ScreenWarmth-1.0.1-x64.zip to a writable folder you plan to keep. Close any older version, then double-click ScreenWarmth.exe. The executable is unsigned. Verify its SHA-256 against a trusted release checksum or build from the source edition. Respect Windows security warnings and device policies.

## Settings

Click Settings, then Save. All three features start off.

- Start hidden creates a shortcut for your Windows account. Look for the sunset in the notification area after sign-in. Turn this off before moving or removing the app.
- Daily hours use local 24-hour time. The suggested 20:00 to 07:00 window crosses midnight. The app must be running. It checks the time after wake. You can override the current state until the next boundary. Choose a nonzero level first.
- Choose Ctrl + Alt plus a letter to pause and resume while the app runs. If the combination conflicts with another app or your keyboard layout, change it or select Off.

## Build from source

1. On GitHub choose **Code → Download ZIP**. Extract the archive. Copy the entire screen-warmth folder somewhere writable, such as Documents. Use a 64-bit Intel or AMD Windows PC with .NET Framework 4.x. The preview targets Windows 11. ARM and 32-bit systems are untested.
2. Review ScreenWarmth.cs and Build.cmd or ask an agent to review them. Double-click **Build.cmd** once. Windows compiles the source locally and runs a self-test without applying a filter. If Windows blocks it, check the source and your device policy. Keep security protections enabled.
3. Close any previous version and pause other colour filters for an accurate comparison. Double-click **ScreenWarmth.exe**. For a shortcut, right-click it and choose **Show more options → Send to → Desktop (create shortcut)**. Keep the original folder in place.
4. Open a white page and move it between displays. Compare **Original** and **Amber 70**. Check a video too. Adjust physical brightness separately. If only one screen changes, check HDR and graphics driver colour overrides for that display. The app has one shared setting for all screens.

## Everyday controls

| Action | Result |
| --- | --- |
| Drag or use the arrow keys | Adjust warmth from 0 to 100 |
| Original | Return to the colours captured at launch |
| Amber 70 | Set red to 100%, green to 55% and blue to 0% |
| Minimise or Hide in tray | Keep filtering without a taskbar window |
| Click the tray icon or open the EXE again | Bring back the slider. Look under the chevron beside the clock if hidden |
| Right-click the tray icon → Pause / resume | Compare with the original without losing your setting |
| X or right-click → Restore colours and exit | Restore the launch colours and save the slider position for next time |

At 70 and above, the blue signal stays at zero and only green decreases. Pure blue details can disappear. Use a lower setting for colour-coded work. Percentages describe software channels. Actual light output depends on the panel. This is a convenience tool with no medical claims.

## If the window disappears

Open ScreenWarmth.exe again to bring the slider back. If it stays stuck, run the included Turn off.cmd from the portable folder or run ScreenWarmth.exe --off from the same folder. This asks that copy to exit and stops it after 2.5 seconds if needed. A forced stop can lose unsaved changes. Opening the slider again dismisses unsaved settings.

## Check before relying on it

Try hiding and reopening, pausing and resuming, then exiting and relaunching. Check sleep/wake and reconnect an external screen if you use one. If Windows resets the filter, move the slider to reapply it. Avoid changing other desktop colour effects while running. If colours stay wrong after an unexpected exit, save your work and sign out and back in.

To remove it, turn off sign-in startup, exit from the tray, then delete the shortcut and the folder. Settings live in warmth.txt and settings.txt beside the executable. If you already moved the app, use Win + R, enter shell:startup and remove only ScreenWarmth-login.lnk.

## Copy this into an agent with access to your PC

> Help me set up Screen warmth from my extracted source package. Check Windows architecture and the built-in .NET Framework compiler. Inspect the source and build script first. Use a fresh writable user folder and run Build.cmd with no administrator privileges. Verify the test exit code. If an older filter is active, help me close it before starting this one. Tell me before changing the screen colours. Open the app in my interactive session, guide me through comparing Original and Amber 70 on every monitor, and verify tray hide, reopen, pause, resume and exit. Ask me which level to keep. Leave startup and security settings alone. Show me the folder and how to remove it. Report anything you could not verify.

## For maintainers

Build.cmd uses the Windows x64 .NET Framework compiler. Run ScreenWarmth.exe --test and wait for exit code 0 to check the 101 slider positions, amber preset, pause, resume and reset without changing desktop colours. The test does not validate physical displays or the Explorer tray. For a new build use a fresh folder. Include Sun.ico alongside the source and Build.cmd. The test also covers daily and overnight time boundaries. See LICENSE for MIT terms.
