# Forge workflow

## 1. Establish named futures

Extract the current behavior and concrete growth directions from the request, repository documentation, and nearby code. Treat a direction as named only when the user or project has committed to it; do not manufacture a roadmap.

If no future direction is named, build for the current requirement. If ambiguity would produce materially different interfaces, ask one focused question.

**Complete when:** the current behavior and each design-relevant named future can be stated in one sentence.

## 2. Trace the landing area

Inspect callers, neighboring modules, tests, `CONTEXT.md`, and relevant ADRs. Identify existing interfaces and conventions that the feature can extend.

**Complete when:** the integration points, affected callers, and applicable conventions are accounted for.

## 3. Choose structure

Start with direct implementation. Add a seam only when a named future would otherwise require rewriting callers or the core behavior.

For every proposed seam, run the reverse deletion test: imagine the implementation without it. Keep the seam when the first named future causes a rewrite; remove it when that future requires only a local edit. A variation with one concrete implementation is usually direct code, not an interface. Test adapters may justify a seam when they isolate a real external dependency.

When the interface shape remains consequential and uncertain, use [INTERFACE-DESIGN.md](INTERFACE-DESIGN.md). When dependencies cross I/O or service boundaries, use [DEEPENING.md](DEEPENING.md).

**Complete when:** every added seam points to evidence and the remaining implementation is direct.

## 4. Build and verify

Implement the smallest coherent vertical slice. Keep internal logic readable and avoid adding layers behind the chosen seams. Reuse the repository's verification style and add a focused regression test for non-trivial behavior.

**Complete when:** the feature works through its real entrypoint, relevant checks pass, and the diff contains no unsupported structure.

## 5. Preserve intent where needed

Prefer expressive names and interfaces. Add a `forge:` comment only when a seam's reason cannot be recovered from the code; name the future it serves and what plugs in there.

Create `docs/forge/<feature-name>.md` only when the feature introduces durable extension points or architecture that a future agent would not reliably recover from the code and existing docs. Use [FEATURE-DOC-FORMAT.md](FEATURE-DOC-FORMAT.md), trimming empty sections.

**Complete when:** non-obvious structural intent has one durable source of truth.
