# Script Registry

Before writing new analysis code, check this registry. If a script exists for the task, **run it**. If you need to modify behaviour, copy-and-adapt into the working directory rather than editing in place — the registry version is the stable baseline.

## How to use

Every script accepts `--help` for full usage. Common conventions:

- `--input PATH` — required, path to data file or directory
- `--output PATH` — optional, write markdown report to this path
- `--report` — optional flag, write markdown report (to stdout or --output)
- All scripts print JSON to stdout by default (machine-readable)
- Supported tabular formats: **CSV**, **XLSX/XLS**, **Parquet** (requires `openpyxl` for Excel files)

## Available Scripts

| Script | Purpose | Input | Output | Data Format |
|--------|---------|-------|--------|-------------|
| `profile_tabular.py` | Column types, stats, missing rates, cardinality, memory usage, sample rows | CSV/XLSX/Parquet path | JSON: shape, columns with stats | Tabular |
| `profile_images.py` | Image dimensions, channels, format distribution, file sizes, corrupted file detection | Image directory path | JSON: totals, dimension stats, corrupted list | Image |
| `class_balance.py` | Label distribution, imbalance ratio, severity classification | CSV/XLSX path + `--label` column | JSON: class counts, imbalance ratio, severity | Tabular |
| `detect_outliers.py` | Outlier detection per numeric column using IQR or Z-score | CSV/XLSX path, optional `--method`, `--threshold` | JSON: per-column outlier counts and bounds | Tabular |
| `missing_report.py` | Missing value patterns, co-occurrence analysis, MCAR heuristic, recommendations | CSV/XLSX/Parquet path | JSON: per-column missing rates, co-missing pairs | Tabular |
| `correlation_matrix.py` | Feature correlations, multicollinearity flags, drop suggestions | CSV/XLSX path, optional `--method`, `--threshold` | JSON: high correlations, suggested drops, matrix | Tabular |
| `duplicate_check.py` | Exact and near-duplicate row detection, duplicate grouping | CSV/XLSX path, optional `--columns` subset | JSON: duplicate counts, groups, sample indices | Tabular |
| `sample_visualize.py` | Random sample display for quick visual inspection | CSV/XLSX path or image directory, `--n` samples | JSON: sampled rows or image metadata | Both |

## Adding a new script

If you create a new analysis script during a run, add it to this table so future runs can find it. Follow the conventions:

1. Place it in this `scripts/` directory
2. Use argparse with `--input`, `--output`, `--report`
3. Output JSON to stdout
4. Add a row to the table above
