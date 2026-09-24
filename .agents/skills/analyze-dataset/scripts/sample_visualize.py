"""
Generate a text-based visualization of random samples.
"""
import argparse
import json
import os
import sys
import random
from pathlib import Path
from typing import Dict, List, Any
import pandas as pd
from PIL import Image

__version__ = '1.0.0'

def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Generate a text-based visualization of random samples.")
    parser.add_argument("--input", required=True, help="Input CSV/Parquet file or Image directory")
    parser.add_argument("--output", help="Optional report output path")
    parser.add_argument("--report", action="store_true", help="Flag to write markdown report to output path")
    parser.add_argument("--n", type=int, default=10, help="Number of rows/images to sample")
    parser.add_argument("--seed", type=int, default=42, help="Random seed")
    return parser.parse_args()

def sample_tabular(df: pd.DataFrame, n: int, seed: int) -> Dict[str, Any]:
    n_sample = min(n, len(df))
    sampled_df = df.sample(n=n_sample, random_state=seed)
    
    # Convert to standard types for JSON serialization
    # Fill NaN with None
    records = sampled_df.where(pd.notnull(sampled_df), None).to_dict(orient='records')
    
    return {
        "format": "tabular",
        "n_samples": n_sample,
        "samples": records,
        "columns": list(df.columns)
    }

def sample_images(input_dir: Path, n: int, seed: int) -> Dict[str, Any]:
    extensions = {'.jpg', '.jpeg', '.png', '.bmp', '.tiff', '.webp'}
    all_images = []
    
    for root, _, files in os.walk(input_dir):
        for file in files:
            if Path(file).suffix.lower() in extensions:
                all_images.append(Path(root) / file)
                
    random.seed(seed)
    n_sample = min(n, len(all_images))
    sampled_paths = random.sample(all_images, n_sample)
    
    samples = []
    for path in sampled_paths:
        try:
            with Image.open(path) as img:
                w, h = img.size
                size_kb = path.stat().st_size / 1024
                samples.append({
                    "path": str(path.relative_to(input_dir) if path.is_relative_to(input_dir) else path),
                    "width": w,
                    "height": h,
                    "size_kb": round(size_kb, 2)
                })
        except Exception as e:
            samples.append({
                "path": str(path),
                "error": str(e)
            })
            
    return {
        "format": "image",
        "n_samples": len(samples),
        "samples": samples
    }

def generate_markdown(stats: Dict[str, Any]) -> str:
    md = f"# Data Sample Visualization\n\n"
    
    if stats["format"] == "tabular":
        md += f"## Tabular Data ({stats['n_samples']} samples)\n\n"
        if stats["samples"]:
            cols = stats["columns"]
            md += "| " + " | ".join(cols) + " |\n"
            md += "|-" + "-|-".join(["" for _ in cols]) + "-|\n"
            for row in stats["samples"]:
                md += "| " + " | ".join(str(row.get(c, "")) for c in cols) + " |\n"
    else:
        md += f"## Image Data ({stats['n_samples']} samples)\n\n"
        md += "| Path | Width | Height | Size (KB) |\n"
        md += "|---|---|---|---|\n"
        for row in stats["samples"]:
            if "error" in row:
                md += f"| {row['path']} | ERROR | ERROR | ERROR |\n"
            else:
                md += f"| {row['path']} | {row['width']} | {row['height']} | {row['size_kb']} |\n"
                
    return md

def main():
    args = parse_args()
    input_path = Path(args.input)
    
    if not input_path.exists():
        print(json.dumps({"error": f"Input path '{input_path}' does not exist."}))
        sys.exit(1)
        
    stats = None
    if input_path.is_file():
        try:
            if input_path.suffix.lower() == '.csv':
                df = pd.read_csv(input_path)
                stats = sample_tabular(df, args.n, args.seed)
            elif input_path.suffix.lower() in ['.parquet', '.pqt']:
                df = pd.read_parquet(input_path)
                stats = sample_tabular(df, args.n, args.seed)
            elif input_path.suffix.lower() in ['.xlsx', '.xls']:
                df = pd.read_excel(input_path)
                stats = sample_tabular(df, args.n, args.seed)
            else:
                print(json.dumps({"error": f"Unsupported file format '{input_path.suffix}'. Use CSV, XLSX, or Parquet."}))
                sys.exit(1)
        except Exception as e:
            print(json.dumps({"error": f"Failed to read file: {str(e)}"}))
            sys.exit(1)
    elif input_path.is_dir():
        stats = sample_images(input_path, args.n, args.seed)
        
    if stats:
        print(json.dumps(stats, indent=2))
        
        if args.report and args.output:
            md = generate_markdown(stats)
            with open(args.output, 'w', encoding='utf-8') as f:
                f.write(md)

if __name__ == "__main__":
    main()
