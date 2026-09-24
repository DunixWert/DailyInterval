---
name: prototype-feature-design
description: Create logic or UI prototypes to validate feature-design assumptions.
disable-model-invocation: true
---

# Feature Prototyping

Build throwaway code to answer outstanding design or logical questions before writing production-ready code.

## Steps

*   **Step 1: Determine the Prototype Branch**:
    *   If the question is about **business logic or state transitions**, build a **Logic Prototype**. Create a tiny interactive terminal application driven by simple inputs
    *   If the question is about **layout, UX, or element placement**, build a **UI Prototype**. Create a standalone, temporary HTML file utilizing CDN Tailwind CSS.
*   **Step 2: Provide Run Command**: Always provide the user with the exact terminal command to run or open the prototype instantly.
*   **Step 3: Execute Convergence Loops**: Run through iterative feedback loops with the user to refine the design.
*   **Step 4: Capture Findings**: Document what was learned in a temporary `NOTES.md` file before cleaning up or absorbing the code.