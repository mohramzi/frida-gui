# Android Spawn — Desktop GUI for ADB + Frida

> A Windows desktop application (C#) run in **Windows** only to interact with an unlocked Android device using ADB and Frida — view devices/apps, install Frida, start/stop frida-server, spawn/attach to apps, install/uninstall apps, reboot, and more.
---

# How it works
- Paste or write the script you want to use when spawning or attaching. The script in the Script tab is saved as `frida.js` in the app’s folder and used to run Frida. Frida logs and logcat output appear in the Logs tabs.
- Install `7-Zip` to extract .xz files from Frida.
- Download `Android SDK Platform Tools` and `Android Build Tools`, as well as `apktool` and `uber-apk-signer`. Place them under `platform-tools`, `build-tools`, and `apk-tools` (for apktool & uber-apk-signer). This is now automated
- If you plan to sign the APK, generate a `.keystore` first, then proceed with signing.

Many APKs are now protected/obfuscated. If that’s the case, this tool may not be able to patch them with Frida Gadget.

**This is not new. I just want to visualize ADB/Frida process instead of writing command in Windows console.**

## Table of Contents
- [What it does](#what-it-does)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation (Windows)](#installation-windows)
- [Quick start / Typical workflow](#quick-start--typical-workflow)
- [Manual commands (reference)](#manual-commands-reference)
- [Security & privacy](#security--privacy)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [Credits](#credits)
- [License](#license)

## What it does
Android Spawn is a Windows desktop GUI that wraps common **ADB** and **Frida** operations so you can quickly inspect and interact with apps on an unlocked Android device. It streamlines tasks like installing Frida on host/device, listing installed or running apps, spawning or attaching to processes, and basic device management (reboot, fastboot, install/uninstall).

## Features
- Detect connected Android devices (ADB)
- View **Device info**
- Install/update **Frida** on:
  - local Windows host (helper)
  - Android target device (push and start `frida-server`)
- Start / Stop `frida-server` on device
- List **All apps** and **All running apps**
- Install APK to device
- Uninstall app
- Spawn app (so Frida can hook)
- Attach Frida to running process
- Start / Close app
- Reboot device and reboot to fastboot
- Simple GUI workflow — no CLI knowledge required
- Icons used are free from Icons8 (attribution below)
- And many more

## Prerequisites
- Windows 8 / 10 / 11
- Required .NET10 Desktop Runtime
- Python & PIP
- ADB (Android Debug Bridge) available in PATH or configured in app settings
- An unlocked Android device with:
  - Developer Options enabled
  - USB debugging enabled (ADB authorized)
  - Rooted shell for full frida-server capabilities
- USB cable and OEM drivers

> The app can help install Frida and push/start `frida-server`, but manual steps are also supported (see Manual commands).

## Installation (Windows)
1. Download the latest release from the repo Releases page or build from source.
2. Extract the ZIP (if provided) and run the executable/installer.
3. If ADB is not in PATH place `adb-platform` folder next to the app.
4. Connect your Android device and authorize ADB when prompted.

## Quick start / Typical workflow
1. Connect device via USB, enable USB debugging and authorize the host.
2. Open the app — verify the device under **Device info**.
3. Use **Install latest Frida (local)** to ensure the host has Frida tooling (if implemented).
4. Use **Install latest Frida (device)** to push matching `frida-server` for device CPU ABI.
5. **Start frida-server** on the device.
6. Use **Get all apps** / **Get all running apps** to inspect processes.
7. Select an app and choose **Spawn**, **Attach**, **Start/Close app**, **Install app**, or **Uninstall app**.

## Manual commands (reference)
If you prefer manual commands, here are common ones. Replace placeholders as needed.

### Check device
>`adb devices`
>
>`adb -s <device_serial> shell getprop ro.product.model`

### Install frida on host (Windows) — example using pip
python -m pip install --upgrade pip
python -m pip install --upgrade frida-tools frida


### Find device architecture

>`adb shell getprop ro.product.cpu.abi`

or

>`adb shell uname -m`


### Push frida-server to device & set permissions
1. Download matching `frida-server` for device architecture from Frida releases.
2. Push and set executable:


>`adb push frida-server /data/local/tmp/frida-server`
>
>`adb shell "chmod 755 /data/local/tmp/frida-server"`


### Start frida-server

>`adb shell "/data/local/tmp/frida-server &"`

or, if required:

>`adb shell su -c "/data/local/tmp/frida-server &"`


### List installed packages

>`adb shell pm list packages`

### List running processes

>`adb shell ps -A # or just "ps"` depending on Android version
>
>`adb shell ps | grep <package>

### Start / Spawn / Kill apps

>`adb shell am start -n com.example.app/.MainActivity`
>`adb shell am force-stop com.example.app`

### Install / Uninstall


>`adb install -r path/to/app.apk`
>`adb uninstall com.example.app`


### Reboot / Bootloader (fastboot)

>`adb reboot`
>
>`adb reboot bootloader`

## Security & privacy
- Requires physical access and ADB debugging enabled. Do **not** connect to devices you do not own or do not have explicit permission to test.
- Running `frida-server` exposes processes to instrumentation — only run on authorized devices.
- The app does not collect device data by default. If telemetry is added, it will be documented.

## Troubleshooting
This app works only on **unlocked device with rooted shell** and tested using https://github.com/KernelSU-Next/KernelSU-Next + physical device (not emulator) with Android 15
- **Device not detected**: enable USB debugging, accept ADB prompt on phone, install drivers.
- **ADB not found**: add `adb.exe` to PATH or configure app settings.
- **frida-server fails**: ensure binary matches CPU ABI, has executable permission; root may be required for certain tasks. Use this tool to install/upgrade Frida. It will choose the correct CPU ABI.
- **Cannot attach**: app may be protected or `frida-server` lacks privileges. Try a rooted device.

## Contributing
Contributions welcome:
1. Fork the repo
2. Create a branch `feature/...` or `fix/...`
3. Open a PR with a clear description and screenshots for UI changes
4. Add tests when applicable

## Credits
- Frida: https://frida.re
- Android SDK / ADB: https://developer.android.com/tools/releases/platform-tools
- Android Build Tools: https://developer.android.com/tools/releases/build-tools
- FastColoredTextBox: https://github.com/PavelTorgashov/FastColoredTextBox (Embedded directly because of dotnet incompatibility)
- APK Tools https://github.com/iBotPeaches/Apktool
- Uber APK Signer https://github.com/patrickfav/uber-apk-signer
- SharpCompress https://github.com/adamhathcock/sharpcompress
- Icons: https://icons8.com

## License
This project is licensed under the Apache License 2.0. See LICENSE in the repo for details.
