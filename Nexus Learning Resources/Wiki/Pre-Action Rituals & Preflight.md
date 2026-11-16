---
title: "Pre-Action Rituals & Preflight"
date: 2026-06-15
tags:
  - cognitive-strategies
  - preflight
  - meta-cognition
  - forcing-function
  - orientation
summary: "Cognitive skills that force orientation, classification, and readiness checks before any action begins."
source: "Research/Cognitive Strategies - Agentic AI Meta-Frameworks.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Pre-Action Rituals & Preflight

Synthesis of [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md).

> [!summary] Core Idea
> The most expensive mistakes happen when an agent starts executing before it understands the problem. Pre-action rituals force orientation, articulate assumptions, and verify readiness so that subsequent work is grounded.

## Key Claims/Findings

- **Orientation is non-optional.** `kimi-genesis-orch` blocks execution until the agent can state in one sentence what changed, what is needed, and what the smallest inspectable next step is.
- **Classification before use prevents compliance theater.** `skill-index` forces the agent to classify a skill as cognitive or workflow before invoking it, ensuring the right mind-state is loaded.
- **Forcing questions make assumptions explicit.** `spec-lock`, `grill-me`, and `cognitive-gate` use questions that cannot be answered with a checkbox; they require written articulation.
- **Audit checks prevent false readiness.** `cognitive-gate` and `orchestrator` require the agent to answer specific readiness questions before proceeding.

## Methodology/Architecture/Process

| Skill | Primary Ritual | What It Prevents |
|---|---|---|
| `kimi-genesis-orch` | Preflight gate + 4 forcing questions | Action bias; skipping orientation |
| `skill-index` | 7-marker diagnostic scan | Misclassifying cognitive strategies as workflows |
| `prompt-improver` | Research-before-questions loop | Asking vague, under-constrained questions |
| `cognitive-gate` | ORIENT → AUDIT → VERIFY | Scope creep, false completion claims |

- **The cold-read ritual** appears across multiple skills: before declaring understanding, the agent must read the material as if encountering it for the first time.
- **Grounding tax:** every concept must be anchored to a file, path, or command before it can be used in reasoning.

## Connections

- [Cognitive Strategy Skills — Hub](Cognitive%20Strategy%20Skills%20%E2%80%94%20Hub.md) — parent taxonomy.
- [Phase Separation & Vertical Slices](Phase%20Separation%20%26%20Vertical%20Slices.md) — next phase after preflight: separating understanding from action.
- [Evidence-Before-Theory & Skeptical Analysis](Evidence-Before-Theory%20%26%20Skeptical%20Analysis.md) — how to gather evidence once oriented.
- [Agentic AI](Agentic%20AI.md) — cognitive architectures that rely on preflight gates.

## Key Tools/People/Sources Referenced

- **4 forcing questions** — success artifact, read set, scope boundary, dimension of choice.
- **7 diagnostic markers** — questions as gates, cognitive failure modes, preflight ritual, positive-negative paired, named forcing mechanism, consumer sovereignty, phase separation.
- **ORIENT → AUDIT → VERIFY** — triple-gated preflight from `cognitive-gate`.

---
*Source: [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md)*
