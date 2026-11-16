> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Research Synthesis: How to Make the Best Quality AGENTS.md

**Sources analyzed:** 9 primary sources including an ETH Zurich academic study (2,923 repos), GitHub's analysis of 2,500+ agent files, OpenAI Codex documentation, the AGENTS.md standard specification, and field guides from Builder.io, Augment, and Packmind.
**Confidence:** High for structural recommendations; moderate for performance claims (limited to single academic study).

---

## The Core Finding (Evidence First)

An ETH Zurich study of 2,923 GitHub repositories found that **LLM-generated AGENTS.md files reduced task success rates by ~3% and increased inference costs by over 20%** while requiring 2–4 additional reasoning steps. Human-curated files provided only a marginal ~4% performance gain — but incurred the same token overhead.

**What this means:** The quality of an AGENTS.md is not about volume or comprehensiveness. It is about **precision** — every line must earn its place in the context window. A bad line cascades into bad plans, bad code, and bad results across every session.

---

## The 6 Core Areas (From GitHub's 2,500+ File Analysis)

The highest-performing AGENTS.md files consistently cover these six areas, in rough priority order:

| Area | Why It Matters | Anti-Pattern |
|---|---|---|
| **1. Commands** | Agents reference these constantly. Put them early. | Listing only tool names without flags/options |
| **2. Testing** | Agents need to verify their own work. | "Run the tests" — vague, no scope |
| **3. Project Structure** | Prevents repeated discovery phases. | Pasting full directory trees |
| **4. Code Style** | One real snippet beats three paragraphs. | Abstract descriptions without examples |
| **5. Git Workflow** | Commit format, branch naming, merge vs. rebase. | No guidance on autonomy boundaries |
| **6. Boundaries** | What the agent must never touch. | No negative constraints |

---

## The 8 Critical Anti-Patterns (Define Quality by What to Avoid)

### 1. The Monolithic Mega-Prompt
**The failure:** 500+ line files that try to encode every project convention. LLMs compress context, reinterpret instructions, and optimize for intent rather than strict execution. Long instructions dilute attention and steps toward the end rely on lossy memory.

**The fix:** Keep the root AGENTS.md under **60–300 lines**. HumanLayer keeps theirs under 60. Every line goes into every session.

### 2. Vague or Ambiguous Instructions
**The failure:** "Run the tests," "Build it properly," "Deploy carefully." The agent has no actionable ground.

**The fix:** Use exact commands with flags. `uv run pytest tests/unit/` (fast, mocked) vs. `uv run pytest tests/integration/` (requires Docker).

### 3. No Good/Bad Examples
**The failure:** Agents copy legacy or anti-pattern code without explicit guidance.

**The fix:** Include concrete code snippets showing your style. One real snippet showing good output beats three paragraphs describing it.

### 4. Forcing Full Builds
**The failure:** Agents running complete test suites for every small change. In non-trivial codebases, this wastes minutes per iteration.

**The fix:** Provide **file-scoped commands**:
```markdown
# Type check a single file
npm run tsc --noEmit path/to/file.tsx

# Full build only when explicitly requested
npm run build:app
```

### 5. Unclear Permission Boundaries
**The failure:** No guidance on what the agent can do autonomously vs. what requires approval.

**The fix:** Use the **three-tier boundary pattern**:
- ✅ **Always do:** Read files, run linters on single files, run unit tests
- ⚠️ **Ask first:** Install packages, git push, delete files, full builds
- 🚫 **Never do:** Commit secrets, edit vendor dirs, modify CI/CD config

### 6. Including Sensitive Information
**The failure:** Hardcoded credentials, API keys, database URLs in the AGENTS.md.

**The fix:** Reference secret locations, never embed them:
```markdown
## Configuration
- `DATABASE_URL`: From AWS Secrets Manager (`prod/database`)
- `API_KEY`: From environment variables
```

### 7. Letting It Become Outdated
**The failure:** The hardest part isn't writing AGENTS.md — it's **keeping it accurate** as the codebase evolves. Three months later, the file still says "we use Jest" after switching to Vitest.

**The fix:** Treat AGENTS.md as **living infrastructure**, not static documentation. Review it in PRs when processes change. Audit quarterly.

### 8. Single File for Monorepos
**The failure:** One massive AGENTS.md at the root with framework rules, database patterns, frontend conventions, and CI config all loaded at once. Irrelevant context crowds out what matters.

**The fix:** Use **nested/hierarchical AGENTS.md files**:
```
monorepo/
├── AGENTS.md              # Org-wide standards, general patterns
├── backend/
│   └── AGENTS.md          # Python/FastAPI/PynamoDB specific
├── frontend/
│   └── AGENTS.md          # React/TypeScript specific
└── infrastructure/
    └── AGENTS.md          # Terraform/AWS specific
```
The nearest file to the edited file takes precedence. Most tools load root files at startup and subdirectory files only when you touch files there.

