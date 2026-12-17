# Releasing I'm Hungry on Google Play

The game builds a signed Android App Bundle (`.aab`) in GitHub Actions, so a
release never needs Unity on your PC. The steps marked **(you)** need your
Google / GitHub accounts and only have to be done once.

## 1. Install the new Unity version (you)

The project now uses **Unity 2022.3.62f2**. It is the public 2022.3 release
with the fix for the Unity security issue CVE-2025-59489; Google Play warns
about apps built with older 2022.3 editors. Install it from Unity Hub
(Installs > Install Editor > Archive, or open `unityhub://2022.3.62f2/7670c08855a9`)
with **Android Build Support** (OpenJDK + SDK & NDK) and **WebGL Build Support**.
Opening the project upgrades nothing else.

## 2. Create the upload key (you)

Play signs the app for players with its own key (Play App Signing). You
sign uploads with an *upload key* that only you and GitHub know.

On Windows, in PowerShell (keytool comes with Unity's Android support):

```powershell
$kt = "C:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe"
& $kt -genkeypair -v -keystore upload.keystore -alias upload -keyalg RSA -keysize 2048 -validity 10000
[Convert]::ToBase64String([IO.File]::ReadAllBytes("upload.keystore")) | Set-Clipboard
```

keytool asks for a password and your name; remember the password. The last
line copies the keystore, base64 encoded, to the clipboard.

**Keep `upload.keystore` and its password somewhere safe (password manager or
backup drive). Never commit it: this repository is public.**

Add four repository secrets (GitHub repo > Settings > Secrets and variables >
Actions > New repository secret):

| Secret | Value |
|---|---|
| `ANDROID_KEYSTORE_BASE64` | paste the clipboard from above |
| `ANDROID_KEYSTORE_PASS` | the keystore password |
| `ANDROID_KEYALIAS_NAME` | `upload` |
| `ANDROID_KEYALIAS_PASS` | the same password (keytool uses one password by default) |

## 3. Build the .aab

GitHub > Actions > **Build and publish** > **Run workflow**, pick the branch,
set **Android build** to `aab`. When it finishes (about 20-30 minutes), download
the `ImHungry-android-<number>` artifact and unzip it: it holds `ImHungry.aab`.

Pushing a tag such as `v1.0.0` also builds the `.aab`.

The version name comes from Player Settings (`1.0.0`); the version code is the
workflow run number, so every build can be uploaded.

## 4. Play Console (you)

1. **Create app:** name "I'm Hungry", Game, Free. The package name is set by
   the first upload and can never change: it is `com.Novvator.im_hungry`.
2. **App content** (Policy > App content): fill in privacy policy
   (`https://novvator.github.io/ImHungry/privacy.html`), ads (none), app access,
   target audience, content rating, data safety. Suggested answers are in
   `store/listing.md`.
3. **Store listing:** text, icon, feature graphic and screenshots are in `store/`.
4. **Testing > Internal testing:** create a release, upload `ImHungry.aab`,
   accept Play App Signing, add yourself as a tester, install from the opt-in
   link and play through.
5. **Closed testing:** new personal developer accounts must run a closed test
   with at least 12 testers who stay opted in for 14 days before Production
   can be requested. Promote the internal build to a closed track, share the
   opt-in link with friends, wait 14 days.
6. **Production:** apply for production access (Dashboard), then promote the
   release.

## 5. Optional: upload from GitHub automatically

After the first manual upload, GitHub can upload new builds for you:

1. Google Cloud Console: create a service account and a JSON key.
2. Play Console > Users and permissions: invite the service account email with
   "Release to testing tracks" (and production if you want).
3. Add the JSON as the repository secret `PLAY_SERVICE_ACCOUNT_JSON`.
4. Run the workflow with **Android build** `aab` and **Play track** `internal`.
   Production uploads are created as drafts for you to review.

## 6. Leaderboard (optional, can ship in an update)

See `LEADERBOARD_SETUP.md`. The game works fully without it: Endless mode
keeps your best score on the device.

## Before each release

- Raise `bundleVersion` in Player Settings (e.g. 1.0.1) for a visible version bump.
- Play one single-finger stage, one two-finger stage and Endless on a phone.
- Check the back button (pause, menus, quit) and the settings window.
