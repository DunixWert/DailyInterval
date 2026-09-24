---
name: workflow-creator
description: Turn a long, multi-step process into a new skill by surveying your installed skills, freeform-interviewing you about the process, and drafting a workflow SKILL.md that hands off to existing skills instead of duplicating them.
disable-model-invocation: true
---

A long process rarely needs to be built from scratch. Most of it is already covered by skills you have installed — this skill's job is to find those pieces, figure out what's actually missing, and stitch the result into one new SKILL.md that **hands off** to what exists instead of re-implementing it.

A **handoff** is a reference to another skill by name or trigger phrase — never its steps copied in. If you catch yourself pasting another skill's logic into the draft, that's not a handoff, that's coupling; stop and reference it instead.

## Step 1: Survey the skill landscape

`view` every skill folder available (`/mnt/skills/public`, `/mnt/skills/user`, `/mnt/skills/examples`, `/mnt/skills/private` if present). For each `SKILL.md`, read only the frontmatter — `name` and `description` — not the body. Build an inventory: skill name, one-line description, and the leading word or trigger phrase that fires it.

**Completion criterion:** every installed skill is in the inventory with its name and description. You will not read any skill's full body until Step 2 identifies it as a real candidate handoff.

## Step 2: Map the process, freeform

Ask the user to describe the long process in whatever order it comes out — don't impose a checklist. As stages surface, check them against the Step 1 inventory:

- An existing skill already covers the stage → note it as a handoff (skill name + what it's handed).
- Nothing covers it → note it as a net-new step this workflow must own itself.
- Unsure → now read that candidate skill's full body (not just frontmatter) to check it actually fits before deciding.

Circle back rather than marching forward: if a later stage reveals the earlier one was misunderstood, or an existing skill only partially covers a stage, re-open it. Keep asking and revising until every stage the user describes has an owner.

**Completion criterion:** every stage of the process is either "handoff to `<skill-name>`" or "new step" — none left unassigned, and none assigned to a skill you haven't actually read.

## Step 3: Decide shape

Before drafting, confirm with the user:

- **Invocation** — does this workflow only ever get run by name (user-invoked), or should the model reach it on its own for a recognizable trigger (model-invoked, costs context load)? Default to user-invoked unless they say otherwise.
- **Granularity** — if a "new step" from Step 2 is complex enough to deserve its own independent reach (another skill might need it later, or it has a strong leading word of its own), flag that it might be its own skill rather than a step folded into this one. Let the user decide; don't split silently.

## Step 4: Draft the SKILL.md

Write it following the conventions in `writing-great-skills` (frontmatter, steps with checkable completion criteria, leading words, no-ops pruned). For each handoff, write it as prose that names the other skill and what it's responsible for — trust that skill's own description or an explicit mention to fire it. Never inline its steps.

Show the user the full draft. Treat their reaction as more interview, not a one-shot approval: gaps they spot get folded back into Step 2, not silently patched in the draft.

**Completion criterion:** the user has seen the complete draft and confirmed every stage — handoffs and new steps alike — matches what they described.

## Step 5: Package and hand off the file

Don't reimplement packaging — it already exists in `skill-creator`. Copy `/mnt/skills/examples/skill-creator/scripts/package_skill.py` and its sibling `quick_validate.py` next to the finished skill folder, then run:

```
python -m scripts.package_skill <path/to/new-skill-folder>
```

Present the resulting `.skill` file to the user.
