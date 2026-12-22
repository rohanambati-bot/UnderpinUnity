# Jackpot

**[Play Game](https://rohanambati-bot.github.io/UnderpinUnity/)** · Opens directly in a WebGL 2 browser. The first load downloads about 50 MB.

A single-payline Unity 2D slot game using the artwork supplied for the [Underpin assignment](https://www.notion.so/Unity-Slot-Game-Assignment-246d48d8867b804198a1f4d3365cf67e). All credits are simulated and reset on reload.

## Run the WebGL build locally

From the repository root, run

```sh
python3 -m http.server 8000 --bind 127.0.0.1 --directory Build/WebGL
```

Open [localhost on port 8000](http://127.0.0.1:8000/) in a WebGL 2 browser. Use HTTP because browsers restrict local file loading. The uncompressed export works without configuring Brotli or gzip headers. Stop the server with Ctrl+C.

Start with 500 credits. Choose 10, 50 or 100 and press **Spin**. Watch the middle row between the gold markers. Only three identical center symbols pay. The cropped symbols above and below show the moving strip. When the balance reaches zero, **New Game** restores 500 credits.

| Three matching symbols | Gross award | At a 10 credit bet |
| --- | ---: | ---: |
| Red sevens | 24× | 240 |
| BAR | 16× | 160 |
| Bells | 12× | 120 |
| Cherries | 8× | 80 |

The bet is deducted once before the reels move. For example, three bells on a 10 credit spin leave 610 from a starting balance of 500. A pair leaves 490. The stake sizes follow the supplied GIF. The starting balance and multipliers are design choices. There are no bonus symbols, persistent balances or cash transactions.

## Implementation walkthrough

1. **Choose the result.** [SlotRound](Assets/Scripts/Rules/SlotRound.cs) validates affordability and rejects a second spin while a wager is pending. A single System.Random instance draws three independent indices from 0 through 3. This is a simulation PRNG. Under uniform independent draws, 4 of 64 outcomes win (6.25%). The theoretical average gross return is (24 + 16 + 12 + 8) / 64 = 93.75%. These are calculated values.
2. **Show the result.** [Reel](Assets/Scripts/Reel.cs) computes complete rotations plus the forward distance to the chosen stop. Five reusable tiles wrap behind a rectangular mask. A cubic easing curve ramps speed up and down. The reels stop 0.32 seconds apart, rebound briefly and snap to whole-symbol positions.
3. **Settle once.** [JackpotGame](Assets/Scripts/JackpotGame.cs) builds the canvas at runtime, locks input, drives all three reels from one clock and settles after the last stop. Settlement clears the wager so a repeated call cannot pay twice. The selected stake falls back to 10 if needed.

## Open, test and rebuild

Use Unity **6000.7.1f1** with Web Build Support. Open [Jackpot.unity](Assets/Scenes/Jackpot.unity) and press Play. The cabinet appears in Game view at runtime. SampleScene is the original template. The art used by the game lives in Assets/UI/Resources/Jackpot. Animation is procedural and the cabinet uses runtime UI elements. No external animation package, prefab or sound dependency is required.

Use Window → General → Test Runner and run EditMode and PlayMode separately. The EditMode tests inject known draws to check 64 ordered outcomes at each of three stakes, duplicate actions, unsupported bets and depleted credits. The PlayMode test checks the actual scene, control locking, center alignment and settlement for one random spin.

With the Web platform active, choose **Jackpot → Build WebGL**. The [editor build script](Assets/Editor/JackpotBuild.cs) exports the game to Build/WebGL. For a command-line build with Unity closed, run

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod JackpotBuild.Export -logFile build.log
```

Set UNITY to the Unity editor executable. Commit the generated Build/WebGL files with the source when publishing an updated version.

## Credits and assistance

The starting project was a Unity 2D template with empty gameplay folders. Underpin supplied the cabinet, lever, symbols, background and reference GIF. Only the used PNGs are included. No separate design document was present in the archive.

OpenAI Codex generated the gameplay code, runtime UI, animation, tests, editor build script and documentation, and ran the local development and verification commands. The walkthrough describes that implementation. The initial commit records the supplied project as found. No earlier Git history was present.

## Verification

Unity compiled and exported WebGL successfully on 22 December 2026. [Recorded test results](Verification/tests.csv) cover two EditMode tests and one PlayMode test. The first PlayMode attempt looked up the balance by its text instead of its object name. Giving it a stable name fixed the test. Both EditMode tests also passed again after the final export script change.

Browser checks over local HTTP covered wager selection, reels moving and stopping, nonmatching lines, a rapid double-click charged once, a zero-credit restart to 500, and a spin at 639 px window width. Winning payouts were checked with deterministic tests. On GitHub Pages, a 10-credit spin landed three bells and awarded 120 credits, bringing the balance from 500 to 610. The responsive CSS was applied directly to the export and added to the build script for future exports. The updated script compiled but the full export was not repeated after that CSS change. Mobile hardware and other browser engines are unverified.
