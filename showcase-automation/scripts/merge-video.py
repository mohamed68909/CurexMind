import os
import sys
import subprocess

# Ensure stdout handles UTF-8 on Windows
if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8")

OUTPUT_DIR = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "output"))

def get_ffmpeg_path():
    try:
        import imageio_ffmpeg
        return imageio_ffmpeg.get_ffmpeg_exe()
    except Exception:
        import shutil
        return shutil.which("ffmpeg")

def merge_pair(video_name, audio_name, output_name):
    video_path = os.path.join(OUTPUT_DIR, video_name)
    audio_path = os.path.join(OUTPUT_DIR, audio_name)
    final_output = os.path.join(OUTPUT_DIR, output_name)

    if not os.path.exists(video_path):
        print(f"[!] Video not found: {video_name}")
        return
    if not os.path.exists(audio_path):
        print(f"[!] Audio not found: {audio_name}")
        return

    ffmpeg = get_ffmpeg_path()
    if not ffmpeg:
        print("[!] Full FFmpeg binary not found.")
        return

    print(f"[*] Merging [{video_name}] + [{audio_name}] -> [{output_name}]...")
    cmd = [
        ffmpeg,
        "-y",
        "-i", video_path,
        "-i", audio_path,
        "-c:v", "libx264",
        "-pix_fmt", "yuv420p",
        "-c:a", "aac",
        "-shortest",
        final_output
    ]
    subprocess.run(cmd, check=True)
    print(f"[OK] Created Final Output: {final_output}")

def main():
    print("=" * 60)
    print("CurexMind Video & Voiceover Auto-Merger (ImageIO-FFmpeg)")
    print("=" * 60)

    # 1. Merge Desktop (LinkedIn & Facebook)
    merge_pair("video-linkedin-desktop.webm", "voiceover-linkedin.mp3", "CurexMind-Showcase-Desktop-Final.mp4")

    # 2. Merge Mobile (TikTok & Reels)
    merge_pair("video-tiktok-mobile.webm", "voiceover-tiktok.mp3", "CurexMind-Showcase-TikTok-Final.mp4")

    print("\n[SUCCESS] All final MP4 videos rendered and ready in 'output/'!")

if __name__ == "__main__":
    main()
