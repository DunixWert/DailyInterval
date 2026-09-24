# Orchestration — running the sub-agents

This skill uses the **orchestrator → parallel sub-agents → synthesis** pattern.
The main conversation is the orchestrator; each design lens
([lenses.md](lenses.md)) runs as its own sub-agent so that (a) each lens gets a
full, uncluttered context to dig into its question, and (b) the verbose file-
reading stays out of the main thread — only a structured findings brief returns.

## Why sub-agents, not one long pass

- **Context isolation** — a single agent evaluating five lenses fills its window
  with CSS values, file contents, and search output and starts to thrash. Five
  agents each keep their own context; the orchestrator only sees five tidy
  briefs.
- **Parallelism** — the lenses are largely independent, so they run at the same
  time instead of end-to-end.
- **Separation of gather and judge** — sub-agents gather and structure evidence
  for one question; the orchestrator does the cross-lens judgement and the
  Socratic teaching. Keeping those apart makes the synthesis honest rather than
  a running editorial.

## How to launch them

Run independent lenses in parallel when delegation is available. Each delegated
lens is read-only. Stay within the runtime's concurrency limit; the main agent
may cover one lens while the remaining slots cover others, then dispatch any
outstanding lens as capacity opens.

Practical limits:

- **Concurrency** — never assume five worker slots are available. Batch lenses
  when necessary and keep each lens intact.
- **Model** — lens research is reasoning-heavy; let sub-agents inherit the main
  model. Don't downgrade for the research itself.
- **Read-only** — sub-agents research; they do not write files.

If the runtime has no sub-agent facility, fall back to running the five lenses
**sequentially in the main thread**, one section at a time, writing each lens's
brief to a scratch note before starting the next. The output contract is
identical.

## The per-lens brief (input to each sub-agent)

Give every sub-agent the same brief shape, filled in for its lens. Uniform shape
makes the returned findings composable at synthesis.

```
LENS: <name, e.g. Typography & hierarchy>
SECTION: <the screen/section under audit — names and file paths>
CONTEXT: <what the product is, what design system exists (if any), the token
          authority>

YOUR QUESTIONS (own these; report adjacent facts only as context):
  - <the 3–6 questions for this lens, from lenses.md>

FRAMEWORKS TO APPLY: <the named frameworks for this lens, from frameworks.md>

INSTRUCTIONS:
  - Read every file in the section. Extract the values relevant to your lens.
  - If a design system exists (theme file, CSS custom properties, Tailwind
    config), read it first — it's your measurement authority.
  - If no formal system exists, discover the dominant patterns (most-used values)
    and measure consistency against them.
  - Every finding must reference specific files, elements, and measured values.

OUTPUT CONTRACT — return exactly this, nothing else:
  1. Headline (≤2 sentences): the answer to this lens's core question.
  2. Findings: bullet points, each with the specific evidence (file, element,
     value) and a confidence tag [High|Medium|Low].
  3. Framework output: the filled framework(s) — table or inventory.
  4. Drift assessment: is drift in this lens systemic, localized, or absent?
     Does this lens argue for Redesign / Refine / Accept?
  5. Inventory table: the measured values for this lens (e.g., all colors used,
     all font sizes, all spacing values).
  6. Gaps: what you could not determine from the code alone, and what would
     resolve it (e.g., "could not assess responsive behavior without running
     the app").
```

## The synthesis contract (what the orchestrator does with the briefs)

Once all briefs return, the orchestrator does **not** concatenate them. It:

1. Builds a single **drift inventory** across all lenses, de-duplicating values
   that appear in multiple lens inventories (e.g., a color value flagged by both
   the token lens and the accessibility lens).
2. **Reconciles conflicts** — where two lenses disagree on severity (e.g., the
   visual-consistency lens says a color is fine because it matches the palette,
   but the accessibility lens says it fails contrast). See
   [synthesis.md](synthesis.md).
3. Assigns an **overall drift severity** — no lower than the most severe
   finding in any lens (a product can't be "Accept" if accessibility is
   "Redesign").
4. Makes the **verdict call** (Redesign / Refine / Accept) with reasoning.
5. Ranks the top 5 findings by friction evidence and prepares them for the
   Socratic teaching phase.

## After synthesis: Socratic teaching

The orchestrator takes the synthesized top findings and presents them **one at a
time** to the user, following the auditor's teach-and-question pattern:

1. Name the drift type
2. Explain it grounded in the user's actual product
3. Ask a Socratic question
4. Wait for the user's response before the next finding

This is where the auditor's method takes over from the market-research pattern.
The lenses gathered; synthesis judged; now the orchestrator teaches and
collaborates with the user to decide what matters.
