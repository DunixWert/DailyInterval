# Frameworks — quick reference

The frameworks each lens uses, compressed to what a sub-agent needs to apply
them correctly. A framework organizes evidence; it never substitutes for it.
Fill every cell from the actual product; leave a cell blank (with a note) rather
than inventing a plausible entry.

---

## Nielsen's 10 Usability Heuristics (Lens 5 — primary; all lenses as sanity check)

| # | Heuristic | What to look for |
| --- | --- | --- |
| 1 | Visibility of system status | Loading indicators, progress bars, state changes acknowledged |
| 2 | Match between system and real world | Language, icons, and metaphors the user already understands |
| 3 | User control and freedom | Undo, cancel, back — exits from accidental actions |
| 4 | Consistency and standards | Same action, same look, same position — platform conventions honored |
| 5 | Error prevention | Constraints, confirmations, defaults that prevent mistakes before they happen |
| 6 | Recognition rather than recall | Visible options, recent actions, contextual help — nothing the user must memorize |
| 7 | Flexibility and efficiency of use | Shortcuts for experts that don't burden novices |
| 8 | Aesthetic and minimalist design | Every element earns its place — signal without noise |
| 9 | Help users recognize, diagnose, and recover from errors | Error messages that name the problem, the cause, and the fix |
| 10 | Help and documentation | Contextual, searchable, task-oriented — available but not intrusive |

---

## 4-Part Micro-Interaction Model (Deep Lens A)

| Part | Definition | What to audit |
| --- | --- | --- |
| **1. Trigger** | Initiates the interaction | Clear visual affordance (hover, focus, active states)? Manual vs system trigger? |
| **2. Rules** | Defines what happens | Consistent logic? Boundary behavior when clicked rapidly or invalid? |
| **3. Feedback** | Communicates the result | Acknowledged in <100ms? Positioned at focus point? Accessible to screen readers? |
| **4. Loops & Modes** | Defines long-term behavior | Toggle state clear? Spinners show progress vs infinite hang? |

---

## The 9 UI States Checklist (Deep Lens B)

1. **Ideal State**: Standard view with representative data.
2. **Empty State**: Zero data, no search results, initial state. Must have guidance/CTA.
3. **Loading / Skeleton State**: Skeleton UI preferred over layout-shifting spinners.
4. **Partial State**: Sparse data (e.g. 1 item in grid). Must preserve structural alignment.
5. **Error State**: 3-part error framing (Problem + Cause + Recovery).
6. **Disabled State**: Visual low contrast + tooltip/explanation why action is locked.
7. **Offline / Reconnecting**: Non-blocking banner + optimistic action queuing.
8. **Auth / Permission**: Clear tier gate or login prompt before action.
9. **Overflow / Truncation**: Long text handling (ellipsis + tooltip), 404 image fallbacks.

---

## WCAG 2.2 AA — condensed checklist (Lens 4)

### Perceivable
- **1.1.1 Non-text content** — images, icons, and media have text alternatives.
- **1.3.1 Info and relationships** — structure (headings, lists, tables) is conveyed in code, not just visually.
- **1.4.1 Use of color** — color is never the *sole* channel for information.
- **1.4.3 Contrast (minimum)** — text meets 4.5:1 (normal) or 3:1 (large/bold).
- **1.4.11 Non-text contrast** — UI components and graphics meet 3:1 against adjacent colors.

### Operable
- **2.1.1 Keyboard** — all functionality reachable by keyboard alone.
- **2.4.3 Focus order** — focus moves in a logical sequence.
- **2.4.7 Focus visible** — keyboard focus indicator is always visible.
- **2.5.8 Target size (minimum)** — interactive targets at least 24×24 CSS pixels (44×44 recommended).

### Understandable
- **3.2.1 On focus** — focus alone doesn't trigger unexpected context changes.
- **3.3.1 Error identification** — errors are identified and described in text.
- **3.3.2 Labels or instructions** — form inputs have persistent labels.

### Robust
- **4.1.2 Name, role, value** — all UI components expose their name and role to assistive technology.

---

## Gestalt principles (Lens 3 — layout)

- **Proximity** — elements near each other are perceived as related.
- **Similarity** — elements that look alike are perceived as related.
- **Continuity** — the eye follows lines and curves.
- **Closure** — the eye completes incomplete shapes.
- **Figure-ground** — foreground separated from background.
- **Common region** — elements within a shared boundary form a group.

---

## Spatial & Cognitive Ergonomics (Deep Lens E)

- **Hick's Law (Decision Time)**: $T = b \cdot \log_2(n + 1)$. Limit simultaneous primary choices to $\le 7$ per view.
- **Fitts's Law (Target Usability)**: $MT = a + b \cdot \log_2\left(\frac{2D}{W}\right)$. Primary targets must be at least 24×24px (44×44px recommended) and placed near natural interaction zones.

---

## Token Leakage Formula (Deep Lens D)

$$\text{Token Leakage Ratio (\%)} = \left(\frac{\text{Hardcoded Hex / Inline Pixel Declarations}}{\text{Total CSS / Style Declarations}}\right) \times 100$$

Target: $<5\%$ token leakage in production codebases.

---

## 8-point spacing grid (Lens 3)

| Use | Values |
| --- | --- |
| Base unit | 4px (half-step), 8px (full step) |
| Typical scale | 4, 8, 12, 16, 24, 32, 48, 64, 96 |
| Component internal padding | 8–16px |
| Between related elements | 8–16px |
| Between sections | 24–48px |
| Page margins | 16–64px (responsive) |

---

## Type scale ratios (Lens 2)

| Ratio | Name | Character |
| --- | --- | --- |
| 1.067 | Minor second | Very tight |
| 1.125 | Major second | Subtle distinction |
| 1.200 | Minor third | Moderate — readable body hierarchy |
| 1.250 | Major third | Strong hierarchy |
| 1.333 | Perfect fourth | Bold contrast |
| 1.414 | Augmented fourth | Dramatic display text |
| 1.500 | Perfect fifth | Very dramatic hero layouts |

---

## Confidence tagging (all lenses)

- **High** — mechanically measurable (CSS value differs from token, contrast ratio fails, code lacks 9-state handler).
- **Medium** — visually apparent but subjective (hierarchy feels unclear, micro-interaction timing feels sluggish).
- **Low** — inferred from context (pattern *might* exist, but product has no formal system).