---

## The Optimal Structure (Progressive Disclosure)

Don't put everything in AGENTS.md. Use **progressive disclosure** — reference separate files so the agent reads them only when relevant.

### Root AGENTS.md Template (Keep Under 100 Lines)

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
- `src/` — Application source (read from here)
- `tests/` — Unit and integration tests
- `docs/` — Documentation (write to here)
- `app/components/` — Reusable UI components

## Code Style
See @docs/code-style.md for detailed conventions.
Key rules:
- Functional components only, no classes
- Use mobx with `useLocalStore` for state
- Use design tokens from `DynamicStyles.tsx`, no hardcoding

## Testing
- Unit: `npm run vitest run <path>`
- Integration: requires Docker, run `npm run test:integration`
- All tests must pass before merge

## Boundaries
- ✅ Always: Read any source file, run linters/formatters on single files
- ⚠️ Ask first: Install packages, git push, delete files, full builds
- 🚫 Never: Commit secrets, edit `node_modules/`, modify CI/CD config

## When Stuck
Ask a clarifying question, propose a short plan, or open a draft PR with notes.
```

### What to Reference, Not Embed

| Content | Where It Lives | Why |
|---|---|---|
| Detailed architecture | `docs/architecture.md` | Prevents stale embedded diagrams |
| API specifications | `docs/api-reference.md` | Large, changes frequently |
| Database schema | `docs/database-schema.md` | Agent reads only when touching DB code |
| Detailed style guide | `docs/code-style.md` | Too long for root file |
| Security runbook | `docs/security.md` | Sensitive, needs restricted access |

---

## Tool-Specific Discovery Rules

Different agents load AGENTS.md differently. Know your tool:

| Tool | Discovery Behavior | Key Limit |
|---|---|---|
| **OpenAI Codex** | Root → leaf, merges with blank lines. 32 KiB combined max. | `AGENTS.override.md` takes precedence per dir |
| **Claude Code** | Root + parent dirs + child dirs (lazy). `CLAUDE.md` is native. | No AGENTS.md support yet (feature request open) |
| **Cursor** | `.cursorrules` deprecated; now uses `.cursor/rules/*.mdc` + AGENTS.md | Supports `globs` frontmatter for file-scoped rules |
| **GitHub Copilot** | `.github/copilot-instructions.md` + custom agents in `.github/agents/` | Custom agents use YAML frontmatter with `name`/`description` |
| **Amp** | Root + parents + `$HOME/.config/AGENTS.md`. Subtree files lazy-loaded. | Supports `@file` references and `globs` frontmatter |
| **Gemini CLI** | Configurable via `contextFileName` setting | Defaults to `GEMINI.md` but accepts `AGENTS.md` |

**Migration tip:** If you have `CLAUDE.md`, symlink it to `AGENTS.md` for cross-tool compatibility: `mv CLAUDE.md AGENTS.md && ln -s AGENTS.md CLAUDE.md`.

---

## The Maintenance Protocol (The Real Hard Part)

Bootstrapping AGENTS.md is trivial. Maintenance is not. Use this quarterly audit:

1. **Command accuracy:** Do the listed commands still work? Have flags changed?
2. **Stack currency:** Are the versions and dependencies still correct?
3. **Boundary validity:** Have new risky operations emerged that need gating?
4. **Example freshness:** Do the good/bad code examples still reflect current practice?
5. **Reference integrity:** Do linked files still exist and contain current info?

**Rule:** Update AGENTS.md in the same PR that changes the underlying process, command, or convention. Never let the file drift from reality.

---

## Key Takeaways

1. **Shorter is better.** Under 300 lines. Under 60 is ideal. Every line is a tax on every session.
2. **Specificity beats comprehensiveness.** "React 18 with TypeScript, Vite, and Tailwind" not "React project."
3. **Examples over explanations.** One real code snippet beats three paragraphs.
4. **File-scoped commands.** Never force full builds for small changes.
5. **Three-tier boundaries.** Always / Ask First / Never. The negative constraints are load-bearing.
6. **Nested for monorepos.** Root for global, subdirs for specific. Nearest wins.
7. **Reference, don't embed.** Link to detailed docs. Progressive disclosure preserves context budget.
8. **Write it yourself.** Auto-generated AGENTS.md files hurt more than they help.
9. **Maintain or delete.** An outdated AGENTS.md misleads more than no AGENTS.md at all.

-

---

*See also [AGENTS.md Best Practices](../Wiki/AGENTS.md%20Best%20Practices.md) for related synthesis.*
