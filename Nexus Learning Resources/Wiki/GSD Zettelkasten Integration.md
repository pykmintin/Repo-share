---
title: "GSD Zettelkasten Integration"
date: 2026-06-09
tags:
  - gsd
  - zettelkasten
  - knowledge-management
  - workflow
  - integration
summary: "Mapping between GSD workflow phases and Zettelkasten note stages with template integration and quality heuristics."
source: "Research/GSD-INTEGRATION.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# GSD Zettelkasten Integration

Synthesis of [GSD-INTEGRATION](../Research/GSD-INTEGRATION.md).

> [!summary] Core Idea
> GSD workflow phases map directly to Zettelkasten note stages: discuss-phase → Fleeting Notes, plan-phase → Literature Notes, execute-phase → Permanent Notes, verify-phase → Structure Notes. This creates a bidirectional bridge between project execution and knowledge capture.

## Phase-to-Stage Mapping

| GSD Phase | Zettelkasten Stage | Purpose |
|-------------|-------------------|---------|
| **discuss-phase** | Fleeting Notes | Capture raw ideas (24–48h expiry) |
| **plan-phase** | Literature Notes | Process sources + citations |
| **execute-phase** | Permanent Notes | Atomic ideas with links |
| **verify-phase** | Structure Notes | Index & validate |

## Template Integration

### Intent Lock for Capture
Before adding to `00 - Inbox`:
```yaml
---
intent: "Capture insight about [topic]"
source: "Book/Article/Conversation"
confidence: 0.0-1.0
next_action: "Process to Literature Notes by [date]"
---
```

### Architect/Critic Branches
When converting Fleeting → Literature → Permanent:
- **Architect Branch:** Best case for the idea
- **Critic Branch:** Challenges, limitations, alternatives
- **Cross-Reference:** Link to existing Permanent Notes
- **Synthesis:** Final Permanent Note with safeguards

### Quality Heuristics for Permanent Notes
- [ ] **Surprise Test:** Did this challenge existing understanding?
- [ ] **Explanation Test:** Can explain to a colleague?
- [ ] **Integration Test:** Linked to ≥3 existing notes?
- [ ] **Cross-Reference Test:** Explicit type/strength on all links?

## GSD Frontmatter Customization

```yaml
---
gas_project: "PROJECT-NAME"
gas_phase: "discuss|plan|execute|verify"
gas_branch: "architect|critic|synthesis"
confidence: 0.0-1.0
status: "fleeting|literature|permanent|archived"
---
```

## Knowledge Research Workflow

1. **Intent Lock:** "Research [topic] for Project X"
2. **Capture:** Fleeting Notes during reading
3. **Branch Analysis:** Architect (best claims) + Critic (failure modes, gaps)
4. **Cross-Reference:** Link to project knowledge base
5. **Synthesis:** Permanent Notes with confidence scores
6. **Output:** Structure Note for project deliverable

## Connections

- [Zettelkasten Method](Zettelkasten%20Method.md) — Core Zettelkasten methodology
- *GSD Planning System - Architecture Report* — GSD architecture deep dive
- *GSD2 For Dummies - Practical Guide* — Practical GSD2 operator guide
- See also [Workflow Orchestration](Workflow%20Orchestration.md) cluster

## Key Sources Referenced

- **Original:** https://github.com/groepl/Obsidian-Zettelkasten-Starter-Kit
- **GSD Protocols:** `../../protocols/`

---

*Source: [GSD-INTEGRATION](../Research/GSD-INTEGRATION.md)*
