import asyncio
import os
import sys

# Ensure stdout handles UTF-8 on Windows
if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8")

try:
    import edge_tts
except ImportError:
    print("Edge-TTS is not installed. Installing it automatically via pip...")
    import subprocess
    subprocess.check_call([sys.executable, "-m", "pip", "install", "edge-tts"])
    import edge_tts

OUTPUT_DIR = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "output"))
SCRIPTS_DIR = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "voiceover-scripts"))

# Arabic Neural Voices available for free:
# 'ar-EG-ShakirNeural' (Male, Egyptian)
# 'ar-EG-SalmaNeural'  (Female, Egyptian)
# 'ar-SA-HamedNeural'  (Male, Saudi)
VOICE = "ar-EG-ShakirNeural"

async def generate_audio(text_path: str, output_name: str, voice: str = VOICE):
    if not os.path.exists(text_path):
        print(f"File not found: {text_path}")
        return

    with open(text_path, "r", encoding="utf-8") as f:
        text = f.read().strip()

    os.makedirs(OUTPUT_DIR, exist_ok=True)
    output_path = os.path.join(OUTPUT_DIR, output_name)
    
    print(f"[*] Generating voiceover for [{output_name}] using voice [{voice}]...")
    communicate = edge_tts.Communicate(text, voice=voice, rate="+0%", pitch="+0Hz")
    await communicate.save(output_path)
    print(f"[OK] Voiceover saved successfully: {output_path}")

async def main():
    print("=" * 60)
    print("CurexMind AI Voiceover Generator (Free Neural Arabic TTS)")
    print("=" * 60)
    
    # 1. LinkedIn / Facebook Full Voiceover
    await generate_audio(
        os.path.join(SCRIPTS_DIR, "linkedin-script.txt"),
        "voiceover-linkedin.mp3",
        voice="ar-EG-ShakirNeural"
    )
    
    # 2. TikTok / Reels Short Fast Voiceover
    await generate_audio(
        os.path.join(SCRIPTS_DIR, "tiktok-script.txt"),
        "voiceover-tiktok.mp3",
        voice="ar-EG-ShakirNeural"
    )

    print("\n[SUCCESS] All voiceover tracks generated in 'showcase-automation/output/'!")

if __name__ == "__main__":
    asyncio.run(main())
