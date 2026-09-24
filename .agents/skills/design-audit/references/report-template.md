# Report template

The structure the synthesized report follows. Order is deliberate: the verdict
comes first (a busy reader may stop after the summary), the evidence supports it
below, and the inventories anchor it at the end. Fill every section from the lens
briefs — this template organizes findings, it does not invent them. Drop a
section only if its lens was explicitly out of scope, and say so.

---

```markdown
# Design audit: [Section Name] — [date]

## Summary
- **Section:** [what this section covers — screens and purpose]
- **Audit Mode:** [Standard | Deep Audit]
- **Verdict:** [Redesign | Refine | Accept] — [one sentence why]
- **Overall drift severity:** [Systemic | Localized | None]
- **The three things that matter most:** [3 bullets — the findings that drive
  the verdict, each traceable to a lens]

## Drift findings (top 5)

### 1. [Finding title — names the drift / state gap / latency / leakage]

**Drift type — [Token | Pattern | Hierarchy | State Gap | Latency | Leakage]**: [One paragraph explaining the
finding, grounded in the actual product. Reference specific screens, elements,
and measured values. Use LANGUAGE.md vocabulary.]

**Evidence:** [Specific files, elements, values. Measurable where possible.]

**Lenses that surfaced this:** [which lenses independently found this]

**Confidence:** [High | Medium | Low]

**Question asked:** [The Socratic question posed to the user]

**User's response:** [Captured faithfully]

**Decision:** [Fix / Leave / Defer — and why]

**Recommendation** (if any):
- [Concrete change]
- Scope: [screens/components affected]
- Drift eliminated: [what becomes consistent]

### 2. [Next finding]
...

## Deep Audit Metrics (if Deep Audit performed)

### 1. The 9 UI States Matrix
| Screen / Component | Ideal | Empty | Loading | Partial | Error | Disabled | Offline | Auth | Overflow |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `[component path]` | ✅ | ❌ State Gap | ✅ Skeleton | ✅ | ❌ No recovery | ✅ | N/A | N/A | ✅ |

### 2. Micro-Interactions & Feedback Latency
- **Feedback Latency Average:** [e.g. 40ms — Pass | 250ms — Sluggish]
- **Transition Easing:** [e.g. 80% ease-out, 20% linear]
- **GPU Acceleration Rate:** [e.g. 90% transform/opacity]
- **`prefers-reduced-motion` Support:** [Pass | Fail]

### 3. Design System Debt & Token Leakage
- **Total Declarations:** [Count]
- **Unmapped Hardcoded Declarations:** [Count]
- **Token Leakage Ratio:** [X.X%]
- **Variant Inflation Instances:** [Count]

---

## Per-lens summaries

### 1. Visual consistency & tokens
- Headline (≤2 sentences).
- **Token coverage:**

  | Category | Total unique values | Matching tokens | Drift % |
  | --- | --- | --- | --- |
  | Colors | | | |
  | Spacing | | | |
  | Font sizes | | | |
  | Border radius | | | |
  | Shadows | | | |

- One-offs listed.
- Lens verdict: [Redesign | Refine | Accept]

### 2. Typography & hierarchy
- Headline.
- **Type scale:**

  | Level | Size | Ratio to next | Usage |
  | --- | --- | --- | --- |

- Weight and style inventory.
- Contrast violations listed with ratios.
- Lens verdict.

### 3. Layout & spacing
- Headline.
- **Spacing inventory:**

  | Value | Frequency | Matches scale? |
  | --- | --- | --- |

- Grid alignment violations.
- Target size violations.
- Lens verdict.

### 4. Accessibility & inclusivity
- Headline.
- **WCAG 2.2 AA checklist:**

  | Checkpoint | Pass/Fail | Evidence |
  | --- | --- | --- |

- Lens verdict.

### 5. Interaction & UX patterns
- Headline.
- **Heuristic evaluation:**

  | Heuristic | Relevant? | Finding |
  | --- | --- | --- |

- Missing patterns (empty states, loading, errors).
- Lens verdict.

## Pain points (confirmed by user)

- [Design friction the user named]

## Growth directions (confirmed by user)

- [Where the design is heading]

## Also noticed, not prioritized

- [One-line findings that didn't make the top 5]

## Changes made

- [Description of design change]
- Commit: `[hash]`

## Drift inventory (consolidated)

All unique design values extracted across all lenses, de-duplicated.

### Colors
| Value | Token match? | Used in | Contrast (against bg) |
| --- | --- | --- | --- |

### Spacing
| Value | Matches scale? | Frequency |
| --- | --- | --- |

### Typography
| Size | Weight | Line-height | Usage | Scale ratio |
| --- | --- | --- | --- | --- |
```

---

## Filling notes

- **Lead with the verdict.** The summary states the call up front; don't bury
  it under an inventory.
- **Values show their source.** Every drift claim names the file, element, and
  measured value. No free-floating observations.
- **Thin is honest.** If a lens found nothing, say "no drift found" — don't pad
  to match the others.
- **Confidence is everywhere material.** Tag findings; make the verdict no
  lighter than the most severe lens.
