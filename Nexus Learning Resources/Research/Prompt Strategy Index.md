> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Prompt Strategy Index

## Purpose

This file organizes the prompting strategies that most directly improve agent output quality.

It is not a generic prompt collection.

It exists to answer:
- which prompt tactics are canonical defaults
- which tactics are reusable operational patterns
- which tactics are high-rigor or opt-in
- which tactics are examples only
- when each tactic becomes valuable in workflow context

Use this after `PRECEDENCE-INDEX.md`.

## Primary Principle

Prompting quality here is judged by whether it forces:
- real understanding before action
- explicit constraints and success criteria
- evidence-backed claims
- independent critique
- decision-oriented synthesis
- explicit closure integrity

If a prompt tactic does not reliably improve one of those, it is secondary.

## Prompt Strategy Families

### 1. Intent Lock Patterns

Purpose:
- force the agent to state action, method, constraints, and verification before doing work

Core value:
- reduces shallow execution
- makes approach auditable before output starts

Status:
- canonical default

Main sources:
- `Atlas/Doctrine/PROMPT-RIGOR-GOVERNANCE.md`
- `Atlas/Doctrine/QUALITY-DISCIPLINE-GUIDE.md`

Future asset:
- `INTENT-LOCK-PATTERNS.md`

### 2. Research Extraction Patterns

Purpose:
- force extraction of claims, mechanisms, contradictions, and reusable rules rather than summary-only behavior

Core value:
- turns reading into evidence-backed synthesis
- prevents “looks good” summaries from masquerading as understanding

Status:
- canonical default for research/synthesis tasks

Main sources:
- `HDCS_COGNITIVE_PROCESS.md`
- `Atlas/Doctrine/PROMPT-RIGOR-GOVERNANCE.md`
- `Atlas/Doctrine/QUALITY-DISCIPLINE-GUIDE.md`

Future asset:
- `PROMPT-RESEARCH-EXTRACTION-PATTERNS.md` <!-- FUTURE: not yet created -->

### 3. Multi-Perspective Critique Patterns

Purpose:
- force at least one independent adversarial or falsifying pass before closure

Core value:
- reduces single-perspective failure
- surfaces hidden assumptions and weak spots

Status:
- canonical default for significant work

Main sources:
- `Atlas/Doctrine/GSD_AGENT_WORKFLOWS_FEEDBACK_CYCLES.md`
- `Atlas/Doctrine/QUALITY-DISCIPLINE-GUIDE.md`
- `Atlas/Doctrine/QC_LOCK.md`

Future asset:
- `PROMPT-CRITIQUE-PATTERNS.md`

### 4. Synthesis And Selection Patterns

Purpose:
- force choice, rejection, tradeoff reasoning, and explicit next-step closure

Core value:
- prevents summary-only endings
- turns outputs into decisions instead of commentary

Status:
- canonical default for meaningful closures

Main sources:
- `Atlas/Doctrine/PROMPT-RIGOR-GOVERNANCE.md`
- `Atlas/Doctrine/HDCS_COGNITIVE_PROCESS.md`
- `Atlas/Doctrine/QUALITY-DISCIPLINE-GUIDE.md`

Future asset:
- `PROMPT-SYNTHESIS-PATTERNS.md`

### 5. Stakes Calibration Patterns

Purpose:
- scale rigor based on blast radius and decision risk

Core value:
- avoids overkill on trivial work
- avoids under-rigor on important work

Status:
- canonical default at the principle level
- exact thresholds remain heuristic

Main sources:
- `Atlas/Doctrine/GSD_AGENT_WORKFLOWS_FEEDBACK_CYCLES.md`
- `Atlas/Doctrine/QC_LOCK.md`

### 6. High-Rigor Prompt Patterns

Purpose:
- activate stronger decomposition, options, cross-impact, bias audit, and deeper validation for high-stakes tasks

Core value:
- improves robustness in architecture, refactors, security, or integrity-sensitive work

Status:
- opt-in / stake-triggered

Main sources:
- `Atlas/Doctrine/QC_LOCK.md`

### 7. Strict-Mode Workflow Prompts

Purpose:
- force user gates between inventory, analysis, and execution

Core value:
- useful when side effects are risky and human checkpoints are required

Status:
- opt-in only

Main sources:
- `Atlas/Doctrine/WORKFLOW-GUIDANCE.md`

### 8. Example / Recipe Prompting

Purpose:
- provide example prompt shapes, sample branching recipes, and prompt skeletons

Core value:
- training and inspiration

Status:
- reference only

