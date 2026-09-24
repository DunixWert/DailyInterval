# Standard design audit

## Scope and evidence

Read the section's screens, state variants, styles, shared components, and relevant token authority. Run the product when possible and inspect representative viewport and interaction states.

Evaluate the five lenses in [lenses.md](lenses.md):

1. Visual consistency and tokens
2. Typography and hierarchy
3. Layout and spacing
4. Accessibility and inclusivity
5. Interaction and UX patterns

Use parallel read-only agents when delegation is available and the section is large enough to benefit. Follow [orchestration.md](orchestration.md), staying within the runtime's concurrency limit; otherwise evaluate lenses sequentially. Missing rendered evidence is a named gap, not an assumed pass or failure.

**Complete when:** each relevant lens returns evidence or an explicit evidence gap, and measured values are traceable to their source or rendered state.

## Synthesize

Use [synthesis.md](synthesis.md) to de-duplicate drift, reconcile conflicts, assign confidence, and choose **Redesign**, **Refine**, or **Accept**. Rank at most five findings by user impact, cross-lens convergence, confidence, and reach.

In an interactive audit, explain each retained finding from the actual product and ask whether the divergence is intentional. In an autonomous audit, record design-intent assumptions as open questions rather than decisions.

**Complete when:** the verdict follows from traceable evidence and each retained finding separates observation, interpretation, and user decision or open question.

## Report

Write `reports/<section>.md` using [../REPORT-FORMAT.md](../REPORT-FORMAT.md). Preserve actual user responses; never invent them. Include the consolidated inventory only to the level supported by the collected evidence.
