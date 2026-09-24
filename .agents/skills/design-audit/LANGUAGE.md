# Language

Shared vocabulary for every finding and recommendation the design audit makes. Use these terms exactly.

## Terms

**Drift**
When a design element diverges from its intended token, pattern, or convention. The central finding type. Measured against the *nearest authority*: a design system if one exists, the product's own established patterns if not.

Types:
- *Token drift* — a value (color, spacing, font size, radius, shadow) that deviates from the defined palette or dominant pattern.
- *Pattern drift* — an interaction or component that breaks the convention established elsewhere in the product.
- *Hierarchy drift* — a visual weight that contradicts the intended reading order, making elements compete for attention.

**Token**
A named, reusable design value — a color, spacing unit, font size, shadow, radius. The atom of a design system. Whether formalized in code (CSS custom properties, design tokens) or implicit in practice (the spacing values actually used), tokens are what the audit measures consistency against.

**Cadence**
Spatial rhythm — the predictable repetition of spacing values that makes a layout feel ordered. Broken cadence is spacing drift.

**Hierarchy**
The visual ordering that tells the eye what matters most. Produced by contrast in size, weight, color, and position. When elements at the same level of importance differ in visual weight, or when a secondary element outweighs a primary one, hierarchy has drifted.

**Affordance**
A visual property that tells the user what an element does and how to interact with it. A button that doesn't look clickable lacks affordance. An affordance that contradicts the element's behavior is worse than none.

**Signal**
The information a design element communicates through its visual properties — contrast, size, position, color, motion. When signal doesn't match intent, the design misleads.

**Noise**
Visual properties that don't contribute signal. Decoration without purpose, variation without meaning, motion without information. Noise competes with signal.

**Parity**
When elements that serve the same role are visually and behaviorally identical. Broken parity is the most common form of drift: two buttons that do the same thing but look different, two cards in the same list with different padding.

**Screen**
A distinct view in the product. The unit of audit scope — a full page, a modal, a panel, or a distinct state of a view.

---

## Deep Audit Terms

**Feedback Latency**
The delay between a user input (click, tap, swipe) and visual/haptic acknowledgment. Immediate (<100ms) acknowledgment prevents ghost clicks and uncertainty.

**State Gap**
An unhandled or unstyled state in an interactive view or component. Evaluated against the **9 UI States** (Ideal, Empty, Loading/Skeleton, Partial, Error, Disabled, Offline, Auth/Permission, Overflow).

**Micro-Copy Friction**
Ambiguous, passive, jargon-heavy, or misleading text in CTAs, form labels, tooltips, or error messages that causes user hesitation.

**Token Leakage**
Hardcoded CSS values (hex colors, arbitrary pixel paddings, inline styles, detached utility classes) that bypass the established design system tokens. Measured as a ratio of unmapped values to total declarations.

**Cognitive Noise**
Excessive choices, dense layouts, competing visual focal points, or un-chunked information that increases mental load beyond task requirements (Hick's Law violation).

**Variant Inflation**
Proliferation of near-identical component variants created in code instead of exposing configurable properties or reusing base primitives.

## Principles

- **Drift is measured against the nearest authority.** A design system if one exists; the product's own dominant patterns if not.
- **A token that exists but isn't used is a lie about the system's reach.** Worse than no token.
- **Cross-screen drift matters more than within-screen drift.** Drift between screens is what users notice; within a screen, the eye compensates.
- **Consistency is not uniformity.** Intentional variation (a destructive action in red, a primary action in blue) is signal. Unintentional variation is drift.
- **An interaction without immediate feedback creates ghost input.** Every action requires visual confirmation within 100ms.
- **An unhandled UI state is a broken user journey.** All 9 UI states must be accounted for in code and design.

## Relationships

- **Drift** is measured against **tokens** and **patterns**.
- **Cadence** is a property of layout, broken by spacing **drift**.
- **Hierarchy** is produced by **signal** contrast; **hierarchy drift** means competing signals.
- **Parity** is the absence of **drift** between same-role elements.
- **Noise** is **signal** without purpose — it dilutes **hierarchy**.
- **State Gap** is an absent **pattern** across the 9 UI states.
- **Token Leakage** is hardcoded bypass of **tokens**.
- **Feedback Latency** is a failure of **affordance** during interaction execution.

## Rejected framings

- **"Inconsistency"**: too vague — doesn't distinguish intentional variation from accidental. Say **drift** and name the type.
- **"Bug"**: a design bug is a code defect; drift is a design-level finding about intent vs. reality.
- **"Best practice violation"**: authority-free — whose practice? Say which **token**, **pattern**, or **principle** drifted.
- **"Unfinished UI"**: imprecise — name the specific **state gap** or **micro-copy friction**.
