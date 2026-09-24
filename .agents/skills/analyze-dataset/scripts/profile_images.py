"""
Profile an image dataset directory.
"""
import argparse
import json
import os
import sys
from pathlib import Path
from typing import Dict, List, Any
from PIL import Image

__version__ = '1.0.0'

def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Profile an image dataset directory.")
    parser.add_argument("--input", required=True, help="Directory path to scan for images")
    parser.add_argument("--output", help="Optional report output path")
    parser.add_argument("--report", action="store_true", help="Flag to write markdown report to output path")
    parser.add_argument("--extensions", default="jpg,jpeg,png,bmp,tiff,webp", help="Comma-separated list of image extensions to scan")
    return parser.parse_args()

def profile_directory(input_dir: Path, extensions: List[str]) -> Dict[str, Any]:
    if not input_dir.exists() or not input_dir.is_dir():
        print(json.dumps({"error": f"Input directory '{input_dir}' does not exist or is not a directory."}))
        sys.exit(1)
        
    stats: Dict[str, Any] = {
        "total_images": 0,
        "formats": {},
        "dimensions": {
            "min_w": float('inf'), "max_w": 0, "mean_w": 0.0,
            "min_h": float('inf'), "max_h": 0, "mean_h": 0.0
        },
        "channels": {},
        "file_size": {
            "min_kb": float('inf'), "max_kb": 0.0, "mean_kb": 0.0, "total_mb": 0.0
        },
        "corrupted": []
    }
    
    total_w = 0
    total_h = 0
    total_kb = 0.0
    valid_images = 0
    
    exts = [f".{ext.strip().lower()}" for ext in extensions]
    
    for root, _, files in os.walk(input_dir):
        for file in files:
            ext = Path(file).suffix.lower()
            if ext in exts:
                file_path = Path(root) / file
                stats["total_images"] += 1
                
                try:
                    file_size_kb = file_path.stat().st_size / 1024
                    
                    with Image.open(file_path) as img:
                        img.verify()
                        
                    with Image.open(file_path) as img:
                        w, h = img.size
                        mode = img.mode
                        fmt = img.format if img.format else ext.upper()[1:]
                        
                        stats["formats"][fmt] = stats["formats"].get(fmt, 0) + 1
                        stats["channels"][mode] = stats["channels"].get(mode, 0) + 1
                        
                        stats["dimensions"]["min_w"] = min(stats["dimensions"]["min_w"], w)
                        stats["dimensions"]["max_w"] = max(stats["dimensions"]["max_w"], w)
                        stats["dimensions"]["min_h"] = min(stats["dimensions"]["min_h"], h)
                        stats["dimensions"]["max_h"] = max(stats["dimensions"]["max_h"], h)
                        
                        total_w += w
                        total_h += h
                        
                        stats["file_size"]["min_kb"] = min(stats["file_size"]["min_kb"], file_size_kb)
                        stats["file_size"]["max_kb"] = max(stats["file_size"]["max_kb"], file_size_kb)
                        total_kb += file_size_kb
                        
                        valid_images += 1
                        
                except Exception:
                    stats["corrupted"].append(str(file_path))
                    
    if valid_images > 0:
        stats["dimensions"]["mean_w"] = total_w / valid_images
        stats["dimensions"]["mean_h"] = total_h / valid_images
        stats["file_size"]["mean_kb"] = total_kb / valid_images
        stats["file_size"]["total_mb"] = total_kb / 1024
    else:
        stats["dimensions"]["min_w"] = 0
        stats["dimensions"]["min_h"] = 0
        stats["file_size"]["min_kb"] = 0
        
    return stats

def generate_markdown(stats: Dict[str, Any]) -> str:
    md = f"# Image Dataset Profile Report\n\n"
    md += f"**Total Images Scanned**: {stats['total_images']}\n"
    md += f"**Corrupted Files**: {len(stats['corrupted'])}\n\n"
    
    md += "## Formats\n"
    for fmt, count in stats["formats"].items():
        md += f"- **{fmt}**: {count}\n"
        
    md += "\n## Channels (Modes)\n"
    for mode, count in stats["channels"].items():
        md += f"- **{mode}**: {count}\n"
        
    md += "\n## Dimensions\n"
    d = stats["dimensions"]
    md += f"- Width: Min={d['min_w']}, Max={d['max_w']}, Mean={d['mean_w']:.2f}\n"
    md += f"- Height: Min={d['min_h']}, Max={d['max_h']}, Mean={d['mean_h']:.2f}\n"
    
    md += "\n## File Size\n"
    fs = stats["file_size"]
    md += f"- Min: {fs['min_kb']:.2f} KB\n"
    md += f"- Max: {fs['max_kb']:.2f} KB\n"
    md += f"- Mean: {fs['mean_kb']:.2f} KB\n"
    md += f"- Total: {fs['total_mb']:.2f} MB\n"
    
    if stats["corrupted"]:
        md += "\n## Corrupted Files\n"
        for f in stats["corrupted"]:
            md += f"- `{f}`\n"
            
    return md

def main():
    args = parse_args()
    input_path = Path(args.input)
    extensions = args.extensions.split(',')
    
    stats = profile_directory(input_path, extensions)
    print(json.dumps(stats, indent=2))
    
    if args.report and args.output:
        md = generate_markdown(stats)
        with open(args.output, 'w', encoding='utf-8') as f:
            f.write(md)

if __name__ == "__main__":
    main()
