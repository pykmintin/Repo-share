---
title: "Quality Discipline Guide"
date: 2026-06-09
tags:
  - quality-assurance
  - doctrine
  - operational
summary: "8-part operational standard for prompts, research, critique, and synthesis."
source: "Archive/Research/from-atlas-doctrine/QUALITY-DISCIPLINE-GUIDE.md"
aliases: []
status: active
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

> [!summary] Core Idea
> Every significant task starts with an Intent Lock, demands 2+ perspectives, requires independent critique, and closes only after a refinement loop. Eight interlocking rules govern prompt structure, research quality, multi-perspective work, critique, synthesis, subagent briefs, and operational discipline.

## Key Concepts

- **Intent Lock Rule** — Every prompt MUST open with: INTENT (what), APPROACH (how), PARAMETERS (constraints), VERIFY (success signal). Not "do X" — state HOW you approach it.
- **Prompt Structure Checklist** — 7 checks: intent lock, success criteria, constraints, input, output format, evidence rules, stakes calibration.
- **Research Quality Checklist** — 7 checks: explicit question, source boundaries, verification method, confidence levels (VERIFIED/PROBABLE/SUSPECTED/UNKNOWN), citations, counter-evidence, stale-flagging.
- **HDCS Process** — DIVERGE → ALIGN → CONVERGE → VALIDATE for research synthesis.
- **Two-Perspective Minimum** — Architect (assumes it works) + Falsifier (finds what breaks). Single-perspective failure is a hard stop.
- **Critique Contract** — Independent critique before closure: weakest assumption, destructive test, PASS/FAIL/UNKNOWN per criterion, explicit stop-if-ungradeable.
- **Synthesis ≠ Summary** — Must show: decision, rejected alternatives with WHY, tradeoffs, next steps.
- **Stakes Calibration** — LOW (intent lock only), STANDARD (2 perspectives + critique + refinement), HIGH (full QC Lock).

## Implementation / Details

### Subagent Brief Checklist (8 items)
1. Intent Lock stated
2. Success criteria testable
3. Constraints explicit
4. Input artifacts specified
5. Output format defined
6. Evidence rules stated
7. Stakes calibrated
8. Iteration expectation set

### Operational Do's and Don'ts
- **Do:** Start with Intent Lock, define success before execution, require 2+ perspectives, independent critique, test→refine loop, document rejections, flag confidence, state next steps.
- **Don't:** Prompt without methodology, accept single-perspective work, close without critique, leave criteria vague, skip refinement, summarize without tradeoffs, mark verified without evidence.

### Quick Reference Templates
- Intent Lock: `INTENT: ... / APPROACH: ... / PARAMETERS: ... / VERIFY: ...`
- Success Criteria: numbered testable items with verification methods
- Critique Prompt: weakest assumption + evidence to disprove + PASS/FAIL/UNKNOWN
- Synthesis: decision + rejected alternatives + tradeoffs + next steps

## Connections
- **Incoming:** [Quality Assurance](Quality%20Assurance.md)
- **Outgoing:**
  - *Subagent Contracts* — contract templates operationalizing this discipline
  - *Prompt Critique Patterns* — critique patterns enforcing the 2-perspective rule
  - *Workflow Guidance* — 7-stage loop embedding these rules
  - [Prompt Craft](Prompt%20Craft.md) — internal prompting SOPs and operational patterns
  - [Prompt Engineering](Prompt%20Engineering.md) — external research on prompt design

*Source: Archive/Research/from-atlas-doctrine/QUALITY-DISCIPLINE-GUIDE.md*
