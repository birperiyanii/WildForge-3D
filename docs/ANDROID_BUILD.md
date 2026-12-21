# Android APK build

The repository is configured to build an installable ARM64 Android APK with Unity 6.7.1f1.

## One-time Unity Personal license setup

GameCI requires a Unity Personal license activated locally once. Do not put credentials in source files or chat.

1. On a computer with Unity Hub, sign in to the Unity account used for this project.
2. Open Unity Hub > Preferences > Licenses > Add > Get a free Personal license and complete activation.
3. Copy the contents of the generated license file:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
4. In this GitHub repository, open Settings > Secrets and variables > Actions and add these repository secrets:
   - `UNITY_LICENSE`: the full contents of `Unity_lic.ulf`
   - `UNITY_EMAIL`: the Unity account email
   - `UNITY_PASSWORD`: the Unity account password
5. Sign out of Unity Hub after copying the Personal license file, as required by the GameCI activation guide.
6. Open Actions > WildForge Android APK > Run workflow and select the main branch.

Never commit the .ulf file or Unity account credentials.

## Build output

On a successful run, the workflow creates:

`build/Android/WildForge-0.1.0.apk`

It verifies that the APK exists and is non-empty, then uploads it as the `WildForge-Android-APK` Actions artifact. The artifact is currently retained for 30 days.

The first successful output will be an ARM64 debug-signed APK suitable for installation/testing. A production signing keystore and Play Store AAB are separate release tasks.

## Build scope

The build entry point creates a minimal bootstrap scene in the CI workspace, configures Android player settings, then runs the Unity Android build. The runtime bootstrap creates the initial test world. This does not imply that the full v1.0.0.3.3 feature set has already been implemented.

## Automatic GitHub Release delivery

After a successful build, the workflow also creates a GitHub prerelease tagged `v0.1.0-build.<run number>` and attaches the APK plus its SHA-256 checksum. No manual file upload is needed. The workflow needs `contents: write` permission for this release step.

The workflow can be started from **Actions → WildForge Android APK → Run workflow** after the three Unity Personal license secrets have been configured. The first run is a validation build; it does not mean the full legacy feature set is complete.
