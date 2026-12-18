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

### Build an Android APK

Open the project with **Unity 2019.4.21f1** and install the Android Build Support module (SDK/NDK and OpenJDK). Then select **Build → Android → Build Offline APK** in the Unity Editor. The output path is `Build/StandKnife-Offline.apk`.

The Unity Editor and Android build modules are required; this repository branch contains the build configuration and editor build script, not a prebuilt APK.

### Build in GitHub Actions (without installing Unity on the phone)

The workflow `Generate Unity Personal License` is an experimental phone-friendly helper. First add two repository Actions secrets: `UNITY_EMAIL` (your Unity account email) and `UNITY_PASSWORD` (your Unity account password). Do not put either value in source files or chat. Then open **Actions → Generate Unity Personal License → Run workflow**, select `offline-training`, and start it. If Unity still accepts this legacy Personal activation flow, the run will produce a `Unity-Personal-License-ULF` artifact. Download it, open the XML license file, and copy its complete contents into a new Actions secret named `UNITY_LICENSE`.

After that, open **Actions → Build offline Android APK → Run workflow**, select `offline-training`, and start the build. When it succeeds, download the `StandKnife-Offline-APK` artifact.

This activation helper relies on an older GameCI manual-activation flow. Unity no longer officially supports manual activation for Personal licenses, so it may fail even with correct credentials. It does not bypass Unity licensing. If activation fails, the build cannot proceed until a valid Personal license can be activated.
