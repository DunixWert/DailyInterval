# Implement accepted design recommendations

Implementation is separate from auditing. Apply only recommendations the user accepted or explicitly asked the agent to fix.

Prefer correcting an existing token or shared pattern when that change is valid for all consumers. Otherwise make the smallest scoped change that removes the evidenced drift. Preserve intentional variation and verify affected screens and states, including keyboard focus and responsive behavior when relevant.

Do not claim a visual fix from source checks alone. Render or exercise the affected UI when the environment supports it; otherwise state the remaining verification gap.

**Complete when:** accepted drift is resolved, relevant automated checks pass, affected UI states are verified or explicitly marked unverified, and the report records the change. After the user commits, capture `git rev-parse HEAD` and update the tracker baseline.
