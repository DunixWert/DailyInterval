# Report Format

Structure for per-section audit reports written to `docs/design-audit/reports/<section-name>.md`.

The report reflects the **actual conversation** — not a template filled with generic observations. If the Socratic exchange revealed that a finding doesn't matter, it doesn't appear in the report.

## Structure

```markdown
# Design Audit Report: [Section Name]

**Last audited**: [date]
**Baseline commit**: `[hash]`
**Verdict**: [Redesign | Refine | Accept]

## Drift Findings

### 1. [Finding title — names the drift concisely]

**Drift type — [Token | Pattern | Hierarchy]**: [One paragraph explaining the
drift, grounded in the actual product. Reference specific screens, elements, and
values. Use LANGUAGE.md vocabulary.]

**Evidence**: [What specifically drifted — which screens, which elements, what
values. Measured values where possible: "the card uses 14px padding while the
design system token is 16px."]

**Question asked**: [The Socratic question that was posed]

**User's response**: [What the user said — captured faithfully]

**Decision**: [What was decided — fix it, leave it, defer it, and why]

**Recommendation** (if any):
- [Concrete change, stated in one sentence]
- Scope: [screens touched, components affected, risk]
- Drift eliminated: [what becomes consistent after the fix]

### 2. [Next finding]
...

## Pain Points (confirmed by user)

- [Design friction the user named, even if the scan didn't catch it]
- [Another pain point]

## Growth Directions (confirmed by user)

- [Where the design is heading — rebrand, dark mode, responsive redesign]
- [Another direction]

## Also Noticed, Not Prioritized

- [One-line description of drift that didn't make the top 5]
- [Another]

## Changes Made

- [Description of design change]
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

### New drift findings
...

### Previously identified — status update
- [Finding from original audit]: [resolved | unchanged | worsened]
```

## Diagram usage

Use Mermaid fenced code blocks when a diagram clarifies a layout issue, a component relationship, or a before/after comparison. Not mandatory. When Mermaid fights the layout, use plain-text ASCII instead.

## Tone

Plain English, concise. Design terms come from [LANGUAGE.md](LANGUAGE.md).

- Name the drift type: *"token drift: the card's border-radius is 6px while the system token is 8px"*
- Name what the fix gains: *"parity: all cards share one radius"*, *"hierarchy: the primary CTA reclaims visual weight"*
- No hedging, no throat-clearing
- If a sentence could be a bullet, make it a bullet
