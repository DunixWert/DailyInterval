# Feature Documentation Format

Structure for feature documents written to `docs/forge/<feature-name>.md` during Step 6.

This document is the **handoff to the next agent**. It should be readable in one pass — if it exceeds ~60 lines, cut. Every line earns its place by answering one of: what was built, what do I build on, where do I plug in.

## Structure

```markdown
# Feature: [Name]

**Created**: [date]
**Commit**: `[hash]`

## What was built

[2–3 sentences. What the feature does, its scope, and any key constraints.
Not how it works internally — just what it is and where it fits.]

## Architecture pillars

Stable modules this feature depends on. Build on these — don't modify them.

| Module | Export | Description | Callers |
|--------|--------|-------------|---------|
| `path/to/file.ts` | `functionName()` | [one-line description] | ~N |
| `path/to/other.ts` | `ClassName` | [one-line description] | ~N |

## Seams (extension points)

Where to plug in new functionality for this feature.

| File | Seam | Growth direction |
|------|------|-----------------|
| `path/to/file.ts` | `InterfaceName` | [which growth direction this seam serves] |
| `path/to/other.ts` | `adapterSlot` | [growth direction] |

## Growth directions

- [Direction 1 — one sentence]
- [Direction 2 — one sentence]

## Files

- `path/to/file.ts` [NEW] — [one-line description]
- `path/to/existing.ts` [MODIFIED] — [what changed]
```

## Rules

### Architecture pillars

A pillar is a module with **high fan-in** (many callers across the codebase) and **low churn** (stable over time). These are the load-bearing modules the next agent needs to know exist.

- List only modules the feature **structurally depends on** — not every import.
- Approximate caller count gives the next agent a sense of how central the module is.
- If the feature introduced a new module that is *itself* becoming a pillar (high expected fan-in), list it with a note: `[NEW — expected pillar]`.
- Don't list trivial utilities (string helpers, type guards) unless the feature relies on them in a non-obvious way.

### Seams

Mirror the `forge:` code comments from Step 5. Each seam entry names:
- The file and the interface/adapter slot
- Which growth direction from Step 1 the seam serves

This is the "where do I plug in" answer for the next agent.

### Brevity

The document exists for agents, not for humans writing prose. Every section should be scannable:
- Tables over paragraphs
- One-line descriptions, not explanations
- If a section has zero entries (e.g., no modifications, only new files), omit the section entirely
