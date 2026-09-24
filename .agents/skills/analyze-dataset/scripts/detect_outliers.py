#!/usr/bin/env python3
import argparse
import json
import os
import sys
from typing import Dict, Any, List, Optional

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

def detect_outliers(df: pd.DataFrame, columns: Optional[List[str]], method: str, threshold: float) -> Dict[str, Any]:
    if not columns:
        columns = df.select_dtypes(include=[np.number]).columns.tolist()
    else:
        missing_cols = [c for c in columns if c not in df.columns]
        if missing_cols:
            sys.stderr.write(f"Error: Columns not found: {missing_cols}\n")
            sys.exit(1)
            
    total_rows = int(df.shape[0])
    results = []
    
    for col in columns:
        series = df[col].dropna()
        if not pd.api.types.is_numeric_dtype(series):
            continue
            
        if method == 'iqr':
            q1 = series.quantile(0.25)
            q3 = series.quantile(0.75)
            iqr = q3 - q1
            lower_bound = q1 - threshold * iqr
            upper_bound = q3 + threshold * iqr
        elif method == 'zscore':
            mean = series.mean()
            std = series.std()
            if std == 0:
                lower_bound = mean
                upper_bound = mean
            else:
                lower_bound = mean - threshold * std
                upper_bound = mean + threshold * std
        else:
            sys.stderr.write(f"Error: Unknown method {method}\n")
            sys.exit(1)
            
        outliers = series[(series < lower_bound) | (series > upper_bound)]
        outlier_count = int(len(outliers))
        outlier_pct = float(outlier_count / total_rows) if total_rows > 0 else 0.0
        
        min_outlier = float(outliers.min()) if outlier_count > 0 else None
        max_outlier = float(outliers.max()) if outlier_count > 0 else None
        
        if outlier_pct > 0.05:
            action = "Consider capping, transforming, or removing if non-representative."
        elif outlier_count > 0:
            action = "Investigate if anomalous or expected extreme values."
        else:
            action = "No action needed."
            
        results.append({
            "name": col,
            "outlier_count": outlier_count,
            "outlier_pct": outlier_pct,
            "lower_bound": float(lower_bound),
            "upper_bound": float(upper_bound),
            "min_outlier": min_outlier,
            "max_outlier": max_outlier,
            "suggested_action": action
        })
        
    return {
        "method": method,
        "threshold": float(threshold),
        "columns": results
    }

def generate_report(results: Dict[str, Any], output_path: str) -> None:
    lines = [
        f"# Outlier Detection Report",
        f"- **Method**: {results['method'].upper()}",
        f"- **Threshold**: {results['threshold']}",
        "",
        "## Results per Column",
    ]
    
    for col in results['columns']:
        lines.append(f"### {col['name']}")
        lines.append(f"- **Outliers**: {col['outlier_count']} ({col['outlier_pct']:.2%})")
        lines.append(f"- **Bounds**: [{col['lower_bound']:.4f}, {col['upper_bound']:.4f}]")
        if col['outlier_count'] > 0:
            lines.append(f"- **Min Outlier**: {col['min_outlier']}")
            lines.append(f"- **Max Outlier**: {col['max_outlier']}")
        lines.append(f"- **Suggested Action**: {col['suggested_action']}")
        lines.append("")
        
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(lines))
    except Exception as e:
        sys.stderr.write(f"Error writing report: {str(e)}\n")
        sys.exit(1)

def main() -> None:
    parser = argparse.ArgumentParser(description="Detect outliers in numeric columns.")
    parser.add_argument("--input", required=True, help="Path to input CSV/Parquet.")
    parser.add_argument("--columns", help="Comma-separated list of numeric columns to check.")
    parser.add_argument("--method", choices=['iqr', 'zscore'], default='iqr', help="Method for outlier detection.")
    parser.add_argument("--threshold", type=float, help="Threshold (default 1.5 for IQR, 3.0 for zscore).")
    parser.add_argument("--output", help="Path to output markdown report.")
    parser.add_argument("--report", action="store_true", help="Generate a markdown report.")
    
    args = parser.parse_args()
    
    if args.threshold is None:
        threshold = 3.0 if args.method == 'zscore' else 1.5
    else:
        threshold = args.threshold
        
    columns = [c.strip() for c in args.columns.split(',')] if args.columns else None
    
    df = load_data(args.input)
    results = detect_outliers(df, columns, args.method, threshold)
    
    print(json.dumps(results, indent=2))
    
    if args.report:
        out_path = args.output if args.output else "outliers_report.md"
        generate_report(results, out_path)

if __name__ == "__main__":
    main()
