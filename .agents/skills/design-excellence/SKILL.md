---
name: design-excellence
description: Audit visual designs, verify Tailwind v4 color scale compatibility, and help set up visual guidelines documentation.
disable-model-invocation: true
---

# Design Excellence

A general-purpose guidelines check to enforce visual layout quality, standard Tailwind CSS color scale compatibility, and UI documentation.

## Core Execution Steps

1. **Locate Local Style Guide**: Identify the project's visual style documentation (e.g., [style.html](file:///c:/Users/OEM/Desktop/Projects/imaginote/imagiNote/docs/style.html) or `design-system.md`) and extract the project's background, border, radius, and accent guidelines.
   * **Completion Criterion**: If no guide exists, prompt the developer to establish one, listing recommendations based on current codebase colors.
2. **Scan Class Compatibility**: Scan modified UI code for non-standard Tailwind color scales (such as `stone-850` or `emerald-650` that do not exist by default in Tailwind CSS) or arbitrary scale offsets that fall back to unstyled borders or low-contrast text.
   * **Completion Criterion**: All visual classes resolve cleanly to standard Tailwind v4 palette values or defined custom themes.
3. **Audit Interactive States**: Ensure all interactive triggers (buttons, cards, links) utilize distinct hover/active classes and smooth CSS transitions.
   * **Completion Criterion**: Interactive elements respond visually, preventing static or abrupt style changes.
4. **Synchronize Design Docs**: Help the developer document any new components, colors, or visual patterns in the local style guide.
   * **Completion Criterion**: High-level visual changes are logged in the project's design index.

## Reference & Heuristics

* **60-30-10 Visual Palette**: A helpful heuristic for balanced color distribution (60% background/base, 30% surface/containers, 10% active highlights). Treat this as a baseline starting point, leaving room for unique aesthetic cases.
* **Component Geometry**: Keep border radius coherent (e.g., cards versus inputs). Verify standard rounded constraints align with neighboring elements.
* **Scrollbar Exclusions**: Hide scrollbars on scrollable feeds or sidebars (using `no-scrollbar` or equivalent custom CSS) to preserve visual minimalism.
* **Positive Visual Feedback**: State what colors/transitions to add rather than describing negative constraints. Use subtle shadow elevations instead of heavy dark borders where depth is needed.
