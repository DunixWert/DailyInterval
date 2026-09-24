# Feedback Entry Format

Each entry is appended to `.agents/feedback.md`. Separate entries with a horizontal rule (`---`).

## Template

```md
## YYYY-MM-DD | skill-name

- **Model**: [model name] · [platform] · skill@`[short hash or "uncommitted"]`
- **Project**: [repo name] — [one-line description]

### Core
| Metric | Score |
|:---|:---:|
| Direction | N |
| Process | N |
| Output | N |

### Diagnostics
| Diagnostic | Score |
|:---|:---:|
| [name] | N |

### Reason
[User's free-text explanation of the scores — what worked, what didn't]

### Model Observations
[User's observations about model-specific behavior — rushed steps, over-explained, ignored instructions, etc. Omit this section if the user has nothing to note about the model.]

---
```

## Rules

- **Scores are integers 1–5.** Use the named anchors: 1 = Broken, 2 = Missed the mark, 3 = Okay, 4 = Good, 5 = Nailed it.
- **Core metrics are always present.** Direction, Process, Output — all three, every entry.
- **Diagnostics section is optional.** Include only the diagnostics the user chose to score. If the user scored none, omit the Diagnostics section entirely.
- **Model Observations section is optional.** Omit if the user has nothing to note. Never fabricate observations.
- **Reason section is always present.** Even if brief. If the user gives only scores with no explanation, write "No reason provided."
- **Append, never overwrite.** Each new entry goes at the bottom of the file, above nothing — just append and add a `---` separator.
- **Create the file lazily.** If `.agents/feedback.md` does not exist, create it with a heading before the first entry:

```md
# Skill Feedback Log

Scorecard entries collected after skill runs. Each entry records core metrics, optional diagnostics, and model observations.

---

[first entry here]
```
