# Deep Design Lenses

Detailed specification for the **five deep design lenses**. Each lens becomes one sub-agent during a Deep Design Audit pass (see [orchestration.md](orchestration.md)).

---

## Lens A — Micro-Interactions & Motion Choreography

**Owns the decision:** Does every interactive element provide immediate, predictable, physics-informed feedback without causing cognitive distraction, layout shifts, or motion sensitivity?

What to examine:

- **The 4-Part Micro-Interaction Model**:
  1. *Trigger*: Is the initiation point clear? Are hover, focus, and active states distinct?
  2. *Rules*: Are interaction boundaries consistent? What happens if a trigger is spammed?
  3. *Feedback*: Is visual/audio/haptic response initiated in <100ms? Is feedback visible at the locus of user attention?
  4. *Loops & Modes*: Do toggles clearly reflect state? Do spinners indicate ongoing progress?
- **Timing & Easing**:
  - Durations: 150–200ms for small UI transitions (toggles, tooltips); 250–300ms for large transitions (modals, drawers).
  - Easing curves: `ease-out` for entering elements, `ease-in` for exiting elements, cubic-bezier for physics feel. Linear easing on spatial movement is a finding.
- **Layout Stability (CLS & INP)**: Do animations cause surrounding content to jump? Are properties animated via `transform` and `opacity` (GPU-accelerated) or via layout properties (`height`, `top`, `margin`)?
- **Motion Accessibility**: Is `prefers-reduced-motion` honored in CSS/JS? Can motion be toggled off?

**Completion criterion**: A micro-interaction inventory exists (component × trigger × feedback latency × transition timing × GPU acceleration pass/fail × reduced-motion support).

---

## Lens B — UI State Completeness & Edge Cases

**Owns the decision:** Are all 9 essential UI states explicitly designed and styled, or does the interface break under real-world data and network edge cases?

What to examine:

- **The 9 UI States**:
  1. *Ideal State*: Standard data rendering.
  2. *Empty State*: No records found, cleared filter, zero items in list.
  3. *Loading / Skeleton State*: Skeleton screens vs layout-shifting spinners.
  4. *Partial State*: 1 item in a multi-item grid or incomplete profile.
  5. *Error State*: Inline validation, banner warnings, API crash fallbacks.
  6. *Disabled State*: Clear visual indication and tooltip/explanation why.
  7. *Offline / Reconnecting State*: Connection drop handling & optimistic queueing.
  8. *Auth / Permission State*: Gated access visual cues.
  9. *Overflow / Truncation State*: String stress testing (long names, 404 image fallbacks).

**Completion criterion**: A 9-state matrix table exists (screen/component × 9 states marked handled/missing/unstyled). Every missing state is logged as a **state gap**.

---

## Lens C — Micro-Copy & UX Writing Ergonomics

**Owns the decision:** Is interface copy clear, active, concise, and reassuring, or does ambiguous text cause cognitive friction and hesitation?

What to examine:

- **CTA Action Pairings**: Do button labels state the exact action verb? ("Save changes" vs "OK"; "Delete project" vs "Submit").
- **Form Label Permanence**: Are input labels persistent (above or floating), or do they rely solely on disappearing placeholders?
- **3-Part Error Framing**:
  1. *Problem*: What went wrong?
  2. *Cause*: Why did it happen?
  3. *Recovery*: How can the user fix it right now?
- **Tone & Voice Consistency**: Is language consistent across success states, warnings, tooltips, and empty states? Are technical error codes exposed to non-technical users?
- **Cognitive Friction in Text**: Are sentences concise? Are double negatives avoided ("Uncheck to disable")?

**Completion criterion**: A micro-copy evaluation table exists (screen/component × text role × findings × 3-part error compliance).

---

## Lens D — Design System Debt & Component Governance

**Owns the decision:** Is component code clean, modular, and tokenized, or is design debt causing style fragmentation and maintenance friction?

What to examine:

- **Token Leakage Ratio**: Count hardcoded hex colors, arbitrary pixel values, and inline style overrides versus CSS custom properties / design tokens.
  $$\text{Token Leakage Ratio} = \frac{\text{Unmapped hardcoded declarations}}{\text{Total style declarations}} \times 100$$
- **Variant Inflation Index**: Count component variants that duplicate code instead of using composite primitives or prop flags.
- **Component Interface Depth**: Are component props simple and deep, or do callers have to supply massive inline style objects to customize basic appearance?
- **Seam Cleanliness**: Are style overrides leaking outside component boundaries and overriding global styles?

**Completion criterion**: Token leakage percentage calculated. Variant inflation instances listed with file paths and line numbers.

---

## Lens E — Cognitive Ergonomics & Spatial Efficiency

**Owns the decision:** Is the interface layout structured to minimize mental effort, or does visual noise cause cognitive fatigue?

What to examine:

- **Hick's Law (Choice Overload)**: Count the number of primary choices presented simultaneously per view. Views with >7 competing primary actions are flagged.
- **Fitts's Law (Target Geometry)**: Measure interactive target sizes (minimum 24×24px, recommended 44×44px) and distance from active cursor/thumb zones.
- **Visual Noise Ratio**: Evaluate decorative elements vs functional information elements.
- **Progressive Disclosure**: Is complex configuration hidden behind secondary disclosures (accordions, tabs, steps), or dumped onto a single view?

**Completion criterion**: Cognitive density assessment exists per view (primary action count, Fitts's target size violations, visual noise rating).

---

## Per-Lens Sub-Agent Brief Template (Deep Mode)

When launching deep lens sub-agents, pass this brief structure:

```
DEEP LENS: <Lens A | B | C | D | E>
SECTION: <screen or component directory>
DEEP AUTHORITY: <tokens file, design system docs, motion guidelines>

QUESTIONS TO ANSWER:
  - <3–5 specific questions from the lens specification above>

FRAMEWORKS TO APPLY:
  - <4-Part Model | 9 UI States Matrix | 3-Part Error Framing | Token Leakage Ratio | Hick's & Fitts's Laws>

OUTPUT CONTRACT:
  1. Headline (≤2 sentences): Summary of deep findings for this lens.
  2. Findings: Bullet points with file, element, line number, and confidence tag [High|Medium|Low].
  3. Matrix/Inventory Output: Filled framework table for this lens.
  4. Severity: [Redesign | Refine | Accept].
  5. Top Recommendation: One sentence high-impact fix.
```
