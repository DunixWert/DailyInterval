# Diagnostics

Optional metrics the user can score (1–5) when they have specific friction to report. Each diagnostic maps to an actionable part of the skill or model behavior.

## Proportionality

Did the change match the size of the task?

- 1 = Massive overhaul for a trivial task, touched things that shouldn't be touched
- 5 = Scoped perfectly to the task — no more, no less

**What it diagnoses**: skill applying large-change workflows to small tasks, over-engineering, unnecessary refactoring.

## Efficiency

Did the agent reuse existing resources to reduce waste?

- 1 = Reinvented everything from scratch, ignored existing code/docs/patterns, burned tokens
- 5 = Leveraged existing resources, minimal redundant work

**What it diagnoses**: skill not pointing the agent to existing docs, patterns, or utilities. Token waste from unnecessary exploration.

## Accuracy

Were the facts, code changes, and technical details correct?

- 1 = Factual errors, wrong API usage, broken code
- 5 = Everything technically correct

**What it diagnoses**: skill providing wrong reference material, missing guardrails for correctness.

## Communication

Did the agent ask the right questions and explain well?

- 1 = Asked irrelevant questions, poor explanations, wrong level of detail
- 5 = Clear, relevant questions, right amount of interaction

**What it diagnoses**: skill's interaction design — too many questions, too few, wrong questions, unclear instructions.

## Autonomy

Did the agent need the right amount of guidance?

- 1 = Needed constant hand-holding, or charged ahead without checking critical decisions
- 5 = Right balance — checked when needed, autonomous when appropriate

**What it diagnoses**: skill's decision gates — where should the agent stop and ask vs. proceed independently.

## Consistency

Did the agent follow project conventions and existing patterns?

- 1 = Broke conventions, ignored existing patterns, inconsistent style
- 5 = Respected all project conventions and patterns

**What it diagnoses**: skill not referencing project conventions, missing CONTEXT.md pointers.

## Completeness

Did the agent finish the job?

- 1 = Left loose ends, partial output, abandoned mid-task
- 5 = Fully complete, no follow-up needed

**What it diagnoses**: skill's completion criteria being too weak, allowing premature completion.
