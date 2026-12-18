# StandKnife Source 0.1.5
You can rewrite it for your purposes.

- The game compiles and runs without errors.
- The source code is completely free.
- You can use this source code for your own purposes, such as rewriting it and creating your own project based on it.
- This is a Unity project, and you can download it here: unity.com/download. When you open the project, Unity Hub will automatically select the required editor version and offer to install it.

My contacts:

[Telegram](https://t.me/elyxorus)

[Discord](https://discord.gg/Tem6FESgpn)

[Telegram Channel](https://t.me/elyxLoader)

[Video Review](https://youtu.be/59EL9Og1qyk?si=q5ZrOAcbEDiOlBVe)

## Offline training fork

This branch is configured for a local, single-player training build:
- Starts in offline sandbox mode and does not connect to Photon.
- Uses the existing local player controller and weapon system.
- Automatically starts the endless target practice mode on the Polygon training arena.
- Keeps the source project's locally available inventory catalog available in sandbox mode.

## Android APK build

The project uses Unity **2019.4.21f1**. The repository includes an Android build script and a GitHub Actions workflow at **Actions → Build offline Android APK**. The workflow builds the APK in the cloud and uploads it as the **StandKnife-Offline-APK** artifact when successful.

### Unity license requirement

A valid Unity Personal license is required. Unity's current official process activates a Personal license by signing in through Unity Hub and choosing **Get a free personal license**. Unity does not support manual `.alf`/ `.ulf` activation for Personal plans, and the old automated manual-activation helper has therefore been removed.

This means the license file must first be created on a device where Unity Hub can be installed and signed into. A phone browser login to Unity ID alone does not create that license file. Do not put your Google password into GitHub Secrets or send it in chat.

Once a valid Unity license file has been obtained from Unity Hub, the cloud build can be configured with the required GitHub Actions secrets and run. No APK has been built or tested yet.
