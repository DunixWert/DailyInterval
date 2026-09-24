# Synthesis — turning five briefs into one verdict

Synthesis is the orchestrator's job and the point of the fan-out. The sub-agents
gathered evidence; synthesis is where it becomes a prioritized set of findings
and a verdict. Concatenating five briefs is *not* synthesis — the value is in the
cross-lens judgement the individual sub-agents couldn't make because none of them
saw the others' findings.

Work through these four moves in order.

## 1. Merge and de-duplicate inventories

Combine every lens's inventory table into one unified drift inventory. Then:

- **Collapse duplicates** — a color value flagged by both the token lens and the
  accessibility lens is one finding, not two. Merge them, noting which lenses
  independently surfaced it.
- **Flag cross-lens amplification** — when the same element appears in multiple
  lenses (a button with wrong color *and* wrong contrast *and* wrong spacing),
  it's a convergence point. These are the strongest findings because multiple
  independent evaluations agree something is off.
- **Rate the evidence base** — is the drift measurable (High confidence:
  extracted CSS values differ from tokens) or perceptual (Medium/Low
  confidence: "this feels inconsistent")? Measurable drift gets priority.

## 2. Reconcile conflicts between lenses

The lenses overlap on purpose, so they *will* sometimes disagree. Surface the
conflict as a finding:

| Tension | What it usually means | How to resolve |
| --- | --- | --- |
| Token lens says consistent **vs.** accessibility lens says fails contrast | the system's own tokens are accessible-unaware | the accessibility finding wins — conformance to a broken system is still broken |
| Typography lens says clear hierarchy **vs.** interaction lens says weak affordance | visual order works but interactive elements don't signal their role | both findings stand — they're different kinds of drift |
| Layout lens says spacing is consistent **vs.** visual-consistency lens flags one-off values | the one-offs might be intentional responsive adjustments | check whether the values appear at specific breakpoints; if so, mark as intentional variation, not drift |
| Accessibility lens says pass **vs.** interaction lens says poor feedback | technically accessible but practically frustrating | the interaction finding stands — accessibility compliance is a floor, not a ceiling |

For each material conflict: state it, say which lens's evidence is stronger and
why, and either resolve it or explicitly flag it as an open question for the
Socratic phase.

## 3. Assign overall drift severity and verdict

The verdict is **capped by the most severe lens** — not an average. A product
with perfect typography but broken accessibility is not "Refine."

- **Redesign** — at least one lens found systemic drift: no coherent token
  system, fundamentally broken hierarchy, pervasive accessibility failures, or
  interaction patterns that actively mislead. The section needs rethinking, not
  patching.
- **Refine** — drift is real but localized: specific tokens not followed,
  a few contrast failures, some spacing inconsistencies. Targeted fixes will
  resolve it without rethinking the design.
- **Accept** — no meaningful drift found. The section is coherent, accessible,
  and follows established patterns. Zero recommendations is a valid outcome.

## 4. Rank findings for the Socratic phase

Select the **top 5 findings** by this priority:

1. **Cross-lens convergence** — findings surfaced by multiple lenses
   independently. Strongest signal.
2. **High confidence, high friction** — mechanically measurable drift that
   affects user experience (accessibility failures, broken parity on primary
   actions).
3. **Systemic over isolated** — a pattern that drifts across many screens beats
   a one-off anomaly on a single screen.

List remaining findings as "also noticed, not prioritized" — one line each.
These enter the report but not the Socratic conversation.

---

## The failure modes synthesis exists to prevent

- **Additive optimism** — five lenses each reporting "mostly fine" doesn't make
  the design fine; drift might be distributed across all five.
- **Compliance-as-quality** — passing WCAG doesn't mean the design is good;
  accessibility is a floor. The interaction and hierarchy lenses catch what
  compliance misses.
- **Buried conflict** — the tidy report that never mentions the two lenses
  disagreed. Surface it.
- **The inventory with no verdict** — findings without a decision. The report
  must choose Redesign / Refine / Accept.
