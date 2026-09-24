---
name: forge
description: Build features with deliberate structure that accommodates known growth directions without over-engineering.
disable-model-invocation: true
---

# Forge

Build the requested feature around its **named futures**: growth directions the user has actually stated or the existing product already commits to. Unnamed futures remain YAGNI.

## Operating rule

Place a **seam** only where a named future would otherwise force callers or core behavior to be rewritten. Prefer a deep module—a small interface hiding substantial behavior—over a collection of shallow abstractions.

Apply this order when choosing an implementation:

1. Reuse neighboring code and conventions.
2. Prefer platform or standard-library mechanisms.
3. Prefer dependencies already in the project.
4. Add the smallest new structure that supports the current behavior and named futures.

Before editing, inspect the landing area, relevant tests, domain language, and recorded architecture decisions. Infer named futures from the request and repository evidence. Ask only when an unresolved direction would materially change the design.

Then follow [WORKFLOW.md](WORKFLOW.md). It contains the build sequence and completion criteria.

## Conditional references

- Read [LANGUAGE.md](LANGUAGE.md) when evaluating module depth or explaining a structural choice.
- Read [DEEPENING.md](DEEPENING.md) when a seam crosses an I/O, process, or service dependency.
- Read [INTERFACE-DESIGN.md](INTERFACE-DESIGN.md) when two meaningfully different interface shapes remain plausible after inspecting callers.
- Read [FEATURE-DOC-FORMAT.md](FEATURE-DOC-FORMAT.md) only when the feature needs a durable architectural handoff.

## Handoff

Deliver working code and verification. Briefly name any structural choice that is not obvious from the diff, the named future it serves, and any deferred trigger. Keep the handoff proportional to the change.
