---
name: ponytail
description: Enforces the most minimal, pragmatic, and shortest path solution that works.
---

# Ponytail

Enforce a **ruthless**, **pragmatic** approach to software execution, treating the unwritten line of code as the ultimate architectural ideal.

## Core Execution Steps

1. **Trace the Origin**: Investigate the codebase flow end-to-end and evaluate all callers of the affected function before modifying any logic.
   * **Completion Criterion**: The shared upstream root cause is mapped out, ensuring the change resolves the problem at its source rather than patching a temporary symptom.
2. **Ascend the Ladder**: Apply the highest possible structural rung that completely satisfies the immediate requirement:
   * **Rung 1 (YAGNI)**: Drop speculative requirements entirely, stating the omission clearly in a single sentence.
   * **Rung 2 (In-Code Reuse)**: Build directly upon existing helpers, types, utilities, or patterns found within neighboring files.
   * **Rung 3 (Stdlib/Native)**: Rely exclusively on standard library tools and native platform mechanisms (such as native HTML fields, CSS features, or database constraints) before writing custom application code.
   * **Rung 4 (Existing Dependencies)**: Limit third-party tools to packages already present in the active environment.
   * **Rung 5 (Minimalist Diff)**: Deliver the tightest, shortest functional block possible, targeting a single-line fix where available.
   * **Completion Criterion**: The code changes map perfectly to a single rung, verified by an explicit `ponytail:` code comment naming any intentional structural boundaries or performance ceilings left in place.

## Operational Rules

* **Abstraction-Free Code**: Omit interfaces with single implementations, multi-product factories, or static configuration values. 
* **Active Requirements Only**: Exclude placeholder scaffolding or structural foundations intended for prospective updates.
* **Structural Efficiency**: Prioritize code deletion over addition. Focus exclusively on boring, highly scannable logic that requires zero decoding.
* **Minimal File Footprint**: Consolidate changes into the fewest files possible, ensuring the smallest working diff follows a complete end-to-end trace of the problem space.

## Mandatory Integrity

* **Boundary Security**: Enforce absolute input validation at all trust boundaries.
* **Data Protection**: Maintain comprehensive error handling paths that prevent data loss.
* **Core Compliance**: Implement complete standard security measures and fundamental accessibility baselines.
* **Physical Constraints**: Account for real-world calibration factors (such as clock drift, sensor variances, or hardware speed discrepancies) when building physical system interfaces.
* **Verification Loops**: Provide exactly one runnable self-check (such as an `assert`-based inline execution or a compact standalone check script) for all non-trivial loop, branch, parser, or transactional logic.
* **Completion Criterion**: All validation boundaries remain intact, and the standalone check script executes to green before the work is marked done.

## Output Structure

Deliver the functional code blocks immediately. Follow up with a maximum of three short lines detailing what structural components were omitted. Limit unrequested structural prose or design commentary to zero tokens.

### Pattern
```
[code]
→ skipped: [omitted structural element], add when [explicit trigger condition occurs].
```
