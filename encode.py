"""Record only the generated C# frames. No game files or external video input."""
import os
from pathlib import Path
import subprocess as sp
import shutil

def encoder():
    tool = shutil.which("ffmpeg")
    if tool:
        return tool
    import imageio_ffmpeg
    return imageio_ffmpeg.get_ffmpeg_exe()

def render():
    os.chdir(Path(__file__).resolve().parent)
    ff = encoder()
    reel = Path("out/Reel.exe").resolve()
    master = Path("out/wakebend.mp4")
    film = Path("out/reel.mp4")
    loop = Path("out/preview.webp")
    def encode(*args):
        sp.run([ff, "-nostdin", "-loglevel", "error", "-y", *args], check=True)
    def settings(width, crf, output):
        return ["-vf", f"scale={width}:-2:flags=lanczos", "-c:v", "libx264",
                "-threads", "4", "-crf", str(crf), "-preset", "fast",
                "-pix_fmt", "yuv420p", "-movflags", "+faststart",
                "-map_metadata", "-1", "-an", str(output)]
    with sp.Popen([str(reel), "1920", "pipe", "60"], stdout=sp.PIPE) as raw:
        try:
            sp.run([ff, "-nostdin", "-loglevel", "error", "-y", "-f", "rawvideo",
                    "-pixel_format", "bgr0", "-video_size", "1920x1080",
                    "-framerate", "60", "-i", "pipe:0",
                    *settings(1280, 19, master)], stdin=raw.stdout, check=True)
        finally:
            raw.stdout.close()
        if raw.wait() != 0:
            raise RuntimeError("Renderer failed")
    encode("-i", str(master), *settings(832, 25, film))
    encode("-ss", "0.65", "-t", "7.6", "-i", str(master), "-vf",
           "fps=15,scale=512:288:flags=lanczos", "-c:v", "libwebp_anim",
           "-lossless", "0", "-quality", "61", "-compression_level", "4",
           "-an", "-loop", "0", str(loop))
    for path in (master, film):
        info = sp.check_output([ff, "-nostdin", "-v", "error", "-xerror",
                                "-i", str(path), "-progress", "pipe:1", "-nostats",
                                "-f", "null", "-"], text=True)
        frames = [v for v in info.splitlines() if v.startswith("frame=")]
        if not frames or int(frames[-1].split("=")[1]) != 840:
            raise RuntimeError("Expected 14 s at 60 fps")
        print(path.name, path.stat().st_size, "bytes, decoded", frames[-1])
    print(loop.name, loop.stat().st_size, "bytes")

if __name__ == "__main__":
    render()
