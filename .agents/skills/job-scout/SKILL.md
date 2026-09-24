---
name: job-scout
description: Interactive job search workflow that collects candidate profile details, synthesizes search criteria for review, and spawns web search subagents for exact and broader opportunity scouting.
disable-model-invocation: true
---

# Job Scout

An interactive workflow that turns candidate experience (CV and LinkedIn) and target preferences into structured search criteria, obtains user verification on the search plan, and deploys web search subagents to discover matching opportunities.

## Reference docs

- [SEARCH_AGENT_PROMPT.md](SEARCH_AGENT_PROMPT.md) — instructions and result schema for web-searching subagents

## Workflow

### Phase 1: Profile & Preference Intake

Prompt the user for three required inputs:
1. **CV / Resume**: File path, attached text, or background summary.
2. **LinkedIn Profile**: LinkedIn URL, profile text, or work history summary.
3. **Target Work Preferences**:
   - Primary role titles (e.g. Senior Frontend Engineer, Product Designer)
   - Preferred work mode (Remote, Hybrid, Onsite) and location bounds
   - Employment type (Full-time, Contract, Part-time)
   - Core skills, technologies, and domain expertise to emphasize
   - Compensation range and non-negotiable dealbreakers

If the user provides partial information, ask targeted follow-up questions to complete all three areas before proceeding.

*Completion Criterion*: CV background details, LinkedIn profile/link, and target work preferences are fully collected.

---

### Phase 2: Search Criteria Synthesis & Review

Synthesize the collected intake into a structured **Job Search Criteria Report**:

```markdown
# Job Search Criteria Report

## 1. Candidate Profile Summary
- **Primary Expertise**: [Core role & years of experience]
- **Key Technical / Professional Skills**: [Skill 1, Skill 2, ...]
- **LinkedIn / Profile**: [Link or Summary]

## 2. Target Search Parameters
- **Target Titles**: [List of titles]
- **Work Mode & Location**: [Remote / Hybrid / Location]
- **Employment Type**: [Full-time / Contract / etc.]
- **Dealbreakers / Constraints**: [Salary, Tech stack, Travel, etc.]

## 3. Scouting Strategy
- **Exact Match Terms**: [Primary queries]
- **Fallback Broader Terms**: [Expanded queries if exact matches are scarce]
```

Present this report to the user and request review before running web searches:
> *"Please review this summary of your target role and search criteria. Confirm if this accurately reflects what you are looking for, or let me know if you would like to adjust any criteria before we launch the web search subagents."*

*Completion Criterion*: The user explicitly approves or confirms the search criteria report.

---

### Phase 3: Subagent Web Search & Escalation

Once the criteria report is approved, spin up subagents to execute web searches following the strategy in [SEARCH_AGENT_PROMPT.md](SEARCH_AGENT_PROMPT.md).

1. **Invoke Subagent**: Spawn a `research` subagent to search the web using `search_web` for the approved **Exact Match Terms**.
2. **Evaluate Exact Results**:
   - Collect and verify active job listings that meet all exact criteria.
   - Count the number of verified exact matches.
3. **Escalate to Broader Search (If Needed)**:
   - If exact matches yield fewer than 3 strong opportunities, trigger the **Fallback Broader Terms** sweep (expanding role titles, location radius, or skill flex).
   - Label all results from this secondary sweep as **Broader Match**.

*Completion Criterion*: Subagents complete web search sweeps, returning verified job listings categorized as Exact or Broader matches.

---

### Phase 4: Opportunities Digest

Compile the findings into a clear, formatted **Job Opportunities Report**:

```markdown
# Job Opportunities Report

## Exact Criteria Matches
[List active postings matching exact criteria]
- **[Job Title]** — [Company Name] ([Location / Work Mode])
  - **Link**: [Job Posting URL]
  - **Alignment**: [Why it fits CV & preferences]

## Broader Scope Matches
[List postings discovered via expanded criteria, if applicable]
- **[Job Title]** — [Company Name] ([Location / Work Mode])
  - **Link**: [Job Posting URL]
  - **Scope Flex**: [What criterion was broadened, e.g., remote vs hybrid, adjacent title]
  - **Alignment**: [Why it remains a good candidate fit]

## Recommended Next Steps
- Highlight top 2-3 listings to prioritize for immediate application.
```

Present the final report with direct, clickable markdown links (`[Link Text](URL)`).

*Completion Criterion*: Final opportunities report presented to the user with categorized matches and actionable next steps.
