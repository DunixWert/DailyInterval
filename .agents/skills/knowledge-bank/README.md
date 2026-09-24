# Knowledge Bank skills

Two skills that stand up and maintain a self-contained, build-free **interactive documentation system**
("knowledge bank") in any repository: a domain glossary, Architecture Decision Records, and a
single-page docs app served with one command — hover-glossary, command palette, ADR chips, zoomable
mermaid diagrams, and a **code drawer** that opens any referenced file to the exact lines, on the right,
closing on click-outside.

They run in sequence:

1. **`scaffold-knowledge-bank`** (v1) — stands up the infrastructure, glossary scaffolding, nav, and a
   minimal system map. Leaves a *working-but-empty* knowledge bank.
2. **`populate-knowledge-bank`** (v2) — authors the domain pages from code, finds doc gaps with a
   doc-only dogfooding harness, and wires a weekly drift-sync routine. This is where "docs that stay
   current" comes from.

> Self-healing is the *combination* of authoring + a dogfooding sweep + drift-sync, human-gated — not
> drift-sync alone. Drift-sync catches identifier drift; it is blind to behaviour changing behind a
> stable signature and to brand-new surfaces.

## Install

A skill is a folder with a `SKILL.md`. Drop both folders into your skills path:

```sh
# from inside this archive
cp -r scaffold-knowledge-bank populate-knowledge-bank ~/.claude/skills/
# or per-repo: cp -r … <repo>/.claude/skills/
```

(Each folder is also available as a packaged `*.skill` — a zip of the same folder — if your client
installs that format.)

## Use

1. **Scaffold** — from the target repo: *"set up an interactive knowledge bank in this repo."* The
   skill runs a prerequisite check (it needs the `setup-matt-pocock-skills` and `grill-with-docs`
   skills; it stops loudly with install instructions if they're missing), inventories contexts, decides
   single- vs multi-context, orchestrates the glossary grill, vendors the SPA + meta generator,
   substitutes the registries/brand/**theme** for your project, and wires `pnpm documentation`.
2. **Verify** — `bash scaffold-knowledge-bank/tests/run-gate-a.sh`, then `pnpm documentation` and
   eyeball the nav (the manual visual check).
3. **Populate** — once scaffolded: *"populate the knowledge bank / draft the context pages from code."*
   It installs the drift-sync skill into the repo, builds the dogfooding harness, runs the
   author⇄run⇄resolve loop, and can wire the weekly routine (`populate-knowledge-bank/examples/routine.md`).

## What's in the box

```
README.md                     ← this file
scaffold-knowledge-bank/      ← v1: SKILL.md + assets/ (the SPA, generators) + references/ + examples/
                                 + scripts/refresh-spa.mjs + tests/ (fixture + Gate A)
populate-knowledge-bank/      ← v2: SKILL.md + assets/doc-sync/ + references/ (genericize note,
                                 harness spec, theming…) + examples/ (routine, dogfooding) + tests/
```

Key references worth reading first: `scaffold-knowledge-bank/references/registry-substitution.md`
(the hard part of scaffolding — deriving the SPA registries), `…/references/theming.md` (applying your
project's palette), and `populate-knowledge-bank/references/dogfooding-harness-spec.md` (the doc-only
enforcement contract).

**Optional CI gate.** `scaffold-knowledge-bank/references/ci-reference-check.md` documents an opt-in,
dependency-free `docs:check` (bundled as `assets/docs-check.mjs` + its test) that fails CI on broken
`[x](path)` links and drifted `file#Lnn` code-drawer references — the mechanical counterpart to the
weekly drift-sync, catching the reference drift an LLM pass can't reliably re-verify. Off by default.

## Status — what's verified vs. what isn't

**Verified (deterministic, runs headless):**
- v1 Gate A — meta generator runs, ADR-chip mapping resolves through an authored synonym table, doc
  surfaces serve. The SPA module passes `node --check` after registry/theme substitution.
- v2 baseline-marker test — proves the drift-sync boundary catches a code commit the old
  commit-subject heuristic silently dropped.

**Not verified — your environment / judgement:**
- **Gate B (rendering)** — "nav renders / glossary drawer populates" needs a headless browser; do it as
  a manual visual check, or add Playwright.
- **The doc-only enforcement primitive** (v2) — a tool-restricted agent config that can't be confirmed
  in a build sandbox. Prototype and assert it (no source/Bash access) *before* trusting any gap output.
- The v2 harness, authoring loop, and weekly wiring are scoped and bundled but **unrun** — they need
  real authored pages and your environment.

## Caveats that bite if ignored

- **Theme** — the SPA ships with an example palette. Substitute the `SKILL: replace theme` tokens for
  your project (see `theming.md`); mermaid `classDef` colors and the code-drawer background are set
  separately.
- **Serve the repo root** — `pnpm documentation` must serve the repo root, or the code drawer's
  `/packages/...` links 404.
- **Refreshing the vendored SPA** — `scripts/refresh-spa.mjs --repo <url> --ref <ref>` re-pulls and
  re-applies headers/sentinels/theme-seam, but re-introduces the upstream brand, seed registries, and
  the narrow language list; re-genericize after a refresh (documented in the script header).
- **No LICENSE.** These files carry no license statement. "Generic, no notice" is not a grant of
  rights — if you intend public reuse, add a real LICENSE with a copyright holder you choose.

## Weekly routine — deployment note

`populate-knowledge-bank/examples/routine.md` is generic and built on the `.docs-sync-baseline` marker.
If you deploy it, the drift-sync skill **installed in the target repo** must also use the baseline
marker — a corrected routine that defers to a repo copy still using the old commit-subject boundary
inherits the bug.
