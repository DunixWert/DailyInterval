# Initialize a design audit

## Establish authority

Inspect theme files, CSS custom properties, Tailwind or style configuration, component libraries, token directories, and design documentation. If no formal system exists, identify dominant repeated values as an implicit authority and label that inference.

Ask about external design intent only when it is unavailable locally and would materially affect the standard used to judge drift.

## Map the product

Identify routes, pages, modals, panels, and meaningful user-facing states. Exclude internal-only components unless they independently create a distinct view or state. Group screens by the product's routes, flows, and domain language.

Create `screen-map.md` and an unchecked `tracker.md` using [../TRACKER-FORMAT.md](../TRACKER-FORMAT.md). Present ambiguous grouping choices; otherwise write the map and flag uncertainty.

**Complete when:** every in-scope route and distinct user-facing view appears once, exclusions are named, the authority is recorded, and the tracker mirrors the map.

Recommend a small representative flow for the first audit unless the user already chose one.
