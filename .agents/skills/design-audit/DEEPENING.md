# Deepening

Methodology for escalating a surface design audit into a **Deep Design Audit**. Reached when the user requests a "deep audit", "micro-interaction review", "state completeness check", or "design debt audit".

Deepening evaluates the operational feel, interactive edge cases, text ergonomics, component architecture, and cognitive density of the product.

## The 5 Deep Lenses

A deep design audit fans out across five specialized deep lenses (see [references/deep-lenses.md](references/deep-lenses.md) for full sub-agent contracts):

1. **Micro-Interactions & Motion Choreography** — Triggers, 4-part interaction model, feedback latency (<100ms), transition timing (150–300ms), physics easing, hover/active/focus affordance, and `prefers-reduced-motion`.
2. **UI State Completeness & Edge Cases** — Audit against the **9 UI States Matrix** to uncover missing or unstyled views.
3. **Micro-Copy & UX Writing Ergonomics** — Action-verb CTAs, persistent form labels, 3-part error framing (Problem + Cause + Recovery), inline guidance, and tone coherence.
4. **Design System Debt & Component Governance** — Token leakage ratio, hardcoded style overrides, variant inflation index, and component interface depth.
5. **Cognitive Ergonomics & Spatial Efficiency** — Hick's Law (choice density), Fitts's Law (target scaling & placement), visual noise ratio, and progressive disclosure.

---

## The 9 UI States Matrix

Every screen or interactive component in a deep audit is evaluated against nine states:

| # | State | Description | Common Failure |
| --- | --- | --- | --- |
| 1 | **Ideal** | Standard view with complete, representative data | Default view looks good, but breaks under long strings |
| 2 | **Empty** | First-use, zero-data, or cleared search results | Blank white screen with no call-to-action or guidance |
| 3 | **Loading / Skeleton** | Initial data fetch or async submission in progress | Layout shifts (CLS), un-sized spinners, blank flashes |
| 4 | **Partial** | Incomplete setup, single item, or sparse data | Layout collapses or awkward white space |
| 5 | **Error** | Form validation, network failure, or API rejection | Vague error text ("Error 500"), missing recovery action |
| 6 | **Disabled** | Action unavailable due to missing prerequisites | Grayed out button with zero explanation of why disabled |
| 7 | **Offline / Reconnecting** | Network connectivity lost or degraded | Silent action failure, lost form inputs |
| 8 | **Auth / Permission** | Gated view or restricted tier action | Abrupt redirect or raw permission error string |
| 9 | **Overflow / Truncation** | Unusually long user text, localized strings, 404 assets | Text clipping without ellipsis/tooltip, layout wrapping bugs |

---

## Deep Socratic Questions

When presenting deep audit findings during the Socratic teaching phase, use questions focused on behavior and edge cases:

- **Micro-Interactions**: "When the user clicks 'Save', there is a 400ms delay before any visual feedback appears. Is that latency noticeable to users, or could we show an instant optimistic state within 50ms?"
- **UI State Completeness**: "If the search query returns zero items, the screen renders an empty white box with no message. Should we add an empty state with a 'Clear filters' button?"
- **Micro-Copy**: "This error dialog says 'Invalid parameters provided.' Does that give the user enough context to fix their input, or should we state which field failed and how to correct it?"
- **Token Leakage**: "This modal uses hardcoded `#1e293b` and `padding: 13px` while the rest of the app uses `$color-slate-800` and `$spacing-4` (16px). Should we refactor this to use system tokens?"
- **Cognitive Ergonomics**: "This dashboard presents 18 un-grouped action buttons simultaneously on load. Would progressive disclosure help users focus on their primary task first?"

---

## Completion Criteria

A deep audit phase is complete when:

1. **State Matrix Evaluated**: Every screen in scope has been audited against all 9 UI states. Unhandled states are logged as **state gaps**.
2. **Token Leakage Calculated**: Total hardcoded CSS/style overrides are inventoried and expressed as a leakage percentage against total declarations.
3. **Micro-Interaction Latency Verified**: Every interactive component's feedback delay and motion duration has been measured or code-inspected.
4. **Deep Findings Prioritized**: The top 5 deep findings (ranked by friction evidence and cross-lens convergence) have been presented through Socratic questioning.
