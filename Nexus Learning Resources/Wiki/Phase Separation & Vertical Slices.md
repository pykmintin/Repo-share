---
title: "Phase Separation & Vertical Slices"
date: 2026-06-15
tags:
  - cognitive-strategies
  - separation-of-phases
  - vertical-slices
  - planning
  - diverge-converge
summary: "Cognitive skills that separate understanding from action and decompose work into vertical, demoable slices."
source: "Research/Cognitive Strategies - Agentic AI Meta-Frameworks.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Phase Separation & Vertical Slices

Synthesis of [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md).

> [!summary] Core Idea
> Different phases of work require different mental states: diagnosis needs openness, implementation needs decisiveness, and synthesis needs distance. Phase-separation skills enforce these boundaries, while vertical-slice planning keeps every increment externally observable.

## Key Claims/Findings

- **Mixing phases corrupts both.** Diagnosing while fixing produces drive-by patches; planning while executing produces never-ending refinement. `debug-like-expert`, `tdd`, and `spec-lock` enforce hard boundaries.
- **Vertical slices retire risk early.** `decompose-into-slices` replaces horizontal layer-cake plans with end-to-end tracer bullets, each proving the system can work before breadth is added.
- **Invisible progress is the enemy.** A slice is complete only when an external observer can see behavioral change. Internal artifacts alone do not count.
- **Design must precede implementation.** `swarm-coding` and `plan` forbid launching implementation workers until contracts, boundaries, and interfaces are explicit.

## Methodology/Architecture/Process

| Skill | Phase Structure | What It Prevents |
|---|---|---|
| `tdd` | RED → GREEN → REFACTOR | Mixing diagnosis, implementation, cleanup |
| `spec-lock` | INGEST → RESEARCH → ARTICULATE → QUESTION | Asking users to do the agent's thinking |
| `plan` | Parts Inventory → Decision Digest | Hidden trade-offs, anchoring on first plan |
| `swarm-coding` | Design artifact → bounded workers | Design drift during implementation |
| `decompose-into-slices` | Dependency graph of vertical slices | Horizontal layer-cake plans |
| `turn-discipline` | Execute → Explore → Articulate → WAIT | Executing without exploring |

- **Diverge→Converge inside planning:** `plan` generates multiple component arrangements internally before producing a Decision Digest; `decompose-into-slices` explores multiple slice arrangements before settling.
- **Three-turn trajectory mapping:** `turn-discipline` requires mapping what the user sees and decides over the next three turns before proposing an option.

## Connections

- [Cognitive Strategy Skills — Hub](Cognitive%20Strategy%20Skills%20%E2%80%94%20Hub.md) — parent taxonomy.
- [Pre-Action Rituals & Preflight](Pre-Action%20Rituals%20%26%20Preflight.md) — the orientation that starts every phase.
- [Evidence-Before-Theory & Skeptical Analysis](Evidence-Before-Theory%20%26%20Skeptical%20Analysis.md) — evidence gathering as a distinct phase.
- *GSD Research* — project planning and execution methodology.

## Key Tools/People/Sources Referenced

- **Vertical tracer bullets** — end-to-end slices that prove the hardest path first.
- **Decision Digest** — 3–5 non-fakeable bullets naming chosen vs. rejected options.
- **8-slot worker template** — Role, Read set, Project context, Mission, Constraints, Success criteria, Return format, Self-reflection.

---
*Source: [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md)*
