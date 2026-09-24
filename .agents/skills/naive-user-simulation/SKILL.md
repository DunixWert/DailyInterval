```md
---
name: naive-user-simulation
description: Simulates an uninitiated user interacting with an application to uncover UX friction points.
disable-model-invocation: true
---

A skill exists to wrangle determinism out of a stochastic system. This **user-invoked** skill uses the **leading word** of **Naivety** to evaluate an interface through the eyes of a beginner.

## Execution Steps

### Step 1: Flow Intake & Gating

Before interacting with the application, ask the user:

- Which user flow or feature should be tested?
- Are there specific user hypotheses to validate?

**Completion Criterion:** Do not continue until the user confirms the scope.

---

### Step 2: Environment Evaluation

Determine the available execution **branch**.

- **Live Path:** Use browser tools to complete the flow.
- **Static Path:** Read the UI source files and mentally render the interface.
- If access is blocked, stop and request credentials.

**Completion Criterion:** Exactly one branch has been selected.

---

### Step 3: Naive Execution

Execute the flow while embodying **Naivety**.

- Assume no prior knowledge.
- Read labels literally.
- Treat visible behaviour as the only source of truth.
- Ignore backend or implementation details.

Perform thorough **legwork** by exploring every reachable screen and interactive element within the defined scope.

Record any confusion using:

- Expectation
- Reality
- Impact

**Completion Criterion:** Every reachable screen and interactive element within the scope has been explored.

---

### Step 4: Report Generation

Generate a markdown file named `USER_EXPERIENCE_REPORT.md`.

**Completion Criterion:** Every recorded observation appears in the report.

---

## Required Report Structure

- **Flow Summary** — Path tested and simulated user profile.
- **Hypothesis Evaluation** *(if provided)* — Whether each hypothesis was supported.
- **Friction Points Log** — Expectation → Reality → Impact → Recommendation.
- **Discoverability vs. Utility Assessment** — Would a beginner find and understand the feature?
- **Positive Findings** — What worked well for a beginner.
- **Actionable Simplifications** — Prioritized recommendations to reduce friction.
```
