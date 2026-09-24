# Initialize an audit

## Map the codebase

Identify source roots first, excluding generated output, dependencies, vendored code, build artifacts, and fixtures unless they are part of the product architecture. Account for every source file in scope and group modules using the repository's own directories, domain terms, and documented boundaries.

Present the proposed sections when user judgment would improve ambiguous grouping. Otherwise write the initial map and flag uncertain placements.

Create `module-map.md` and an unchecked `tracker.md` using [../TRACKER-FORMAT.md](../TRACKER-FORMAT.md).

**Complete when:** every in-scope source file appears once in the map, exclusions are named, and the tracker mirrors the map.

Recommend the first section by choosing a small, representative vertical slice unless the user already chose one.
