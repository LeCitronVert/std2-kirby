#!/usr/bin/env python3
"""Converts the sounds, the video and the cube of the kirby_project folder to what Godot reads. Needs ffmpeg. Safe to re-run.

    python3 tools/build_media.py ~/Downloads/kirby_project
"""
import argparse
import shutil
import subprocess
from pathlib import Path

OUT = Path(__file__).resolve().parent.parent / "Sts2KirbyTheStarWarrior"

# What each is made louder by, in dB: as loud as the game's. The limiter keeps the peaks from saturating
SOUNDS = {"beam_attack": 5, "death_jingle": 3}
VIDEO_GAIN = 9


def convert(source: Path, target: Path, *options: str) -> None:
    target.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(source), "-map_metadata", "-1", *options, str(target)], check=True)


def louder(gain: int) -> tuple[str, str]:
    return "-af", f"volume={gain}dB,alimiter=limit=0.89:level=false:attack=2:release=50"


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("project", type=Path, help="the kirby_project folder (sfx/, beam_attack_game_over/)")
    project = parser.parse_args().project.expanduser()

    for name, gain in SOUNDS.items():
        convert(project / "sfx" / f"{name}.mp3", OUT / "audio" / f"{name}.ogg", "-vn", *louder(gain), "-c:a", "libvorbis", "-q:a", "6")
    game_over = project / "beam_attack_game_over"
    # Theora is the only video format Godot plays by itself
    convert(game_over / "failboat_gameover.mp4", OUT / "video" / "failboat_gameover.ogv",
            "-c:v", "libtheora", "-q:v", "8", "-g", "30", "-pix_fmt", "yuv420p",
            *louder(VIDEO_GAIN), "-c:a", "libvorbis", "-q:a", "5")
    models = OUT / "models"
    models.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(game_over / "failboat_cube.fbx", models / "failboat_cube.fbx")
    print(f"{len(SOUNDS)} sounds, 1 video and 1 model written to {OUT}")


if __name__ == "__main__":
    main()
