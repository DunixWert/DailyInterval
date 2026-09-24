# Cleaning & Preparation Tradeoffs

For each quality issue, present the options with their **when** (conditions favouring this choice), **cost** (what you give up), and **risk** (what can go wrong). The agent uses this framework in Phase 4 to present informed tradeoffs rather than defaulting to one strategy.

---

## Missing Values

### Drop rows with missing values
- **When**: <5% of rows affected, missing pattern is MCAR, dataset is large enough to absorb the loss
- **Cost**: fewer training samples, potential bias if missingness correlates with the target
- **Risk**: if the pattern is MAR or MNAR, dropping biases the remaining data toward the "complete" subpopulation

### Drop columns with high missing rates
- **When**: >50% missing in a column, the column is not strongly predictive
- **Cost**: lose the feature entirely, may lose signal that the remaining columns don't capture
- **Risk**: low — a column that's mostly missing rarely helps a neural network

### Impute with mean/median (numeric)
- **When**: <20% missing, approximately normal distribution (mean) or skewed (median), feature is numeric
- **Cost**: reduces variance in the imputed column, pulls distribution toward centre
- **Risk**: distorts the true distribution if missing rate is high, can create artificial density at the mean/median

### Impute with mode (categorical)
- **When**: <20% missing, one dominant category, feature is categorical
- **Cost**: inflates the majority class frequency
- **Risk**: if the missing values actually belong to a minority class, this amplifies imbalance

### Impute with a model (KNN, iterative)
- **When**: 10–40% missing, features are correlated (the model can learn the pattern), compute budget allows it
- **Cost**: computationally expensive, adds a preprocessing dependency, risk of overfitting the imputation model
- **Risk**: if features aren't correlated enough, this is just expensive mean imputation

