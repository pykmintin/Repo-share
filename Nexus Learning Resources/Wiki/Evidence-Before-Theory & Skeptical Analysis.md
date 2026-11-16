---
title: "Evidence-Before-Theory & Skeptical Analysis"
date: 2026-06-15
tags:
  - cognitive-strategies
  - evidence-before-theory
  - skepticism
  - research
  - bias-countermeasures
summary: "Cognitive skills that gather evidence before forming hypotheses and treat the agent's own conclusions as guilty until proven innocent."
source: "Research/Cognitive Strategies - Agentic AI Meta-Frameworks.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Evidence-Before-Theory & Skeptical Analysis

Synthesis of [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md).

> [!summary] Core Idea
> Human and agent cognition are theory-laden: we see what we expect to see. Evidence-before-theory skills slow the rush to judgment by forcing data gathering, falsification, and structured skepticism before any conclusion is reached.

## Key Claims/Findings

- **Research precedes hypothesis.** `web-research` and `prompt-improver` require breadth-first exploration before deep dives or question generation.
- **Treat your own work as guilty until proven innocent.** `debug-like-expert` and `security-review` force the agent to read evidence with more skepticism toward familiar code than unfamiliar code.
- **Artifacts are archaeological records.** `forensics` forbids re-running or modifying anything during investigation; every diagnosis must cite a specific log line or timestamp.
- **Contradictions are signal, not noise.** `deep-research-swarm` and `research-summarization` explicitly preserve conflicting claims because they mark the boundary of current understanding.

## Methodology/Architecture/Process

| Skill | Evidence Practice | What It Prevents |
|---|---|---|
| `debug-like-expert` | Read-only diagnosis before surgical fix | Fixing before understanding |
| `web-research` | EXPLORE → DRILL → EXPLORE MORE + disconfirmation mandate | Anchoring on first source |
| `forensics` | Citation-required post-mortem; no re-running | Speculative diagnosis |
| `security-review` | CODE BEFORE CHECKLISTS: file:line citations | Checklist theater |
| `research-summarization` | 4D evidence quality + atomic claim IDs | Cherry-picking, lost nuance |
| `research-prompt-builder` | Proof-of-work gates + adversarial review | Unfalsifiable research |

- **4D evidence quality:** Authority, Recency, Corroboration, Methodology.
- **Epistemic triangulation:** converge on truth from multiple independent angles rather than trusting a single source.
- **Confidence scoring (0.0–1.0)** makes uncertainty explicit and prevents unstated overconfidence.

## Connections

- [Cognitive Strategy Skills — Hub](Cognitive%20Strategy%20Skills%20%E2%80%94%20Hub.md) — parent taxonomy.
- [Pre-Action Rituals & Preflight](Pre-Action%20Rituals%20%26%20Preflight.md) — the orientation phase that precedes evidence gathering.
- [Phase Separation & Vertical Slices](Phase%20Separation%20%26%20Vertical%20Slices.md) — how evidence feeds into planning and action.
- [Agentic AI](Agentic%20AI.md) — reflection and self-correction architectures.

## Key Tools/People/Sources Referenced

- **Karl Popper** — falsificationist philosophy imported into debugging and research.
- **4D evidence quality** — Authority, Recency, Corroboration, Methodology.
- **STRIDE** — systematic threat-model framework in `security-review`.

---
*Source: [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md)*
