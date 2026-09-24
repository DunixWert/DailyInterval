---
name: grill-with-docs-feature-design
description: Deeply challenge terms and update project documentation (CONTEXT.md, ADRs) during feature design.
disable-model-invocation: true
---

# Deep Glossary & Decision Grilling

Challenge the user's proposed feature terms and architectural choices to ensure they match or improve the project's existing design language.

## Instructions

*   **One Question at a Time**: Interview the user dynamically and ask only one question at a time.
*   **Verify Terminology**: Cross-reference the user's terms with `CONTEXT.md`[cite: 5]. Propose precise canonical terms and avoid overloaded language (e.g., distinguishing a Customer from a User).
*   **Update Glossary Inline**: Immediately write resolved definitions to the project's `CONTEXT.md` file using the canonical format.
*   **Propose ADRs**: If a decision is hard to reverse, surprising, and represents a real trade-off, lazily create or update an ADR in `docs/adr/`.