### Flag missingness as a feature
- **When**: the *fact* that a value is missing carries signal (e.g., a medical test not ordered suggests the doctor didn't suspect the condition)
- **Cost**: adds a binary column per flagged feature, increases dimensionality
- **Risk**: low — worst case the network ignores the flag column

---

## Outliers

### Remove outlier rows
- **When**: outliers are clearly erroneous (data entry errors, sensor glitches), small count (<1%)
- **Cost**: lose data points, reduces sample size
- **Risk**: if the "outliers" are real extreme cases, removing them blinds the model to the tails

### Clip / Winsorize to bounds
- **When**: outliers are plausible but extreme, you want to limit their influence without removing data
- **Cost**: compresses the tails, the model can't distinguish between genuinely extreme and clipped values
- **Risk**: if the tails carry signal (e.g., fraud detection), clipping destroys the signal

### Transform (log, sqrt, Box-Cox)
- **When**: the feature has a right-skewed distribution with a long tail, the "outliers" are just the tail of a skewed process
- **Cost**: changes the feature's scale and interpretation, requires inverse-transform for interpretability
- **Risk**: log(0) is undefined — need to handle zeros. Doesn't help with true erroneous values.

### Keep outliers, let the model learn
- **When**: large dataset, the model architecture handles outliers well (tree-based) or you're using batch normalisation, the outliers are real
- **Cost**: slower convergence for gradient-based methods, may require larger model capacity
- **Risk**: neural networks with gradient descent are sensitive to extreme values — can destabilise training

---

## Class Imbalance

### Random oversampling (duplicate minority rows)
- **When**: moderate imbalance (2–10x), small dataset where every sample matters
- **Cost**: exact duplicates can cause overfitting to the minority class
- **Risk**: the model memorises minority examples rather than learning generalisable patterns

### SMOTE (Synthetic Minority Oversampling)
- **When**: moderate imbalance, tabular data with meaningful feature space geometry
- **Cost**: generates synthetic samples that may not be realistic, adds preprocessing complexity
- **Risk**: in high-dimensional or sparse data, SMOTE can create noisy samples in uninformative regions

### Random undersampling (drop majority rows)
- **When**: large dataset where discarding majority data still leaves enough signal, or as a quick baseline
- **Cost**: throws away data — potentially a lot of it
- **Risk**: may discard informative majority-class examples, reduces model's ability to learn the majority distribution

### Class-weighted loss function
- **When**: any imbalance level, especially when you don't want to modify the data itself
- **Cost**: no data modification needed — just a training config change. May require tuning the weight ratio.
- **Risk**: can cause the model to be overconfident on the minority class, leading to more false positives

### Data augmentation (images, text)
- **When**: image or text data, moderate to severe imbalance, you have domain-appropriate augmentations
- **Cost**: increases training time, requires choosing augmentations that preserve label validity
- **Risk**: bad augmentations (e.g., flipping a digit "6" to make a "9") corrupt labels

### Collect more data
- **When**: severe imbalance and the minority class is underrepresented because it's rare in the real world
- **Cost**: time and money, may require targeted collection strategies
- **Risk**: new data may have different distribution characteristics — requires re-profiling

---

## Duplicates

### Remove exact duplicates
- **When**: always safe for exact row copies (same values in every column), especially if they inflate one class
- **Cost**: reduces dataset size
- **Risk**: very low — exact duplicates are almost never intentional

### Fuzzy deduplication (near-duplicates)
- **When**: text data with minor variations, images that are crops/resizes of the same source
- **Cost**: requires choosing a similarity threshold (too aggressive = data loss, too lenient = duplicates remain)
- **Risk**: may remove valid similar-but-different examples (e.g., two patients with similar symptoms)

### Keep duplicates for augmentation
- **When**: very small dataset, duplicates are from legitimate repeated observations
- **Cost**: inflates the apparent dataset size, can bias evaluation metrics
- **Risk**: if duplicates land in both train and test splits, evaluation metrics are unreliable (data leakage)

---

## Feature Selection

### Drop low-importance features
- **When**: features with near-zero variance, no correlation with target, or consistently flagged as unimportant by preliminary models
- **Cost**: may lose weak but collectively useful signal
- **Risk**: importance metrics can be misleading in high-correlation settings (one of a correlated pair may look unimportant)

### Drop multicollinear features
- **When**: correlation > 0.8–0.9 between feature pairs, want to reduce dimensionality
- **Cost**: lose one feature per correlated pair — choose the one with more missing data or lower target correlation
- **Risk**: in neural networks, multicollinearity is less harmful than in linear models — may be unnecessary

### Dimensionality reduction (PCA, autoencoders)
- **When**: hundreds of features, many correlated, want a compact representation
- **Cost**: loses interpretability, PCA components don't map to original features
- **Risk**: PCA preserves variance, not predictive power — high-variance noise dimensions can dominate

### Keep all features
- **When**: neural network with enough capacity, regularisation in place (dropout, weight decay), not too many features (<100)
- **Cost**: longer training time, higher memory usage
- **Risk**: neural networks can learn to ignore irrelevant features, but noisy features can slow convergence

---

## Data Splitting

### Random split (train/val/test)
- **When**: data is i.i.d., no temporal or group structure
- **Cost**: simple, standard — 70/15/15 or 80/10/10
- **Risk**: if data has temporal ordering, random split causes leakage (future predicting past)

### Stratified split
- **When**: classification with class imbalance — preserves class proportions in each split
- **Cost**: slightly more complex, but almost always worth it for imbalanced data
- **Risk**: very low

### Temporal split
- **When**: time-series or time-stamped data — train on past, validate/test on future
- **Cost**: may have different distributions across time (concept drift)
- **Risk**: if you don't split temporally and the data is temporal, your evaluation is lying to you

### Group split
- **When**: multiple samples per entity (e.g., multiple images per patient, multiple transactions per user)
- **Cost**: ensures no entity appears in both train and test
- **Risk**: if you don't group-split, the model learns to recognise entities, not patterns — evaluation is inflated
