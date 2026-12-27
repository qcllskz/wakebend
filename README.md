# Wakebend · a 14-second chase-camera study

**Watch the full [60 fps reel](https://raw.githubusercontent.com/qcllskz/wakebend/main/reel.mp4)** · [Camera code](Chase.cs) · [Test log](checks.txt)

[![Chase view during a boost, drift and jump. Open for the full 60 fps run.](preview.webp)](https://raw.githubusercontent.com/qcllskz/wakebend/main/reel.mp4)

Watch the white point on the lower right. Its cyan trace is the applied camera mix; yellow marks when boost is held. In the full clip at **11.35 s**, boost returns before the previous move has finished. The boom picks up at **6.006 m** rather than snapping to the resting length. The retarget is continuous in position, not in velocity.

This is an original procedural test scene and C# controller created by **OpenAI Codex (AI)**. No external models, game assets, audio or captured gameplay. The film comes from a small CPU rasterizer, **not** a Unity editor capture, a shipped game or a device benchmark.

| In the full clip | What to watch |
| --- | --- |
| 01.10–03.64 | Pull back in 240 ms, hold, then recover over 840 ms. Distance and vertical field of view share one quintic envelope. |
| 03.70–05.60 | The car rotates 31.5° off course. The view follows the path tangent instead of copying body yaw or roll. |
| 06.50–07.70 | A synthetic 1.52 m jump. Eye and aim use different fractions of filtered lift. The horizon stays level. |
| 08.20–10.20 | Opposite drift. The right-hand HUD shows the previous 2.33 seconds of camera input and response. |
| 10.20–13.09 | Two boosts with 350 ms of release in between. The second ends at 12.25 s. |

### Controller

Use one `Chase` per camera. Supply elapsed seconds, the point on the floor, path heading in radians (+Z forward, +Y up), height above that point in metres, and the boost state for that interval. Apply the returned `Eye`, `Aim` and vertical FOV in degrees together. Reset on teleports. A caller may supply a safe horizontal boom cap. The controller retracts immediately and damps expansion. **The caller still has to compute clearance.** This study does not solve scene collision, full loops, network interpolation or hits.

The deterministic input tape runs at 240 Hz; the film samples it at 60 fps. Nominal durations are continuous-time parameters. Separate fixed-step tests land on the first sample at or after each endpoint. They also check heading wrap, boom limits, interruption and framing along the tape. Framing probes test 16:9 screen bounds, not arbitrary scenes or aspect ratios.

### Reproduce on Windows

From the repository directory in PowerShell (classic .NET Framework C# compiler, no package references):

```powershell
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force out | Out-Null
& $csc /nologo /optimize+ /out:out\Check.exe Chase.cs Line.cs Check.cs
.\out\Check.exe
& $csc /nologo /optimize+ /r:System.Drawing.dll /out:out\Reel.exe Chase.cs Line.cs Frame.cs Canyon.cs Car.cs Overlay.cs Reel.cs
.\out\Reel.exe 960 preview 1.25 4.6 7.1 11.45
```

For the silent MP4 and the shorter WebP loop, run `python encode.py` after compiling. Requires Python 3 and FFmpeg with libx264 and libwebp_anim on PATH (or imageio-ffmpeg). The encoder writes to `out/`. The desktop renderer draws the scene and its own overlay; it is not required to use or test the camera math.

[Apache-2.0](LICENSE)
