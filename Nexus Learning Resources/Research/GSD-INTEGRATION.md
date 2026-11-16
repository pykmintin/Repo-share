> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Zettelkasten Starter Kit: GSD Integration

**Source:** https://github.com/groepl/Obsidian-Zettelkasten-Starter-Kit
**GSD Phase:** Knowledge Capture & Synthesis
**Mapping Date:** 2026-02-20

---

## GSD Workflow Mapping

```
GSD Phase          → Zettelkasten Stage
─────────────────────────────────────────
discuss-phase      → Fleeting Notes (capture raw ideas)
plan-phase         → Literature Notes (process & own words)
execute-phase      → Permanent Notes (atomic, linked)
verify-phase       → Structure Notes (index & validate)
```

---

## Folder Structure → GSD Templates

| Zettelkasten Folder | GSD Template | Purpose |
|---------------------|--------------|---------|
| `00 - Inbox` | `{project}-INBOX.md` | Intent Lock required before capture |
| `01 - Fleeting Notes` | `fleeting-note-template.md` | Quick captures (24-48h expiry) |
| `02 - Literature Notes` | `literature-note-template.md` | Source processing + citations |
| `03 - Permanent Notes` | `permanent-note-template.md` | Atomic ideas with links |
| `04 - Structure Notes` | `structure-note-template.md` | Hub/index for navigation |
| `99 - Meta` | `meta-template.md` | System maintenance |

---

## Template Integration

### 1. Intent Lock for Capture
Before adding to `00 - Inbox`:
```markdown
---
intent: "Capture insight about [topic]"
source: "Book/Article/Conversation"
confidence: 0.0-1.0
next_action: "Process to Literature Notes by [date]"
---
```

### 2. Architect/Critic Branches for Processing
When converting Fleeting → Literature → Permanent:
- **Architect Branch:** Best case for the idea
- **Critic Branch:** Challenges, limitations, alternatives
- **Cross-Reference:** Link to existing Permanent Notes
- **Synthesis:** Final Permanent Note with safeguards

### 3. Quality Heuristics for Permanent Notes
Before marking as Permanent:
- [ ] **Surprise Test:** Did this challenge existing understanding?
- [ ] **Explanation Test:** Can explain to a colleague?
- [ ] **Integration Test:** Linked to ≥3 existing notes?
- [ ] **Cross-Reference Test:** Explicit type/strength on all links?

---

## Usage in GSD Projects

### Knowledge Research Workflow
```
1. Intent Lock: "Research [topic] for Project X"
2. Capture: Fleeting Notes during reading
3. Branch Analysis:
   - Architect: Best claims from sources
   - Critic: Failure modes, gaps, contradictions
4. Cross-Reference: Link to project knowledge base
5. Synthesis: Permanent Notes with confidence scores
6. Output: Structure Note for project deliverable
```

### Meeting Notes Integration
```
1. Meeting → Raw notes (Fleeting)
2. 24h processing → Literature Notes (decisions/actions)
3. Permanent Notes: Key insights linked to project
4. Structure Note: Meeting index for future reference
```

---

## Files to Use

| File | Purpose | When to Use |
|------|---------|-------------|
| `Starter-Kit/00 - Inbox/*` | Capture | During research/reading |
| `Starter-Kit/01 - Fleeting Notes/*` | Quick notes | Immediate capture |
| `Starter-Kit/02 - Literature Notes/*` | Processed sources | Within 24-48h |
| `Starter-Kit/03 - Permanent Notes/*` | Atomic ideas | After validation |
| `Starter-Kit/04 - Structure Notes/*` | Indexes | For navigation |

---

## Customization for GSD

Add to each note frontmatter:
```yaml
---
gas_project: "PROJECT-NAME"
gas_phase: "discuss|plan|execute|verify"
gas_branch: "architect|critic|synthesis"
confidence: 0.0-1.0
status: "fleeting|literature|permanent|archived"
---
```

---

## See Also
- Original: https://github.com/groepl/Obsidian-Zettelkasten-Starter-Kit
- GSD Protocols: `../../protocols/`
- Meeting Integration: `../workflows/meeting-minutes/`

---

*See also [GSD Zettelkasten Integration](../Wiki/GSD%20Zettelkasten%20Integration.md) for related synthesis.*
