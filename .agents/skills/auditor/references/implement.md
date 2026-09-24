# Implement accepted recommendations

Implementation is a separate action from auditing. Apply only recommendations the user accepted or explicitly asked the agent to fix.

Prefer existing patterns, standard-library mechanisms, existing dependencies, and the smallest coherent diff. Read [../DEEPENING.md](../DEEPENING.md) when changing seams across dependencies. Verify behavior through the affected module's real interface.

Clean-room naming evaluation is optional. Use it only when a finding specifically concerns a misleading name or unsafe export and delegation is available. Give an evaluator either the symbol name or a redacted one-sentence responsibility—not the intended answer—and treat its response as evidence, not an automatic rename mandate.

Inline or delete a single-caller module only when doing so improves locality without hiding a reusable concept. Hide unsafe raw exports when callers have one canonical safe entrypoint.

**Complete when:** accepted findings are resolved, relevant checks pass, and the report records what changed. After the user commits, capture `git rev-parse HEAD` and update the tracker baseline.
