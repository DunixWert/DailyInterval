# Design Phase

Your goal is to transform the discovery outputs into a robust, edge-resistant technical plan.

## 1. User Flow & UX
*   **Objective**: Map out the exact interactions for happy paths, failure paths, and edge states.
*   **Directive**: Ask the user to walk through concrete scenarios step-by-step. Keep user interactions decoupled from specific UI layouts.
*   **Completion Criterion**: Every error state, connection drop, offline mode, and multi-user conflict has a documented resolution flow.

## 2. Data & Architecture
*   **Objective**: Specify where data is stored, mutated, and processed.
*   **Directive**: Interrogate performance guarantees, caching strategies, and offline-first validation requirements.
*   **Completion Criterion**: The complete lifecycle of the feature's data—including validation, deletion, and cross-entity ownership—is fully defined.

## 3. Edge Cases
*   **Objective**: Stress-test the design against failure modes.
*   **Directive**: Invent realistic failure scenarios. Actively challenge the design with race conditions, stale clients, database rollbacks, and concurrent mutations.
*   **Completion Criterion**: The technical plan specifies an exact mitigation path for every simulated failure scenario.