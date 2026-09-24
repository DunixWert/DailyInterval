---
name: analyze-dataset
description: Scout a dataset for neural network readiness — profile, diagnose, clean, decide.
disable-model-invocation: true
---

# analyze-dataset

Scout a dataset before committing training compute to it. Walk through profiling, quality diagnosis, relationship exploration, and cleaning decisions — each phase producing a concrete deliverable, the final one a **scout report** summarising everything the user needs to build a training pipeline.

The skill ships bundled analysis scripts under `scripts/`. Before writing any new analysis code, read [`scripts/REGISTRY.md`](scripts/REGISTRY.md) — if a script already covers the task, run it. The registry is the agent's memory of what tooling exists; skipping it is the failure mode this pattern prevents.

## Read-only data rule

**Never delete, modify, or overwrite the user's original dataset files.** All analysis scripts read data without writing back to it. When a cleaning step or transformation is needed, **always create a duplicate** (e.g., `dataset_cleaned.csv` alongside the original `dataset.csv`). The user must explicitly ask you to modify or delete a file before you touch it. This rule is absolute — no phase overrides it.

## Phase 0 — Setup

Ask the user these questions to scope the run. Do not proceed until every answer is captured.

1. **Dataset path** — where does the data live? (local path, URL, or database)
2. **Format** — CSV, XLSX, Parquet, image directory, or something else?
3. **Task** — what will the neural network do? (classification, regression, object detection, segmentation, generation, other)
4. **Target column / label** — which column or directory structure encodes the labels?
5. **Known concerns** — what quality issues do they already suspect? (missing data, class imbalance, noisy labels, duplicates, outliers — or "none, I'm starting fresh")
6. **Scale** — rough row count or image count, so the agent can warn about scripts that may be slow on large datasets.
7. **Compute budget** — "laptop CPU", "workstation with GPU", "cloud" — shapes which cleaning tradeoffs are practical.

Completion criterion: all seven answers recorded, dataset path confirmed accessible by running a quick existence check.

## Phase 1 — Profile

Read [`scripts/REGISTRY.md`](scripts/REGISTRY.md). Run the matching profiler:

- **Tabular data** → `profile_tabular.py --input <path>`
- **Image directory** → `profile_images.py --input <path>`

Produce a **profile artifact** (markdown) with: shape, types, basic stats, missing rates, sample rows/images. Present it to the user with a one-paragraph summary highlighting anything unusual.

Completion criterion: profile artifact written, user has seen the shape of their data and confirmed no surprises in the basic stats.

## Phase 2 — Diagnose quality

Run targeted diagnostic scripts from the registry. Which scripts to run depends on the data format and Phase 0 answers:

| Concern | Script | When to run |
|---------|--------|-------------|
| Duplicates | `duplicate_check.py` | Always |
| Class imbalance | `class_balance.py` | Classification/detection tasks |
| Outliers | `detect_outliers.py` | Tabular data with numeric features |
| Missing patterns | `missing_report.py` | Any tabular data with missing values found in Phase 1 |
| Corrupted files | `profile_images.py` (corrupted list) | Image datasets |

Rank every issue by severity:

- **Blocking** — will prevent training or produce garbage (e.g., 90% missing target column, all images corrupted)
- **Warning** — will degrade model quality if unaddressed (e.g., 10:1 class imbalance, 30% missing in a key feature)
- **Info** — worth knowing but not actionable now (e.g., 2% duplicates, one outlier in a non-critical column)

Completion criterion: every relevant quality dimension checked, issues ranked and presented to the user in a single structured table.

## Phase 3 — Explore relationships

Run `correlation_matrix.py` on numeric features. Then investigate:

- **Feature–target relationships**: which features correlate with the target? Which look like noise?
- **Multicollinearity**: which features are redundant with each other?
- **Visual spot-checks**: run `sample_visualize.py` on interesting subsets (e.g., the outlier rows, the minority class samples, the rows with the most missing values).

Present findings as a relationship report. Call out:
- Top predictive features (strongest target correlation)
- Candidate drops (high multicollinearity, near-zero variance, >50% missing)
- Surprises (unexpected correlations, features that look like data leakage)

Completion criterion: relationship report produced, user has a mental model of which features matter.

## Phase 4 — Recommend cleaning strategy

For every issue flagged in Phase 2, present the tradeoff — not a single answer, but a choice with costs. Load [`references/tradeoffs.md`](references/tradeoffs.md) for the decision framework.

Structure each recommendation as:

> **Issue**: [description]
> **Options**:
> 1. [Option A] — **when** / **cost** / **risk**
> 2. [Option B] — **when** / **cost** / **risk**
> **Recommendation**: [which option and why, given this dataset's specifics]

The user picks. Record their decisions — these become the cleaning spec.

Key tradeoff categories (details in `references/tradeoffs.md`):
- **Missing values**: drop rows, drop columns, impute (mean/median/mode/model-based), or flag as a feature
- **Outliers**: clip, winsorize, remove, transform (log/sqrt), or keep
- **Class imbalance**: oversample (SMOTE/random), undersample, class weights, data augmentation, or collect more data
- **Duplicates**: remove exact, fuzzy-dedup, or keep for augmentation
- **Feature selection**: drop low-importance, drop multicollinear, PCA/dimensionality reduction, or keep all

Completion criterion: every flagged issue has a user-approved cleaning decision. Decisions recorded as a structured list.

## Phase 5 — Scout report

Produce the final **scout report** artifact — the deliverable. One markdown document containing:

1. **Dataset overview** — source, format, shape, task type
2. **Profile summary** — key stats from Phase 1
3. **Quality issues found** — from Phase 2, with severity
4. **Relationship insights** — from Phase 3
5. **Cleaning decisions** — from Phase 4, with rationale
6. **Readiness assessment** — is this dataset ready for training? What remains to be done?
7. **Recommended next steps** — specific actions to take before training

The scout report is the user's reference document for building their training pipeline. It should be self-contained — someone reading it without running the skill should understand the dataset.

Completion criterion: scout report artifact created, user confirms it captures their understanding.
