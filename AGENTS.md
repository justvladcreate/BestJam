# BestJam — agent rules

## Testing rules (must follow)

1. **Test only in the Unity Editor.** Editor Play mode / Edit mode tests only.
2. **Build a player only as a last resort.** No routine builds, no "just in case" builds.
3. **No meaningless test runs.** Do not launch the Editor just to check one trivial thing.
4. **Batch many checks into one Editor run.** Cover the whole flow in a single test run.
5. **Use screenshots.** Capture the Game view / runtime UI and inspect the images for visual problems.
6. **Testing must be invisible and silent for the user.**
   - Run Unity with `-batchmode` (no Editor window).
   - Mute audio (`AudioListener.volume = 0`; do not play test audio).
   - No popups, no focus stealing, no audible feedback.
   - Put screenshots/artifacts in `TestArtifacts/` (git-ignored).

## Practical workflow

- Add/extend PlayMode tests under `Assets/Tests/PlayMode`.
- Run the full suite in one command, for example:

  ```powershell
  Unity.exe -batchmode -projectPath <project> -runTests -testPlatform PlayMode -testResults TestArtifacts/playmode.xml -logFile TestArtifacts/playmode.log
  ```

- Inspect the XML result and the screenshots in `TestArtifacts/Screenshots/`.
- Fix real issues; do not re-run the same test repeatedly without a change.
- Visual checks: menu, settings, pause, HUD, loading (when possible).
- Functional checks: menu -> game -> pause -> resume -> menu, settings from menu/pause, input action presence, font filtering, panel scale.

## Visual/UI rules

- The game uses PT Mono / PT Serif SDF text; UI textures still use Point filtering.
- No blurry/non-integer UI scaling.
- No missing glyphs (Cyrillic text must render with the chosen fonts).
- Keep URP mobile settings light: no HDR, MSAA, shadows, or global post-processing unless explicitly needed.
