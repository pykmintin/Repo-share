---
title: "Cognitive Strategy Skills — Hub"
date: 2026-06-15
tags:
  - cognitive-strategies
  - meta-cognition
  - skill-design
  - agent-workflow
  - decision-quality
summary: "Hub for the cognitive-strategy taxonomy: 35 canonical skills, 5 master scripts, 6 layers, and 63 atomic strategies."
source: "Research/Cognitive Strategies - Agentic AI Meta-Frameworks.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Cognitive Strategy Skills — Hub

Synthesis of [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md), normalized to `SKILLS_MAP.json` v3.0.0 in `skill-index/`.

> [!summary] Core Idea
> Cognitive strategy skills are externalized thinking structures that compensate for known human and agent biases. The canonical taxonomy contains 35 cognitive skills organized by 5 master scripts and 6 layers, with 63 reusable atomic strategies sitting between scripts and skills.
>
> **Live canonical source:** `~/.config/agents/skills/skill-index/` (junctioned at `.obsidian/_bin/skills`). This page is the synthesized hub; the canonical catalog is the live source.

## Key Claims/Findings

- **Cognitive skills produce a state of mind; workflow skills produce an artifact.** Misclassifying a cognitive skill as a workflow produces compliance theater — following steps without the intended mind-state.
- **The canonical set contains 35 cognitive skills.** The source report claims 34, but with the 5 new skills from Atlas/Doctrine disposition (`deep-analysis`, `prompt-synthesis`, `prompt-critique-patterns`, `qc-lock`, `adversarial-workflow`), the canonical count is 35. The 5 new skills fill gaps in the analysis → critique → synthesis → workflow pipeline.
- **Five master scripts recur across all skills:**
  1. Diverge → Converge
  2. Evidence Before Theory
  3. Separation of Phases
  4. Consumer / Caller Sovereignty
  5. Anti-Pattern as Definition
- **Six layers describe where a skill operates:** Meta-Cognitive, Forcing Function, State & Memory, Orchestration, Domain Specialist, and Workflow / Utility.
- **Sixty-three atomic strategies form the missing middle layer** between master scripts and skills — reusable cognitive moves such as cold-read rituals, adversarial synthesis, vertical tracer bullets, stakes calibration, and decision ledger contracts. See live strategy catalog at `~/.config/agents/skills/skill-index/references/strategy-catalog.md`.

## Methodology/Architecture/Process

| Layer | Purpose | Canonical Cognitive Skills | How to Identify |
|---|---|---|---|
| Meta-Cognitive | How to think before acting | `kimi-genesis-orch`, `design-an-interface`, `debug-like-expert`, `prompt-improver`, `spec-lock`, `grill-me`, `sidekick`, `web-research`, `write-docs`, `skill-index`, `orchestrator`, `code-optimizer`, `plan`, `research-prompt-builder`, `atomic-breakdown`, `research-summarization`, `turn-discipline`, `deep-analysis`, `prompt-synthesis`, `prompt-critique-patterns` | Has preflight, forcing questions, strategy catalog |
| Forcing Function | Gates or rituals that prevent drift | `cognitive-gate`, `verify-before-complete`, `tdd`, `observability`, `qc-lock` | Named ritual or dead-man's switch |
| State & Memory | Persistent thinking across sessions | `decompose-into-slices`, `deep-research-swarm`, `forensics`, `planning-with-files`, `handoff` | Uses artifacts to survive truncation |
| Orchestration | Multi-agent complexity management | `orchestrator`, `swarm-coding`, `security-review`, `api-design`, `code-optimizer`, `adversarial-workflow` | Defines isolation or coordination specs |
| Domain Specialist | Deep expertise with cognitive forcing | `scientific-problem-selection`, `plan`, `research-prompt-builder` | Domain-specific anti-patterns |
| Workflow / Utility | Direct execution with clear steps | *(101 workflow skills)* | Tool references, checkable output |

- **Single skills can span multiple layers.** The load-bearing layer determines how the skill should be applied. For example, `decompose-into-slices` is primarily State & Memory but contains Meta-Cognitive elements.
- **The hidden ideology:** every cognitive skill assumes the operator is overconfident, biased, and hasty, and builds guardrails against those defaults.

## Connections

- [Pre-Action Rituals & Preflight](Pre-Action%20Rituals%20%26%20Preflight.md) — meta-cognitive and forcing-function skills.
- [Evidence-Before-Theory & Skeptical Analysis](Evidence-Before-Theory%20%26%20Skeptical%20Analysis.md) — evidence-first and skeptical reasoning skills.
- [Phase Separation & Vertical Slices](Phase%20Separation%20%26%20Vertical%20Slices.md) — phase-separation and diverge-converge skills.
- *Anti-Pattern Detection & Bias Countermeasures* — anti-pattern-as-definition skills and bias map.
- [State, Memory & Orchestration](State%2C%20Memory%20%26%20Orchestration.md) — state-memory and orchestration skills.
- [Agentic AI](Agentic%20AI.md) — broader cognitive architectures.
- [Prompt Engineering](Prompt%20Engineering.md) — how cognitive strategies shape prompt design.
- [Workflow Orchestration](Workflow%20Orchestration.md) — integration of cognitive skills into workflows.
- *Skill Index Strategy Catalog* — canonical 63-strategy atomic catalog.

## Key Tools/People/Sources Referenced

Canonical sources (live via junction at `.obsidian/_bin/skills` → `~/.config/agents/skills/skill-index`):

- **`SKILLS_MAP.json` v3.0.0** — machine-readable catalog at `~/.config/agents/skills/skill-index/SKILLS_MAP.json`.
- **Strategy catalog** — `~/.config/agents/skills/skill-index/references/strategy-catalog.md` (63 strategies).
- **Cognitive skills inventory** — `~/.config/agents/skills/skill-index/references/cognitive-skills-inventory.md` (35 skills).
- **Skill index lens** — `~/.config/agents/skills/skill-index/SKILL.md` (taxonomy and diagnostic markers).

---
*Source: [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md)*
