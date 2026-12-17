# Playing a build without opening Unity

Every push to `claude_start`, `start_new` or a `claude/...` branch builds the game on GitHub Actions
(`.github/workflows/build.yml`). You can also start it by hand from the
**Actions** tab: pick **Build and publish**, then **Run workflow**.

- **Browser (WebGL):** published to https://novvator.github.io/ImHungry/
  Works on desktop (the mouse acts as your finger) and in a phone browser
  (real touch, including two-finger stages).
- **Android:** only built when you start the run by hand and set **Android
  build** to `apk` (to install on a phone) or `aab` (for Google Play), or when
  a `v*` tag is pushed. Open the finished run in the Actions tab and download
  the `ImHungry-android-<number>` artifact. To install the `.apk`, unzip it and
  allow "install unknown apps" for your browser or file manager. Releasing to
  Play is described in `RELEASE.md`.

The first build takes 20-40 minutes because Unity imports every asset from
scratch. Later builds reuse the cached `Library` folder, so a push usually
takes about 10-15 minutes (most of that is Unity compiling the WebGL player).

## One-time setup

### 1. Unity license secrets

Unity has to be activated inside the build machine, which needs your Unity
account. A free Personal license is fine.

1. On your PC, open Unity Hub, sign in, and make sure a Personal license is
   active (Hub > Settings > Licenses > Add > Get a free personal license).
2. Open the license file in a text editor:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
3. On GitHub go to the repo **Settings > Secrets and variables > Actions >
   New repository secret** and add three secrets:
   - `UNITY_LICENSE`: the entire contents of `Unity_lic.ulf`
   - `UNITY_EMAIL`: the email of your Unity account
   - `UNITY_PASSWORD`: its password (if you sign in to Unity with Google or
     Apple, set a password at id.unity.com first)

### 2. GitHub Pages

Pages serves the `webgl-build` branch (Settings > Pages > Source: Deploy from a
branch, `webgl-build`, `/ (root)`). Each build force-pushes the newest WebGL
player there, together with `privacy.html` (the privacy policy linked from the
game's settings and the Play listing).

## Mouse support

`Assets/TouchInput.cs` wraps `Input.touches`: real touches are used when there
are any, otherwise the left mouse button is reported as finger 0. All touch
scripts read `TouchInput.touches`, so the same code works on phones, in the
browser and in the Editor's Game view. Two-finger stages need a real touch
screen.

## Browser page

The WebGL build uses the `Portrait` template in `Assets/WebGLTemplates/`. It
shows a phone-shaped (9:20) canvas that fits the window and renders it at 2400
pixels tall. To check other screen shapes add `?aspect=9:16` (older phones) or
`?aspect=3:4` (tablets) to the URL. All canvases use "Scale With Screen Size"
(Expand), so the layout fits any shape.
