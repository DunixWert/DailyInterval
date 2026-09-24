#!/usr/bin/env python3
import argparse
import json
import os
import sys
from typing import Dict, Any

import pandas as pd
import numpy as np

__version__ = '1.0.0'

def load_data(input_path: str) -> pd.DataFrame:
    try:
        lower = input_path.lower()
        if lower.endswith('.csv'):
            return pd.read_csv(input_path)
        elif lower.endswith('.parquet'):
            return pd.read_parquet(input_path)
        elif lower.endswith('.xlsx') or lower.endswith('.xls'):
            return pd.read_excel(input_path)
        else:
            sys.stderr.write("Error: Unsupported file format. Please use .csv, .xlsx, or .parquet\n")
            sys.exit(1)
    except FileNotFoundError:
        sys.stderr.write(f"Error: File not found: {input_path}\n")
        sys.exit(1)
    except Exception as e:
        sys.stderr.write(f"Error loading file: {str(e)}\n")
        sys.exit(1)

def analyze_balance(df: pd.DataFrame, label: str) -> Dict[str, Any]:
    if label not in df.columns:
        sys.stderr.write(f"Error: Label column '{label}' not found in data.\n")
        sys.exit(1)
        
    counts = df[label].value_counts(dropna=False)
    total_rows = int(df.shape[0])
    
    classes_info = []
    for val, count in counts.items():
        classes_info.append({
            "value": str(val) if pd.notna(val) else "NaN",
            "count": int(count),
            "pct": float(count / total_rows) if total_rows > 0 else 0.0
        })
        
    if len(counts) > 0:
        max_count = counts.max()
        min_count = counts.min()
        imbalance_ratio = float(max_count / min_count) if min_count > 0 else float('inf')
    else:
        imbalance_ratio = 1.0
        
    if imbalance_ratio < 2:
        severity = "balanced"
    elif imbalance_ratio <= 10:
        severity = "moderate"
    else:
        severity = "severe"
        
    return {
        "label_column": label,
        "total_rows": total_rows,
        "classes": classes_info,
        "imbalance_ratio": imbalance_ratio,
        "severity": severity
    }

def generate_report(results: Dict[str, Any], output_path: str) -> None:
    lines = [
        f"# Class Balance Analysis: `{results['label_column']}`",
        f"- **Total Rows**: {results['total_rows']}",
        f"- **Imbalance Ratio**: {results['imbalance_ratio']:.2f}",
        f"- **Severity**: {results['severity']}",
        "",
        "## Distribution",
        "| Class | Count | Percentage |",
        "|---|---|---|"
    ]
    
    for cls in results['classes']:
        lines.append(f"| {cls['value']} | {cls['count']} | {cls['pct']:.2%} |")
        
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(lines))
    except Exception as e:
        sys.stderr.write(f"Error writing report: {str(e)}\n")
        sys.exit(1)

def main() -> None:
    parser = argparse.ArgumentParser(description="Analyze label distribution.")
    parser.add_argument("--input", required=True, help="Path to input data file (CSV/XLSX/Parquet).")
    parser.add_argument("--label", required=True, help="Label column name.")
    parser.add_argument("--output", help="Path to output markdown report.")
    parser.add_argument("--report", action="store_true", help="Generate a markdown report.")
    args = parser.parse_args()
    
    df = load_data(args.input)
    results = analyze_balance(df, args.label)
    
    print(json.dumps(results, indent=2))
    
    if args.report:
        out_path = args.output if args.output else "class_balance_report.md"
        generate_report(results, out_path)

if __name__ == "__main__":
    main()