Main sources:
- `Atlas/Doctrine/HDCS_COGNITIVE_PROCESS.md`

### 9. Workflow Prompting Patterns

Purpose:
- connect prompt tactics into an end-to-end operating loop

Core value:
- makes the doctrine practical instead of fragmentary
- shows what happens before spawn, during execution, after return, and at closure

Status:
- operational default once written

Main sources:
- `Atlas/Doctrine/GSD_AGENT_WORKFLOWS_FEEDBACK_CYCLES.md`
- `Atlas/Tools/judge.md` <!-- FUTURE: not yet created -->
- `Atlas/Tools/sidekick.md` <!-- FUTURE: not yet created -->

Future asset:
- `WORKFLOW-GUIDANCE.md`

### 10. Deliverable-As-Proof Patterns

Purpose:
- ask for the artifact that demonstrates completion, not just for a generic answer

Core value:
- turns meta-prompting into something concrete
- forces done-ness to be visible in the deliverable itself

Status:
- canonical prompt design tactic

Main sources:
- `Atlas/Doctrine/PROMPT-RIGOR-GOVERNANCE.md`
- `Atlas/Tools/sidekick.md` <!-- FUTURE: not yet created -->
- current doctrine synthesis work

Future asset:
- `META-PROMPTING-DELIVERABLE-PATTERNS.md` <!-- FUTURE: not yet created -->

## Strategy Priority

When building or revising prompt assets, prioritize in this order:

1. intent lock
2. success criteria and evidence rules
3. critique/falsification prompts
4. synthesis/selection prompts
5. stakes-calibration prompts
6. high-rigor extensions
7. workflow prompting patterns
8. deliverable-as-proof patterns
9. examples and recipes

This is the order of actual leverage on output quality.

## Timing Model

### Best created immediately after precedence lock

- `INTENT-LOCK-PATTERNS.md`
- `PROMPT-RESEARCH-EXTRACTION-PATTERNS.md` <!-- FUTURE: not yet created -->
- `PROMPT-CRITIQUE-PATTERNS.md`
- `PROMPT-SYNTHESIS-PATTERNS.md`
- `META-PROMPTING-DELIVERABLE-PATTERNS.md` <!-- FUTURE: not yet created -->

Why:
- these are reusable without needing full research harvest first
- they directly improve future sessions

### Best created after governance docs stabilize

- `SUBAGENT-CONTRACTS.md`
- `SOP-PROMPT-RESEARCH-CRITIQUE.md`
- `WORKFLOW-GUIDANCE.md`

Why:
- these should operationalize canon, not define it prematurely

### Best created after broader prompt-research harvest

- large pattern libraries
- example packs
- quickstarts and teaching docs

Why:
- those benefit from a stable authority model and naming scheme

## Canonical Defaults Vs Heuristics

### Hard defaults

- require explicit intent/method/constraints/verify for significant work
- require testable success criteria before execution
- require evidence or explicit unknown labels
- require critique before closing significant work
- require synthesis to state chosen/rejected/why

### Heuristics and scaffolds

- exact branch counts
- exact number of validation passes
- confidence score thresholds
- aggressive/balanced/conservative labels
- verbose structural templates when the task is simple

## Prompt Asset Backlog

### Write next

1. `INTENT-LOCK-PATTERNS.md`
2. `PROMPT-CRITIQUE-PATTERNS.md`
3. `PROMPT-SYNTHESIS-PATTERNS.md`
4. `PROMPT-RESEARCH-EXTRACTION-PATTERNS.md` <!-- FUTURE: not yet created -->
5. `META-PROMPTING-DELIVERABLE-PATTERNS.md` <!-- FUTURE: not yet created -->

### Write after those

6. `SUBAGENT-CONTRACTS.md`
7. `WORKFLOW-GUIDANCE.md`
8. `SOP-PROMPT-RESEARCH-CRITIQUE.md`

### Write after research harvest

7. example recipe packs
8. onboarding/quickstart prompt docs

## Intake Rule For New Prompt Research

For every new prompt-research doc:
1. identify the strategy family it belongs to
2. extract the durable rule
3. separate hard rule from heuristic
4. decide whether it belongs in governance, pattern asset, SOP, or examples
5. avoid adding it directly to canon unless it truly governs downstream behavior

## Closure Test

This index is working if a fresh session can quickly find:
- how to open a task well
- how to force evidence-backed research
- how to force real critique
- how to force explicit synthesis
- how to know when a task is closed

---

*See also [Prompt Strategy Index](../Wiki/Prompt%20Strategy%20Index.md) for related synthesis.*
