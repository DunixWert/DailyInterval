"""
Compute correlations between numeric features.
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
    parser = argparse.ArgumentParser(description="Compute correlations between numeric features.")
    parser.add_argument("--input", required=True, help="Input CSV or Parquet file path")
    parser.add_argument("--output", help="Optional report output path")
    parser.add_argument("--report", action="store_true", help="Flag to write markdown report to output path")
    parser.add_argument("--method", choices=['pearson', 'spearman', 'kendall'], default='pearson', help="Correlation method")
    parser.add_argument("--threshold", type=float, default=0.8, help="Threshold to flag highly correlated pairs")
    return parser.parse_args()

def compute_correlation(df: pd.DataFrame, method: str, threshold: float) -> Dict[str, Any]:
    numeric_df = df.select_dtypes(include=[np.number])
    if numeric_df.empty:
        return {"error": "No numeric columns found in the dataset."}
        
    corr_matrix = numeric_df.corr(method=method)
    
    high_correlations = []
    cols = corr_matrix.columns
    for i in range(len(cols)):
        for j in range(i + 1, len(cols)):
            val = corr_matrix.iloc[i, j]
            if pd.notna(val) and abs(val) >= threshold:
                col_a = cols[i]
                col_b = cols[j]
                
                # Suggest drop based on missing rates (drop the one with more missing values)
                missing_a = df[col_a].isnull().sum()
                missing_b = df[col_b].isnull().sum()
                
                if missing_a > missing_b:
                    suggested_drop = col_a
                elif missing_b > missing_a:
                    suggested_drop = col_b
                else:
                    # Fallback to variance (drop the one with less variance)
                    var_a = numeric_df[col_a].var()
                    var_b = numeric_df[col_b].var()
                    suggested_drop = col_a if var_a < var_b else col_b
                    
                high_correlations.append({
                    "col_a": str(col_a),
                    "col_b": str(col_b),
                    "correlation": float(val),
                    "suggested_drop": str(suggested_drop)
                })
                
    high_correlations.sort(key=lambda x: abs(x["correlation"]), reverse=True)
    
    matrix_list = corr_matrix.replace({np.nan: None}).values.tolist()
    
    return {
        "method": method,
        "shape": list(corr_matrix.shape),
        "high_correlations": high_correlations,
        "matrix": matrix_list,
        "columns": list(cols)
    }

def generate_markdown(stats: Dict[str, Any], threshold: float) -> str:
    if "error" in stats:
        return f"# Error\n\n{stats['error']}"
        
    md = f"# Correlation Report ({stats['method'].capitalize()})\n\n"
    
    md += f"## Highly Correlated Pairs (Threshold >= {threshold})\n"
    if stats["high_correlations"]:
        md += "| Column A | Column B | Correlation | Suggested Drop |\n"
        md += "|---|---|---|---|\n"
        for pair in stats["high_correlations"]:
            md += f"| {pair['col_a']} | {pair['col_b']} | {pair['correlation']:.4f} | **{pair['suggested_drop']}** |\n"
    else:
        md += "No highly correlated pairs found.\n"
        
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
        
    stats = compute_correlation(df, args.method, args.threshold)
    print(json.dumps(stats, indent=2))
    
    if args.report and args.output and "error" not in stats:
        md = generate_markdown(stats, args.threshold)
        with open(args.output, 'w', encoding='utf-8') as f:
            f.write(md)

if __name__ == "__main__":
    main()
