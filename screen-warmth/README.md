# Screen Warmth 1.0.4

A free Windows 11 x64 app for adjusting all your screens with one slider. It works offline and needs no account, subscription, driver or administrator access.

**[Download for Windows x64](https://github.com/pykmintin/Repo-share/releases/download/screen-warmth-v1.0.4/ScreenWarmth-1.0.4-x64.zip)** · [Source and build scripts](https://github.com/pykmintin/Repo-share/releases/download/screen-warmth-v1.0.4/ScreenWarmth-1.0.4-source.zip) · [Release notes and checksums](https://github.com/pykmintin/Repo-share/releases/tag/screen-warmth-v1.0.4)

## Start here

1. Download the **x64 ZIP** above. Right-click it, choose **Extract All** and keep the extracted files together in a folder you control.
2. Exit older copies first. Double-click **ScreenWarmth.exe** as a normal user. The first launch defaults to amber 70. The executable is unsigned. If Windows warns you, verify the download or review and build the source. Follow your device policy.
3. Drag left to cool the display or right for deeper amber. Use the arrow keys for small changes. Compare **Original**, **Medium** and **Amber 70** on a white page on each display.
4. Minimise or click **Hide in tray** to keep filtering. Click the sunset icon near the clock or run the executable again to reopen. **X restores colours and quits.**

Medium uses level 39 with 45% digital blue. At level 70 the app passes red through, scales green to 55% and sets digital blue to zero. Above 70 it reduces green further. This does not measure emitted light. Blue details may disappear. Use Original for colour-sensitive work. Check games, HDR, video and remote displays individually. Some output paths may bypass Windows desktop effects.

## Settings and tray

- Right-click the sunset for pause, resume, Original, Medium, Amber 70, reapply and exit. Look under the chevron by the clock if the icon is hidden.
- Settings offers sign-in startup, a daily schedule and a Ctrl+Alt+letter shortcut. All default off. Avoid combinations your keyboard uses for AltGr. A busy shortcut is retried about every 30 seconds.
- The suggested 20:00–07:00 window uses local time. Choose a nonzero level first. The app must be running. Manual changes last until the next detected boundary. Disabling the schedule keeps the current appearance.
- When another desktop colour effect is detected, Screen Warmth waits. It normally resumes after two clear checks, roughly three to six seconds. **Reapply** explicitly replaces a competing effect. It cannot restore another utility's settings. Pause before switching colour utilities.

## Recovery

Open ScreenWarmth.exe again and check the taskbar. Reopening dismisses unsaved settings edits. If the window is stuck, double-click **Turn off.cmd**. It asks the current user's instance to exit, then checks the process marker and executable hash before any forced stop. A forced stop can lose recent settings.

If an amber tint remains, reopen the app and use **Clear leftover warmth** from the tray only if you recognise the tint as unwanted. This asks for confirmation and clears only matrices matching a Screen Warmth level. Other apps can create identical colours. If that fails, check Task Manager for older instances and save your work before signing out.

For scripts run **Turn off.cmd --quiet** and wait for a zero exit code before relaunching. 2 indicates a startup or access error, 4 means the app could not confirm shutdown, and 5 means restoration or a clean exit could not be confirmed. Two concurrent launch and stop requests can finish in either order.

## Update or uninstall

Disable sign-in startup before moving the folder. Close the app and let it restore colours before updating. If an older 1.0.3 level-39 tint remains after an unclean exit, use its recovery controls before launching 1.0.4. Extract the new release into a fresh folder and re-enable startup if desired. If you moved first, inspect **shell:startup** from Win+R for the old ScreenWarmth-login.lnk shortcut.

Preferences live in **%LOCALAPPDATA%\ScreenWarmth**. On first use, missing preferences can migrate from warmth.txt and settings.txt beside the executable. For an older installation in another folder, copy only your own preference files beside the new executable before first run. To keep preferences in a writable app folder, create an empty **portable.flag** there before launching.

To uninstall, turn off startup, exit and remove the extracted folder and your shortcuts. Optionally remove only the app's preference files. No service is installed.

## Verify or build

In PowerShell in the download folder, run the following and compare the result with the SHA-256 printed on the release page.

```powershell
Get-FileHash .\ScreenWarmth-1.0.4-x64.zip -Algorithm SHA256
```

A checksum detects a mismatch. It does not authenticate the publisher. To build locally, extract the source ZIP into a fresh folder, review the files and double-click **Build.cmd**. It uses the Windows x64 .NET Framework 4.x compiler. The self-test uses simulated colours and real form controls. A passing result does not test physical displays. Local build hashes can differ.

## Copy this into an agent with access to your PC

> Help me set up Screen Warmth 1.0.4 for Windows x64. Use the pinned source at https://github.com/pykmintin/Repo-share/tree/screen-warmth-v1.0.4/screen-warmth and the matching 1.0.4 release guide. Fetch only ScreenWarmth.cs, Sun.ico, Build.cmd, Turn off.cmd and LICENSE from that commit. Review them and use a fresh writable folder. Run Build.cmd --quiet, wait for completion and check its exit code. Never bypass Windows security or elevate. Check for an older instance. Tell me before changing my displays or stopping a filter in use. Confirm both screens, hide, reopen and exit with me. Wait for shutdown before restarting. Leave optional settings off unless requested. Show me the folder, recovery controls and how to uninstall. Report any checks you could not make.

[MIT licence](LICENSE)
