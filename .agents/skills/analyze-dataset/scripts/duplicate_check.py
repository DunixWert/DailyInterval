#!/usr/bin/env python3
import argparse
import json
import sys
from typing import Dict, Any, List, Optional

import pandas as pd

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

def check_duplicates(df: pd.DataFrame, columns: Optional[List[str]], threshold: float) -> Dict[str, Any]:
    if columns:
        missing_cols = [c for c in columns if c not in df.columns]
        if missing_cols:
            sys.stderr.write(f"Error: Columns not found: {missing_cols}\n")
            sys.exit(1)
        subset_df = df[columns]
    else:
        subset_df = df
        
    total_rows = int(df.shape[0])
    
    if threshold < 1.0:
        sys.stderr.write("Warning: Near-duplicate detection (threshold < 1.0) is limited. Falling back to exact match on subset.\n")
        
    dup_mask = subset_df.duplicated(keep=False)
    duplicate_rows = int(dup_mask.sum())
    duplicate_pct = float(duplicate_rows / total_rows) if total_rows > 0 else 0.0
    
    duplicate_groups = []
    if duplicate_rows > 0:
        grouped = df[dup_mask].groupby(list(subset_df.columns), dropna=False)
        
        group_id = 1
        for name, group in grouped:
            if len(group) > 1:
                duplicate_groups.append({
                    "group_id": group_id,
                    "count": int(len(group)),
                    "sample_indices": [int(idx) for idx in group.index[:5].tolist()]
                })
                group_id += 1
                if group_id > 100:  # Cap at 100 to avoid massive output
                    break
                    
    return {
        "total_rows": total_rows,
        "duplicate_rows": duplicate_rows,
        "duplicate_pct": duplicate_pct,
        "duplicate_groups": duplicate_groups
    }

def generate_report(results: Dict[str, Any], output_path: str) -> None:
    lines = [
        f"# Duplicate Check Report",
        f"- **Total Rows**: {results['total_rows']}",
        f"- **Duplicate Rows**: {results['duplicate_rows']} ({results['duplicate_pct']:.2%})",
        "",
        "## Duplicate Groups (Sample)",
    ]
    
    if not results['duplicate_groups']:
        lines.append("No duplicates found.")
    else:
        for grp in results['duplicate_groups']:
            lines.append(f"### Group {grp['group_id']}")
            lines.append(f"- **Count**: {grp['count']}")
            lines.append(f"- **Indices**: {grp['sample_indices']}")
            lines.append("")
        
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(lines))
    except Exception as e:
        sys.stderr.write(f"Error writing report: {str(e)}\n")
        sys.exit(1)

def main() -> None:
    parser = argparse.ArgumentParser(description="Find exact and near-duplicate rows.")
    parser.add_argument("--input", required=True, help="Path to input CSV/Parquet.")
    parser.add_argument("--columns", help="Comma-separated list of columns to check for duplicates.")
    parser.add_argument("--threshold", type=float, default=1.0, help="Similarity threshold (0-1). Default 1.0 (exact).")
    parser.add_argument("--output", help="Path to output markdown report.")
    parser.add_argument("--report", action="store_true", help="Generate a markdown report.")
    
    args = parser.parse_args()
    
    columns = [c.strip() for c in args.columns.split(',')] if args.columns else None
    
    df = load_data(args.input)
    results = check_duplicates(df, columns, args.threshold)
    
    print(json.dumps(results, indent=2))
    
    if args.report:
        out_path = args.output if args.output else "duplicates_report.md"
        generate_report(results, out_path)

if __name__ == "__main__":
    main()
