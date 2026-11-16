---
title: "State, Memory & Orchestration"
date: 2026-06-15
tags:
  - cognitive-strategies
  - state-memory
  - orchestration
  - multi-agent
  - persistence
summary: "Cognitive skills that persist thinking across sessions and coordinate multiple agents without losing coherence."
source: "Research/Cognitive Strategies - Agentic AI Meta-Frameworks.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# State, Memory & Orchestration

Synthesis of [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md).

> [!summary] Core Idea
> Context windows are volatile RAM; files are persistent disk. State-memory skills exploit this hierarchy to survive truncation, while orchestration skills manage the cognitive load of coordinating multiple parallel agents.

## Key Claims/Findings

- **Filesystem = disk; context window = RAM.** `planning-with-files` explicitly models this hierarchy and uses the 2-Action Rule to force progress saves before context is lost.
- **Dependency graphs beat task lists.** `decompose-into-slices` and `planning-with-files` use topological relationships rather than linear sequences, making state recoverable and parallelizable.
- **Handoffs must be written for strangers.** `handoff` forbids origin stories and requires a sanity check: can a fresh agent resume from this document alone?
- **Orchestration is cognitive-load management.** `orchestrator` does not just dispatch subagents; it uses an 8-slot template, consensus protocol, and fresh-spawn recovery rule to keep coordination tractable.

## Methodology/Architecture/Process

| Skill | State / Coordination Mechanism | What It Prevents |
|---|---|---|
| `planning-with-files` | 2-Action Rule, 3-Strike Error Protocol, 5-Question Reboot | Context loss, repetition spirals |
| `handoff` | Stranger-optimized `continue.md` + sanity check | Implicit-knowledge handoffs |
| `decompose-into-slices` | Dependency graph of vertical slices | Flat, unrecoverable task lists |
| `forensics` | Read-only artifact analysis | Polluting the archaeological record |
| `orchestrator` | 8-slot template, consensus protocol, fresh-spawn recovery | Vague workers, confirmation bias, context exhaustion |
| `deep-research-swarm` | Parallel agents + cross-verification + state files | Single-perspective bias |
| `api-design` | Deep-module contracts for future callers | Design drift across consumers |

- **Fresh-spawn recovery:** when context degrades, spawn a new agent rather than pushing forward with degraded memory.
- **Consensus before action:** subagents must present reasoning and reach agreement before the orchestrator acts on their output.

## Related coordination implementations (later Collections evidence; not adopted)

The skills above coordinate *cognitive work and handoffs*. Separate products can coordinate *runtime coding agents*; evidence of a product's described design does not establish it is installed, superior to Overseer or approved for project dispatch.

| Candidate | Distinct control mechanism | Boundary |
| --- | --- | --- |
| **Paperclip** | Organization-level goals, assignments, heartbeat/cost controls and approval/audit concepts | Source-backed project description in *2026-11-10-collections-comprehension-batch-01*; no local trial or adoption |
| **Orchestrator.inc / agent-orchestrator** | Desktop coding-agent workspace with isolated Git branches/worktrees, task supervision and PR/CI visibility | [Maintainer source](https://github.com/OrchestratorInc/agent-orchestrator), reconciled in *2026-11-10-collections-comprehension-batch-02*; no local trial or adoption |
| **Everything Claude Code (ECC)** | A broad bundle of engineering skills, agents, hooks, review workflows and memory conventions that augments an agent harness; **not** a desktop worktree/PR supervisor or an organization-level budget manager | [Maintainer source](https://github.com/affaan-m/ECC), reconciled in *2026-11-10-collections-comprehension-batch-03*; numeric component counts are version-specific; uninstalled/unevaluated here |
| **Agency Agents** | Catalogue of role-oriented agent instructions, deliverables and workflows for software, design, research and marketing; not a deployed multi-agent runtime | [Maintainer source](https://github.com/msitarzewski/agency-agents), compared with ECC and execution control planes in *2026-11-10-collections-comprehension-batch-04*. No dispatch rights, installation or quality test. |

These approaches differ from the existing agent operating rules, and from each other. Select by the specific coordination problem and verified capabilities; do not replace the project-owned authority or infer permission to dispatch agents from a saved reel.

## Connections

- [Cognitive Strategy Skills — Hub](Cognitive%20Strategy%20Skills%20%E2%80%94%20Hub.md) — parent taxonomy.
- *Multi-Process LLM Agents* — multi-agent coordination patterns.
- [Phase Separation & Vertical Slices](Phase%20Separation%20%26%20Vertical%20Slices.md) — how state-memory skills relate to slicing.
- [Pre-Action Rituals & Preflight](Pre-Action%20Rituals%20%26%20Preflight.md) — orchestration preflight gates.

## Key Tools/People/Sources Referenced

- **2-Action Rule** — save progress after every two actions.
- **3-Strike Error Protocol** — diagnose → alternative → rethink → escalate.
- **8-slot worker template** — canonical prompt structure for subagents.
- **Consensus protocol** — no action until reasoning is aligned.

---
*Source: [Cognitive Strategies - Agentic AI Meta-Frameworks](../Research/Cognitive%20Strategies%20-%20Agentic%20AI%20Meta-Frameworks.md)*
