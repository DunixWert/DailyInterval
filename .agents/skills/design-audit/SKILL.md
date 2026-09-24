---
name: design-audit
description: Stateful design audit—maps screens, measures design drift, and tracks evidence and decisions across sessions.
disable-model-invocation: true
---

# Design Audit

Audit a product for **drift**: divergence from its intended tokens, patterns, hierarchy, or interaction conventions. Ground findings in rendered behavior and source evidence, then preserve the audit state for later runs.

## State

Use `docs/design-audit/` unless the repository already establishes another location:

- `screen-map.md` inventories user-facing views and meaningful states.
- `tracker.md` records audit status, baseline commit, and verdict.
- `reports/<section>.md` records evidence, decisions, inventories, and recommendations.

Do not require location confirmation when the default is safe and unused; state the path and continue. Use [TRACKER-FORMAT.md](TRACKER-FORMAT.md) and [REPORT-FORMAT.md](REPORT-FORMAT.md) when writing artifacts.

## Route

- No screen map: read [references/initialize.md](references/initialize.md).
- Unchecked section: read [references/standard-audit.md](references/standard-audit.md).
- User requests micro-interactions, state completeness, cognitive ergonomics, or design debt: read [references/deep-audit.md](references/deep-audit.md).
- Completed section: read [references/re-audit.md](references/re-audit.md).
- User asks to apply recommendations: read [references/implement.md](references/implement.md).

If no section is named, inspect the tracker and recommend the next coherent user flow. Ask only when the choice materially changes the audit.

## Audit standard

First establish the nearest design authority: formal tokens and components, documented brand guidance, or the product's dominant patterns. Use [LANGUAGE.md](LANGUAGE.md) to classify findings.

Every finding must name the screen or state, element, measured value or observed behavior, authority it diverges from, and confidence. Source inspection can establish implementation facts; visual, responsive, focus, and motion claims require a rendered product or must be marked unverified.

Keep at most five active findings per section. A section may receive an **Accept** verdict with no recommendations.

## Collaboration

For interactive use, present one material finding and one focused question at a time. For autonomous or report-only requests, complete the evidence pass and record unresolved design-intent questions instead of blocking.

End with a compact summary of screens and states examined, retained findings, recommendations, and verdict.
