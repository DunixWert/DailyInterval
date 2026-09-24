# Report Format

Structure for per-section audit reports written to `docs/audit/reports/<section-name>.md`.

The report reflects the **actual conversation** — not a template filled with generic observations. If the teaching exchange with the user revealed that a finding doesn't matter, it doesn't appear in the report.

## Structure

```markdown
# Audit Report: [Section Name]

**Last audited**: [date]
**Baseline commit**: `[hash]`
**Status**: [In Progress | Complete]

## Findings

### 1. [Finding title — names the problem concisely]

**Concept — [Term]**: [One paragraph explaining the architectural concept,
grounded in the user's actual code. Reference specific files. Use LANGUAGE.md
vocabulary.]

**Friction**: [What specifically hurts — which files, which callers, what
breaks or slows down. No theoretical concerns.]

**Question asked**: [The Socratic question that was posed]

**User's response**: [What the user said — captured faithfully]

**Decision**: [What was decided — fix it, leave it, defer it, and why]

**Recommendation** (if any):
- [Concrete change, stated in one sentence]
- Cost: [files touched, tests affected, risk]
- Kill ratio: [lines/modules deleted vs added]

### 2. [Next finding]
...

## Pain Points (confirmed by user)

- [Pain point the user named, even if the scan didn't catch it]
- [Another pain point]

## Growth Directions (confirmed by user)

- [Direction the user named]
- [Another direction]

## Also Noticed, Not Prioritized

- [One-line description of a finding that didn't make the top 5]
- [Another]

## Changes Made

- [Description of structural change]
- [Another change]
- Commit: `[hash]`
```

## Re-audit appendix

When re-auditing a section, append a new dated section below the original — don't overwrite:

```markdown
---

## Re-audit: [date]

**Previous commit**: `[old hash]`
**New baseline**: `[new hash]`
**Changes since last audit**: [summary of what changed]

### New findings
...

### Previously identified — status update
- [Finding from original audit]: [resolved / unchanged / worsened]
```

## Diagram usage

Use Mermaid fenced code blocks when a diagram adds clarity — dependency graphs, call flows, before/after comparisons. Not mandatory for every finding. When Mermaid fights the layout, use a plain-text ASCII diagram instead.

## Tone

Plain English, concise. Architectural terms come from [LANGUAGE.md](../auditor/LANGUAGE.md). Concision is not an excuse to drift from the glossary.

- Name the gain in glossary terms: *"locality: bugs concentrate in one module"*, *"leverage: one interface, N call sites"*
- Don't write *"easier to maintain"* or *"cleaner code"* — those aren't in the glossary
- No hedging, no throat-clearing
- If a sentence could be a bullet, make it a bullet
