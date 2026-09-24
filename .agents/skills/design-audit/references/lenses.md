# Design lenses

A design-audit pass is decomposed into **five lenses**. Each lens becomes one
sub-agent (see [orchestration.md](orchestration.md)). Together they answer the
question: *is this product's design coherent and intentional, or has it drifted —
and where?*

Run all five by default. Drop a lens only when the user scopes the request
narrowly (e.g. "just check the accessibility") — and say which lenses you
skipped so the gap is visible.

| # | Lens | The question it owns | Primary frameworks |
| --- | --- | --- | --- |
| 1 | **Visual consistency & tokens** | Is the design system coherent — are values used consistently from a defined palette, or are there ad-hoc values drifting? | Token extraction, parity check |
| 2 | **Typography & hierarchy** | Does the type system guide the eye — is there a clear reading order, appropriate scale, and sufficient contrast? | Type scale ratios, contrast ratios |
| 3 | **Layout & spacing** | Is spatial rhythm predictable — does a grid govern placement, is whitespace intentional, are targets adequate? | Gestalt, 8-point grid |
| 4 | **Accessibility & inclusivity** | Can everyone use it — WCAG 2.2 AA compliance, focus states, color independence, text alternatives? | WCAG 2.2 AA checklist |
| 5 | **Interaction & UX patterns** | Does it behave as expected — navigation, feedback, error handling, empty states, affordance? | Nielsen's 10 heuristics |

The lenses deliberately overlap at the edges (contrast appears in both
typography and accessibility; spacing in both layout and visual consistency).
Overlap is where synthesis earns its keep. Each lens owns the *decision* its
question feeds, and reports adjacent facts only as context.

---

## Lens 1 — Visual consistency & tokens

**Owns the decision:** is the design system actually governing the product, or
is it aspirational?

What to examine:

- **Token inventory** — extract every unique color, spacing value, font size,
  border-radius, shadow, and z-index actually used in the code. Compare against
  the design system's defined tokens (CSS custom properties, Tailwind config,
  theme file). If no formal system exists, discover the *dominant values* — the
  ones that recur — and treat them as the implicit token set.
- **Token adoption** — for each token category, what percentage of values in
  production match a defined token? The gap is **token drift**.
- **Parity** — do same-role elements use the same tokens? Two primary buttons
  using different background colors is broken **parity**. Two card components
  with different border-radius is broken parity.
- **One-offs** — values that appear exactly once. Each is a candidate for
  drift — either it should join the system, or it's a mistake.
- **Dark mode / theme coherence** — if themes exist, do token mappings hold
  across all themes, or does switching themes reveal unmapped values?

**Completion criterion**: a token-coverage table exists (category × total unique
values × values matching tokens × drift percentage). Every one-off is listed.

## Lens 2 — Typography & hierarchy

**Owns the decision:** does the type system create a clear visual order, or do
elements compete for attention?

What to examine:

- **Type scale** — extract every font-size used. Compute the ratios between
  adjacent sizes. A consistent ratio (e.g. 1.25 major third) indicates a
  deliberate scale. Erratic jumps indicate **hierarchy drift**.
- **Weight and style usage** — map which weights (400, 500, 600, 700) are used
  and where. Too many weights dilute hierarchy; too few flatten it.
- **Line height and letter spacing** — are these consistent for the same text
  role? Body text at 1.5 line-height on one screen and 1.4 on another is
  **token drift**.
- **Heading structure** — do heading levels (h1–h6) follow a logical order? Is
  there a single h1 per screen? Are heading styles visually distinct enough to
  separate content?
- **Contrast** — does every text role meet the minimum contrast ratio against
  its background? (4.5:1 normal text, 3:1 large text — see
  [frameworks.md](frameworks.md).)
- **Font family count** — how many distinct font families are loaded? More than
  two signals typography drift unless each serves a clear role (display vs.
  body vs. monospace).

**Completion criterion**: a type scale table exists (each size, where it's used,
the ratio to the next size). Every contrast violation is listed with its ratio.

## Lens 3 — Layout & spacing

