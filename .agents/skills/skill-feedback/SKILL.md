---
name: skill-feedback
description: After a skill completes its first substantive step, collect a scorecard from the user — three core metrics plus optional diagnostics — and append it to the central feedback log. Use when any other skill has just completed its first substantive step in this session.
---

# Skill Feedback

A **scorecard** collected after a skill's first substantive step, capturing how well the skill performed across multiple dimensions. Entries accumulate in `.agents/feedback.md` — one central log across all skills.

## When to trigger

After **any other skill** completes its first substantive step in this session, offer the scorecard **once**. The first substantive step is the first step that produces a visible deliverable — a scan, a finding, a draft, a question sequence — not setup or file detection.

- Ask once per skill per session.
- If the user ignores or says "skip", do not ask again for that skill in this session.
- Do not interrupt the skill's flow. Present the scorecard as a brief aside after the step completes, before continuing to the next step.

## How to ask

Present the three core metrics with their anchors and ask the user to score each 1–5:

> **Quick scorecard?** Rate 1–5 on each, or say "skip":
>
> - **Direction** — did I understand what you wanted? *(1 = completely misread intent → 5 = understood exactly)*
> - **Process** — am I following a good process? *(1 = chaotic, skipped steps → 5 = methodical, thorough)*
> - **Output** — is what I've produced so far useful? *(1 = unusable → 5 = production-ready)*

If the user provides scores, follow up once with:

> **Optional diagnostics** — score any that apply (1–5), or skip:
> Proportionality · Efficiency · Accuracy · Communication · Autonomy · Consistency · Completeness

Then ask:

> **Anything to note?** Brief reason for the scores, and any model-specific observations.

## Diagnostics reference

Only presented when the user opts in. See [DIAGNOSTICS.md](DIAGNOSTICS.md) for the full definitions of each diagnostic.

## Recording the entry

Append one entry to `.agents/feedback.md` using the format in [FEEDBACK-FORMAT.md](FEEDBACK-FORMAT.md).

Collect the metadata automatically — do not ask the user for these:

- **Skill name** — the skill that just ran.
- **Date** — today's date.
- **Model** — the model running this session.
- **Platform** — the AI platform (Antigravity, Cursor, Claude Code, etc.).
- **Skill version** — run `git log -1 --format="%h" -- .agents/skills/<skill-name>/` to get the short hash of the last commit touching that skill. If the skill directory has uncommitted changes, note `uncommitted`.
- **Project** — the repo name and a one-line description from README.md or the repo root.

**Completion criterion**: the entry is appended to `.agents/feedback.md` and the file is valid markdown. If the user said "skip", no entry is written and the skill resumes.
