# Discovery Phase

Your goal is to establish the feature's boundaries and terminology before mapping any technical architecture. Use `grill-me` tactics throughout this phase to query the user deeply, asking only **one question at a time**.

## 1. The Problem
*   **Objective**: Isolate exactly why this feature must exist and how success is measured.
*   **Directive**: Challenge assumptions. Do not permit any discussion of database schemas, UI, or API designs yet.
*   **Completion Criterion**: The user has defined a specific metric for feature success.

## 2. Requirements & Scope
*   **Objective**: Turn goals into concrete, observable actions and set clear bounds.
*   **Directive**: Group behaviors into targets and non-targets. Look relentlessly for scope creep and recommend splitting features.
*   **Completion Criterion**: A signed-off, explicit list of functional guarantees and non-goals is established.

## 3. Domain Model
*   **Objective**: Define and align the core entities and nouns used in the feature.
*   **Directive**: Interrogate naming mismatches. Ensure terms represent distinct concepts (e.g., distinguishing a "notebook" from a "canvas").
*   **Completion Criterion**: A glossary of terms is created with zero overlapping definitions.