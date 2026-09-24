# Interface Design

When a consequential seam still has multiple plausible shapes, use a Design It Twice pass to compare genuinely different interfaces.

Uses the vocabulary in [LANGUAGE.md](LANGUAGE.md) — **module**, **interface**, **seam**, **adapter**, **leverage**.

## Process

### 1. Frame the problem space

Write a compact design brief for the chosen seam:

- The constraints any new interface would need to satisfy
- The dependencies it would rely on, and which category they fall into (see [DEEPENING.md](DEEPENING.md))
- A rough illustrative code sketch to ground the constraints — not a proposal, just a way to make the constraints concrete

Share the brief when the user is collaborating on the interface; otherwise retain it as the basis for comparison.

### 2. Produce alternatives

Produce two or three meaningfully different interfaces. Use parallel read-only agents when delegation is available and worthwhile; otherwise design them sequentially. Two cosmetic variations do not count as alternatives.

Apply a different design constraint to each alternative:

- Minimize the interface and maximize leverage per entry point.
- Optimize for the most common caller and make the default case trivial.
- When the evidence supports it, optimize for a known variation or external dependency.

Use both [LANGUAGE.md](LANGUAGE.md) and the project's domain vocabulary so each alternative names the same concepts consistently.

For each alternative, record:

1. Interface (types, methods, params — plus invariants, ordering, error modes)
2. Usage example showing how callers use it
3. What the implementation hides behind the seam
4. Dependency strategy and adapters (see [DEEPENING.md](DEEPENING.md))
5. Trade-offs — where leverage is high, where it's thin

### 3. Present and compare

Present designs sequentially so the user can absorb each one, then compare them in prose. Contrast by **depth** (leverage at the interface), **locality** (where change concentrates), and **seam placement**.

After comparing, give your own recommendation: which design you think is strongest and why. If elements from different designs would combine well, propose a hybrid. Be opinionated — the user wants a strong read, not a menu.
