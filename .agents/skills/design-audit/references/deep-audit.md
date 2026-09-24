# Deep design audit

Read [../DEEPENING.md](../DEEPENING.md) and [deep-lenses.md](deep-lenses.md). Scope the target screens, components, states, and rendered flows.

Evaluate:

1. Micro-interactions and motion
2. The nine UI states
3. Micro-copy and voice ergonomics
4. Design-system debt
5. Cognitive ergonomics

Parallelize independent read-only lenses when delegation is available and useful, staying within the runtime's concurrency limit. Otherwise run them sequentially. Measurements such as feedback latency, state coverage, contrast, and token leakage must describe their collection method; use “not measured” when the environment cannot support a valid measurement.

Synthesize with [synthesis.md](synthesis.md). A severe accessibility or recoverability failure can cap the overall verdict even when other lenses are coherent.

Write the report using [../REPORT-FORMAT.md](../REPORT-FORMAT.md), including only deep metrics actually collected.

**Complete when:** each relevant deep lens has evidence or a named gap, the state matrix is traceable to inspected states, and the verdict follows from the strongest supported findings.
