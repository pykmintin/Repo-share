---
title: "Intent Lock Patterns"
date: 2026-06-15
tags:
  - prompting
  - intent-lock
  - pre-action
  - quality
  - patterns
summary: "Canonical intent-lock patterns that force mission, method, constraints, and verification before action begins."
source: "Research/Intent Lock Patterns.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Intent Lock Patterns

Synthesis of [Intent Lock Patterns](Intent%20Lock%20Patterns.md).

> [!summary] Core Idea
> An intent lock is a pre-action quality gate that makes the agent state what it will produce, how it will do it, what constraints apply, and how it will verify the result — before any work begins.

## Key Claims

- **Default structure:** INTENT → APPROACH → PARAMETERS → VERIFY.
- **Core rule:** for significant work, do not begin with only "do X" or "review this."
- **Five pattern families:** research, planning, critique, synthesis, execution.
- **Strong vs. weak locks:** strong locks specify deliverable, method, concrete constraints, and gradeable verification; weak locks restate the task with vague adjectives.
- **Light locks** are acceptable for narrow, low-risk tasks.

## Strong vs. Weak Intent Lock

### Weak
```text
INTENT: Review these docs.
APPROACH: Read them carefully.
PARAMETERS: Be thorough.
VERIFY: Make sure the answer is good.
```
Why weak: vague mission, no method, no constraints, ungradeable verification.

### Strong
```text
INTENT: Reconstruct the doctrine hierarchy across the listed files and decide what is canonical, derived, or example-only.
APPROACH: Read the required files, extract durable concepts across them, score each file with the precedence rubric, then synthesize one authority model without relying on file-by-file summary alone.
PARAMETERS: Do not treat identity as the center of the system; separate governance from SOP; label weak conclusions explicitly; do not rename anything before the synthesis is stable.
VERIFY: The output is complete only if it includes a state recap, synthesized doctrine, precedence table, rename plan, and the single next document to write.
```
Why strong: explicit deliverable, real method, concrete constraints, gradeable verification.

## Pattern Families

| Family | Use When | Core Focus |
|--------|----------|------------|
| Research | reading, extracting doctrine | durable concepts, conflicts, evidence |
| Planning | sequencing, roadmaps | deliverables, dependencies, gating decisions |
| Critique | stress-testing output | PASS/FAIL/UNKNOWN per criterion |
| Synthesis | converging perspectives | chosen/rejected/why + tradeoffs |
| Execution | changing files | smallest coherent change + verification |

## Anti-Gloss Checks

Before accepting an intent lock, ask:
1. Does the `APPROACH` describe a real method or just restate the task?
2. Do the `PARAMETERS` include actual constraints, not generic seriousness language?
3. Can `VERIFY` be graded, or is it just "looks good"?
4. Would a second agent know what success means from this lock alone?

## Common Failure Modes

| Failure | Bad Example | Fix |
|---------|-------------|-----|
| Task restatement as method | "APPROACH: I will analyze the files and provide analysis." | name actual method: compare, score, branch, falsify, converge |
| Empty constraint language | "PARAMETERS: Be accurate and helpful." | specify boundaries, exclusions, required distinctions |
| Ungradeable verification | "VERIFY: Make sure it is correct." | define evidence or structure that proves completion |
| Overbuilt lock for trivial work | full doctrinal lock for a typo fix | use light version when stakes are genuinely low |

## Connections

- [Prompt Engineering](Prompt%20Engineering.md) — prompt design hub
- [Prompt Craft](Prompt%20Craft.md) — internal prompting SOPs
- [Workflow Orchestration](Workflow%20Orchestration.md) — where locks open workflows
- [Prompt Strategy Index](Prompt%20Strategy%20Index.md) — strategy family ranking
- See also [Prompt Engineering](Prompt%20Engineering.md) cluster.

## Key Sources Referenced

- **Intent Lock Patterns** — canonical intent-lock doctrine

---

*Source: [Intent Lock Patterns](Intent%20Lock%20Patterns.md)*
