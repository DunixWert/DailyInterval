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

def profile_tabular(df: pd.DataFrame) -> Dict[str, Any]:
    memory_mb = df.memory_usage(deep=True).sum() / (1024 * 1024)
    shape = list(df.shape)
    
    columns_info = []
    for col in df.columns:
        series = df[col]
        missing_count = int(series.isna().sum())
        missing_pct = float(missing_count / shape[0]) if shape[0] > 0 else 0.0
        unique_count = int(series.nunique(dropna=True))
        dtype_str = str(series.dtype)
        
        stats = {}
        if pd.api.types.is_numeric_dtype(series):
            stats = {
                "mean": float(series.mean()) if pd.notna(series.mean()) else None,
                "std": float(series.std()) if pd.notna(series.std()) else None,
                "min": float(series.min()) if pd.notna(series.min()) else None,
                "max": float(series.max()) if pd.notna(series.max()) else None,
                "q25": float(series.quantile(0.25)) if pd.notna(series.quantile(0.25)) else None,
                "q50": float(series.quantile(0.50)) if pd.notna(series.quantile(0.50)) else None,
                "q75": float(series.quantile(0.75)) if pd.notna(series.quantile(0.75)) else None,
            }
        
        columns_info.append({
            "name": col,
            "dtype": dtype_str,
            "missing_count": missing_count,
            "missing_pct": missing_pct,
            "unique_count": unique_count,
            "stats": stats
        })
        
    sample_rows = json.loads(df.head(5).to_json(orient='records'))
    
    return {
        "shape": shape,
        "columns": columns_info,
        "memory_mb": float(memory_mb),
        "sample_rows": sample_rows
    }

def generate_report(results: Dict[str, Any], output_path: str) -> None:
    lines = [
        "# Tabular Data Profile",
        f"- **Rows**: {results['shape'][0]}",
        f"- **Columns**: {results['shape'][1]}",
        f"- **Memory Usage**: {results['memory_mb']:.2f} MB",
        "",
        "## Columns",
    ]
    
    for col in results['columns']:
        lines.append(f"### {col['name']}")
        lines.append(f"- **Type**: `{col['dtype']}`")
        lines.append(f"- **Missing**: {col['missing_count']} ({col['missing_pct']:.2%})")
        lines.append(f"- **Unique Values**: {col['unique_count']}")
        if col['stats']:
            s = col['stats']
            lines.append("- **Stats**:")
            lines.append(f"  - Mean: {s.get('mean')}")
            lines.append(f"  - Std: {s.get('std')}")
            lines.append(f"  - Min: {s.get('min')}")
            lines.append(f"  - 25%: {s.get('q25')}")
            lines.append(f"  - 50%: {s.get('q50')}")
            lines.append(f"  - 75%: {s.get('q75')}")
            lines.append(f"  - Max: {s.get('max')}")
        lines.append("")
        
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(lines))
    except Exception as e:
        sys.stderr.write(f"Error writing report: {str(e)}\n")
        sys.exit(1)

def main() -> None:
    parser = argparse.ArgumentParser(description="Profile a CSV/Parquet file.")
    parser.add_argument("--input", required=True, help="Path to input data file (CSV/XLSX/Parquet).")
    parser.add_argument("--output", help="Path to output markdown report.")
    parser.add_argument("--report", action="store_true", help="Generate a markdown report.")
    args = parser.parse_args()
    
    df = load_data(args.input)
    results = profile_tabular(df)
    
    print(json.dumps(results, indent=2))
    
    if args.report:
        out_path = args.output if args.output else "profile_report.md"
        generate_report(results, out_path)

if __name__ == "__main__":
    main()
