---
title: "AGENTS.md Best Practices"
date: 2026-06-15
tags:
  - agents-md
  - agent-instructions
  - project-context
  - best-practices
  - vault-conventions
summary: "Evidence-based guidelines for writing effective AGENTS.md files that help agents without bloating context windows."
source: "Research/AGENTS.md Best Practices - Research Synthesis.md"
---

> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# AGENTS.md Best Practices

Synthesis of [AGENTS.md Best Practices - Research Synthesis](../Research/AGENTS.md%20Best%20Practices%20-%20Research%20Synthesis.md).

> [!summary] Core Idea
> The quality of an AGENTS.md depends on precision, not volume. Human-curated files provide only marginal gains, while LLM-generated files can actively hurt task success and raise inference costs. Every line must earn its place in the context window.

## Core Finding

An **ETH Zurich study of 2,923 repositories** found that LLM-generated AGENTS.md files:

- Reduced task success rates by ~3%
- Increased inference costs by >20%
- Required 2–4 additional reasoning steps

Human-curated files produced only a ~4% performance gain while incurring the same token overhead.

**Implication:** A bad line cascades into bad plans, bad code, and bad results across every session. **Specificity beats comprehensiveness.**

## The Six Core Areas

Highest-performing AGENTS.md files consistently cover these areas in rough priority order:

| Priority | Area | Why It Matters |
|---|---|---|
| 1 | **Commands** | Agents reference these constantly. Put them early. |
| 2 | **Testing** | Agents need to verify their own work. |
| 3 | **Project Structure** | Prevents repeated discovery phases. |
| 4 | **Code Style** | One real snippet beats three paragraphs. |
| 5 | **Git Workflow** | Commit format, branch naming, merge vs. rebase. |
| 6 | **Boundaries** | What the agent must never touch. |

## Eight Critical Anti-Patterns

| # | Anti-Pattern | Fix |
|---|---|---|
| 1 | **Monolithic mega-prompt** (500+ lines) | Keep root file under 60–300 lines. |
| 2 | **Vague instructions** ("run the tests") | Use exact commands with flags. |
| 3 | **No good/bad examples** | Include concrete code snippets. |
| 4 | **Forcing full builds** | Provide file-scoped commands. |
| 5 | **Unclear permission boundaries** | Use three-tier Always / Ask / Never pattern. |
| 6 | **Including secrets** | Reference secret locations, never embed them. |
| 7 | **Letting it become outdated** | Review in PRs; audit quarterly. |
| 8 | **Single file for monorepos** | Use nested AGENTS.md files. |

## Optimal Structure

Use **progressive disclosure**: embed only what every session needs, link the rest.

### Root File Template

```markdown
# AGENTS.md

## Tech Stack
React 18, TypeScript, Vite, Tailwind CSS, Node 20, pnpm

## Commands
# File-scoped (preferred — fast feedback)
npm run tsc --noEmit <path>
npm run prettier --write <path>
npm run eslint --fix <path>
npm run vitest run <path>

# Full suite (only when explicitly requested)
npm run build
npm run test

## Project Structure
- `src/` — Application source
- `tests/` — Unit and integration tests
- `docs/` — Documentation

## Code Style
See @docs/code-style.md for detailed conventions.
Key rules:
- Functional components only, no classes
- Use design tokens, no hardcoding

## Testing
- Unit: `npm run vitest run <path>`
- Integration: requires Docker, run `npm run test:integration`

## Boundaries
- ✅ Always: Read files, run linters/formatters on single files
- ⚠️ Ask first: Install packages, git push, delete files, full builds
- 🚫 Never: Commit secrets, edit `node_modules/`, modify CI/CD config
```

### Reference, Don't Embed

| Content | Where It Lives |
|---|---|
| Detailed architecture | `docs/architecture.md` |
| API specifications | `docs/api-reference.md` |
| Database schema | `docs/database-schema.md` |
| Detailed style guide | `docs/code-style.md` |
| Security runbook | `docs/security.md` |

## Nested / Hierarchical AGENTS.md

For monorepos, the nearest file to the edited file takes precedence:

```
monorepo/
├── AGENTS.md              # Org-wide standards
├── backend/
│   └── AGENTS.md          # Python/FastAPI specific
├── frontend/
│   └── AGENTS.md          # React/TypeScript specific
└── infrastructure/
    └── AGENTS.md          # Terraform/AWS specific
```

## Tool-Specific Discovery

Different agents load AGENTS.md differently:

| Tool | Discovery | Limit |
|---|---|---|
| **OpenAI Codex** | Root → leaf, merged with blank lines | 32 KiB combined; `AGENTS.override.md` per dir |
| **Claude Code** | Root + parents + child dirs (lazy) | Native `CLAUDE.md`; no AGENTS.md support yet |
| **Cursor** | `.cursor/rules/*.mdc` + AGENTS.md | Supports `globs` frontmatter |
| **GitHub Copilot** | `.github/copilot-instructions.md` + `.github/agents/` | Custom agents use YAML frontmatter |
| **Amp** | Root + parents + `$HOME/.config/AGENTS.md` | Supports `@file` references and `globs` |
| **Gemini CLI** | Configurable via `contextFileName` | Defaults to `GEMINI.md`, accepts `AGENTS.md` |

**Migration tip:** If you have `CLAUDE.md`, symlink it to `AGENTS.md` for cross-tool compatibility.

## Maintenance Protocol

Treat AGENTS.md as living infrastructure. Quarterly audit:

1. Do listed commands still work?
2. Are versions and dependencies still correct?
3. Have new risky operations emerged that need gating?
4. Do examples still reflect current practice?
5. Do linked reference files still exist and stay current?

**Rule:** Update AGENTS.md in the same PR that changes the underlying process, command, or convention.

## Key Takeaways

1. **Shorter is better.** Under 300 lines; under 60 is ideal.
2. **Specificity beats comprehensiveness.** "React 18 with TypeScript, Vite, and Tailwind" not "React project."
3. **Examples over explanations.** One real snippet beats three paragraphs.
4. **File-scoped commands.** Never force full builds for small changes.
5. **Three-tier boundaries.** Always / Ask First / Never.
6. **Nested for monorepos.** Root for global, subdirs for specific.
7. **Reference, don't embed.** Progressive disclosure preserves context budget.
8. **Maintain or delete.** An outdated AGENTS.md misleads more than none at all.

## Connections

- *Agent Identity System Architecture* — AGENTS.md as a file-based authority layer for agent identity
- [Prompt Engineering](Prompt%20Engineering.md) — overlapping discipline in cognitive forcing and instruction design
- [Agentic AI](Agentic%20AI.md) — agent context, behavior shaping, and operational boundaries
- [Quality Discipline Guide](Quality%20Discipline%20Guide.md) — quality discipline that applies to agent-facing documentation
- See also [Prompt Engineering](Prompt%20Engineering.md) cluster for related cognitive-strategy guidance

## Key Sources Referenced

- **ETH Zurich study** — 2,923 repos; found LLM-generated AGENTS.md reduced success and raised costs.
- **GitHub analysis** — 2,500+ agent files; six core areas pattern.
- **OpenAI Codex, Builder.io, Augment, Packmind** — field guides and standard specifications.

---

*Source: [AGENTS.md Best Practices - Research Synthesis](../Research/AGENTS.md%20Best%20Practices%20-%20Research%20Synthesis.md)*
