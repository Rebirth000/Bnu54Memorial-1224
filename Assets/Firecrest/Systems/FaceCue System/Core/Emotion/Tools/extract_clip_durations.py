"""
Extracts MP3 clip durations from a folder and writes a CSV.
Used by the emotion cue authoring workflow to provide timing data
without requiring the LLM to hold durations in memory.

Usage:
    python extract_clip_durations.py <clips_folder> [output_csv]

Output CSV columns: clip_id, duration_seconds
Example row:        0x0100000000000208, 7.65

Requires: mutagen (pip install mutagen)
"""

import sys
import os
import csv

def main():
    if len(sys.argv) < 2:
        print("Usage: python extract_clip_durations.py <clips_folder> [output_csv]")
        print("  clips_folder: path to folder containing MP3 dialogue clips")
        print("  output_csv:   output path (default: clip_durations.csv in clips_folder)")
        sys.exit(1)

    clips_folder = sys.argv[1]
    if not os.path.isdir(clips_folder):
        print(f"Error: '{clips_folder}' is not a valid directory")
        sys.exit(1)

    output_csv = sys.argv[2] if len(sys.argv) > 2 else os.path.join(clips_folder, "clip_durations.csv")

    try:
        from mutagen.mp3 import MP3
    except ImportError:
        print("Error: mutagen is required. Install with: pip install mutagen")
        sys.exit(1)

    mp3s = sorted([f for f in os.listdir(clips_folder) if f.lower().endswith(".mp3")])
    if not mp3s:
        print(f"No MP3 files found in '{clips_folder}'")
        sys.exit(1)

    rows = []
    errors = []
    for filename in mp3s:
        clip_id = os.path.splitext(filename)[0]
        filepath = os.path.join(clips_folder, filename)
        try:
            audio = MP3(filepath)
            rows.append((clip_id, round(audio.info.length, 2)))
        except Exception as e:
            errors.append((clip_id, str(e)))

    with open(output_csv, "w", newline="", encoding="utf-8") as f:
        writer = csv.writer(f)
        writer.writerow(["clip_id", "duration_seconds"])
        for clip_id, duration in rows:
            writer.writerow([clip_id, duration])

    print(f"Wrote {len(rows)} clip durations to {output_csv}")
    if errors:
        print(f"  {len(errors)} errors:")
        for clip_id, err in errors:
            print(f"    {clip_id}: {err}")

if __name__ == "__main__":
    main()
