# Search Subagent Strategy & Instructions

When executing job search subagents, follow these instructions to query search engines, evaluate job opportunities, and classify matches.

## Search Tiers

### Tier 1: Exact Match Search
Search using the precise constraints approved in the user's criteria report:
- **Title**: Exact role titles (e.g. "Senior Frontend Engineer", "Staff Backend Developer").
- **Location**: Specific city/region or explicit remote requirements.
- **Key Skills**: Must-have technologies or domains.
- **Search Queries**: Construct queries combining role, location, key skill, and keywords like `job OR hiring OR career`.

### Tier 2: Broader Fallback Search
Trigger Tier 2 ONLY when Tier 1 returns fewer than 3 high-confidence opportunities.
- **Title Expansion**: Include adjacent or related job titles (e.g. "Full Stack Engineer", "Software Architect").
- **Location Radius**: Expand geographic scope to nearby tech hubs or open up general remote listings.
- **Domain/Skill Flex**: Search for core skill overlap rather than strict stack matching.
- **Search Queries**: Relax strict AND conditions into OR conditions or broader role categories.

## Result Schema & Evaluation

For every job lead found, verify that it is:
1. **Active**: Recently posted or actively open.
2. **Relevant**: Meets core dealbreaker constraints.

Classify each finding into a structured record:
- **Job Title**: Official posting title
- **Company**: Hiring company name
- **Location / Work Type**: Onsite / Hybrid / Remote
- **URL**: Direct link to posting or career page
- **Match Level**: `Exact` or `Broader`
- **Key Alignment**: Brief bullet points on why this matches the user's profile
- **Gaps / Notes**: Any missing requirements or broader compromises made
