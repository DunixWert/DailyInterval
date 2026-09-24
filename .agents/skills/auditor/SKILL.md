---
name: auditor
description: Stateful codebase audit—maps modules, tracks progress with git commits, and teaches architecture through evidence-backed questions.
disable-model-invocation: true
---

# Auditor

Audit a codebase for **depth**: whether modules hide complexity behind useful interfaces or push it into callers. Keep the audit state in the repository so later runs can continue from evidence rather than rediscovering the system.

## State

Use `docs/audit/` unless the repository already establishes another location:

- `module-map.md` inventories source modules by natural codebase section.
- `tracker.md` records audit status and the commit used as the baseline.
- `reports/<section>.md` records evidence, user decisions, and recommendations.

Do not require a location confirmation when the default is safe and unused; state the chosen path and continue. Use [TRACKER-FORMAT.md](TRACKER-FORMAT.md) and [REPORT-FORMAT.md](REPORT-FORMAT.md) when writing these artifacts.

## Route

- No module map: read [references/initialize.md](references/initialize.md).
- Unchecked section: read [references/audit.md](references/audit.md).
- Completed section: read [references/re-audit.md](references/re-audit.md).
- User asks to apply recommendations: read [references/implement.md](references/implement.md).

If no section is named, inspect the tracker and recommend the next coherent section. Ask only when several choices would materially change the work.

## Audit standard

Use [LANGUAGE.md](LANGUAGE.md) when classifying findings. Every finding must cite concrete files and callers, explain the maintenance or user-facing friction, and distinguish observation from inference. Rank evidence; do not turn every imperfection into a recommendation.

Keep at most five active findings per section. A section may pass with no recommendations.

## Collaboration

For interactive use, present one material finding and one focused question at a time. For autonomous or report-only requests, complete the evidence pass and record unresolved product questions explicitly instead of blocking the audit.

End with a compact count of modules examined, findings retained, and recommendations made.
