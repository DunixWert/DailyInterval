# Audit a section

## Gather evidence

Read the section's files, callers, tests, and relevant cross-section dependencies. Look for:

- shallow modules and pass-through indirection;
- interfaces that leak ordering, configuration, or implementation knowledge;
- scattered behavior that reduces locality;
- unnecessary abstractions or single-caller file sprawl;
- exports whose safe preconditions are easy to miss;
- names that conflict with the project's domain language;
- demonstrated performance risks such as redundant work or wasteful I/O.

Use the deletion test from [../LANGUAGE.md](../LANGUAGE.md). Treat naming preferences, file counts, and hypothetical performance concerns as weak evidence unless callers or measurements show friction.

**Complete when:** the section's interfaces and dependency flow are mapped and each candidate finding has specific evidence.

## Decide what matters

Rank candidates by observed friction, change frequency, cross-caller impact, and relevance to confirmed growth directions. Retain at most five. Record weaker observations as “also noticed” only when they may help a future re-audit.

In an interactive audit, teach each retained concept from the actual code and ask whether the friction or future pressure is real. Drop findings the user identifies as intentional or harmless. In an autonomous audit, label product-context assumptions and turn them into open questions rather than settled recommendations.

**Complete when:** retained findings separate evidence, interpretation, and user decision or open question.

## Report

Write `reports/<section>.md` using [../REPORT-FORMAT.md](../REPORT-FORMAT.md). Preserve actual user decisions; do not fabricate a conversation. Update the tracker to show the audit report exists, but record a completion commit only after any accepted implementation is committed.
