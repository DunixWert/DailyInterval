"""
Deep missing value analysis for tabular data.
"""
import argparse
import json
import sys
from pathlib import Path
from typing import Dict, List, Any
import pandas as pd
import numpy as np

__version__ = '1.0.0'

def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Deep missing value analysis for tabular data.")
    parser.add_argument("--input", required=True, help="Input CSV or Parquet file path")
    parser.add_argument("--output", help="Optional report output path")
    parser.add_argument("--report", action="store_true", help="Flag to write markdown report to output path")
    return parser.parse_args()

def analyze_missing(df: pd.DataFrame) -> Dict[str, Any]:
    total_cells = df.size
    total_missing = df.isnull().sum().sum()
    overall_missing_pct = float(total_missing / total_cells * 100) if total_cells > 0 else 0.0
    
    num_rows = len(df)
    columns_stats = []
    
    for col in df.columns:
        missing_count = int(df[col].isnull().sum())
        missing_pct = float(missing_count / num_rows * 100) if num_rows > 0 else 0.0
        
        if missing_pct > 50:
            rec = "drop"
        elif missing_pct < 20:
            rec = "impute"
        else:
            rec = "investigate"
            
        columns_stats.append({
            "name": str(col),
            "missing_count": missing_count,
            "missing_pct": missing_pct,
            "recommendation": rec
        })
        
    columns_stats.sort(key=lambda x: x["missing_pct"], reverse=True)
    
    co_missing_pairs = []
    cols_with_missing = [c["name"] for c in columns_stats if c["missing_count"] > 0]
    
    for i in range(len(cols_with_missing)):
        for j in range(i + 1, len(cols_with_missing)):
            col_a = cols_with_missing[i]
            col_b = cols_with_missing[j]
            co_missing = int((df[col_a].isnull() & df[col_b].isnull()).sum())
            if co_missing > 0:
                co_missing_pct = float(co_missing / num_rows * 100)
                co_missing_pairs.append({
                    "col_a": col_a,
                    "col_b": col_b,
                    "co_missing_count": co_missing,
                    "co_missing_pct": co_missing_pct
                })
                
    co_missing_pairs.sort(key=lambda x: x["co_missing_count"], reverse=True)
    
    return {
        "overall_missing_pct": overall_missing_pct,
        "columns": columns_stats,
        "co_missing_pairs": co_missing_pairs
    }

def generate_markdown(stats: Dict[str, Any]) -> str:
    md = f"# Missing Value Analysis Report\n\n"
    md += f"**Overall Missing Rate**: {stats['overall_missing_pct']:.2f}%\n\n"
    
    md += "## Per-Column Missing Rates\n"
    md += "| Column | Missing Count | Missing % | Recommendation |\n"
    md += "|---|---|---|---|\n"
    for col in stats["columns"]:
        md += f"| {col['name']} | {col['missing_count']} | {col['missing_pct']:.2f}% | {col['recommendation']} |\n"
        
    if stats["co_missing_pairs"]:
        md += "\n## Co-Missing Patterns\n"
        md += "| Column A | Column B | Co-Missing Count | Co-Missing % |\n"
        md += "|---|---|---|---|\n"
        for pair in stats["co_missing_pairs"]:
            md += f"| {pair['col_a']} | {pair['col_b']} | {pair['co_missing_count']} | {pair['co_missing_pct']:.2f}% |\n"
            
    return md

def main():
    args = parse_args()
    input_path = Path(args.input)
    
    if not input_path.exists() or not input_path.is_file():
        print(json.dumps({"error": f"Input file '{input_path}' does not exist."}))
        sys.exit(1)
        
    try:
        if input_path.suffix.lower() == '.csv':
            df = pd.read_csv(input_path)
        elif input_path.suffix.lower() in ['.parquet', '.pqt']:
            df = pd.read_parquet(input_path)
        elif input_path.suffix.lower() in ['.xlsx', '.xls']:
            df = pd.read_excel(input_path)
        else:
            print(json.dumps({"error": f"Unsupported file format '{input_path.suffix}'. Use CSV, XLSX, or Parquet."}))
            sys.exit(1)
    except Exception as e:
        print(json.dumps({"error": f"Failed to read file: {str(e)}"}))
        sys.exit(1)
        
    stats = analyze_missing(df)
    print(json.dumps(stats, indent=2))
    
    if args.report and args.output:
        md = generate_markdown(stats)
        with open(args.output, 'w', encoding='utf-8') as f:
            f.write(md)

if __name__ == "__main__":
    main()