**Owns the decision:** is the spatial arrangement predictable and intentional,
or has spacing drifted?

What to examine:

- **Spacing scale** — extract every margin, padding, and gap value used.
  Determine whether they follow a coherent scale (multiples of 4 or 8, a
  defined set of spacing tokens). Random values are **cadence** drift.
- **Grid alignment** — do elements align to a consistent grid? Are containers
  a consistent width? Misalignment is visible drift even when the user can't
  name why something "feels off."
- **Grouping (Gestalt)** — does proximity correctly signal which elements are
  related? Is there more space *between* groups than *within* groups?
  Inconsistent grouping breaks the user's ability to scan.
- **Responsive behavior** — does the layout adapt coherently across
  breakpoints, or do some screens break at intermediate widths? Are spacing
  values scaled or static?
- **Touch/click targets** — are interactive elements at least 24×24 CSS pixels
  (44×44 recommended)? Small targets are both an accessibility and a usability
  finding.
- **Container parity** — do cards, modals, panels, and sections use
  consistent internal padding and border treatment? Inconsistent containers
  are the most visible form of layout drift.

**Completion criterion**: a spacing inventory exists (every unique spacing value
and its frequency). Grid alignment violations are listed with their screen and
element.

## Lens 4 — Accessibility & inclusivity

**Owns the decision:** can everyone use this product, regardless of ability,
device, or context?

What to examine:

- **WCAG 2.2 AA compliance** — walk the condensed checklist in
  [frameworks.md](frameworks.md). Every checkpoint gets a pass/fail with
  evidence.
- **Focus management** — is focus visible on every interactive element? Does
  focus order follow the visual layout? Can a keyboard-only user complete every
  flow?
- **Color independence** — is color ever the *sole* channel for information?
  (Red border for errors with no icon or text, green/red for status, color-only
  chart legends.)
- **Text alternatives** — do images, icons, and media have appropriate alt
  text or aria-labels? Do decorative elements correctly hide from assistive
  technology?
- **Form accessibility** — do inputs have persistent labels (not placeholder-
  only)? Are error messages associated with their inputs? Are required fields
  indicated accessibly?
- **Motion and animation** — do animations respect `prefers-reduced-motion`?
  Is any content only accessible through an animation that some users can't
  perceive?

**Completion criterion**: every WCAG 2.2 AA checkpoint is marked pass/fail with
the evidence. Every failure names the screen, element, and what's missing.

## Lens 5 — Interaction & UX patterns

**Owns the decision:** does the product behave the way users expect, or does it
break established conventions?

What to examine:

- **Navigation clarity** — can users tell where they are, where they can go,
  and how to get back? Is the navigation structure discoverable without
  memorization?
- **System feedback** — does the product acknowledge user actions? Loading
  states, success confirmations, progress indicators — silence after an action
  is a missing **affordance**.
- **Error handling** — are error messages specific, helpful, and actionable? Do
  they name the problem, the cause, and the fix? Vague errors ("Something went
  wrong") are **pattern drift** from the convention of helpful messaging.
- **Empty states** — do screens without content provide guidance on what to do
  next, or do they show a blank page?
- **Destructive actions** — are irreversible actions protected by confirmation?
  Do they look visually different from safe actions (red vs. blue, outlined vs.
  filled)?
- **Micro-interactions** — do hover states, transitions, and animations serve a
  purpose (conveying state change, directing attention), or are they **noise**?
- **Consistency with platform conventions** — does the product follow the
  conventions of its platform (web, iOS, Android)? Patterns that contradict
  user expectations are **pattern drift**.

**Completion criterion**: every interaction pattern in the section is evaluated.
Missing patterns (no empty state, no loading indicator) are listed as findings.

---

## Cross-lens deliverables

Two things every lens contributes to, assembled at synthesis:

- **Drift summary** — one paragraph: the overall state of design coherence in
  this section, and whether drift is systemic or localized.
- **Verdict contribution** — does this lens argue for *Redesign* (fundamental
  drift), *Refine* (localized fixes), or *Accept* (solid)? Synthesis makes the
  final call.
