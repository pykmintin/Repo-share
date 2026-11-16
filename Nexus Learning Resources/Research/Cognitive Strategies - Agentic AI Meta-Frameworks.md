> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Cognitive Strategies & Meta-Frameworks: A Decomposition of Four Methodology Skills
## Introduction

The following analysis examines four skill-definition documents used to guide AI-assisted software development workflows. Rather than treating them as procedural checklists, this report strips each back to its underlying cognitive machinery — the meta-strategies, ideologies, and thinking patterns that make them effective.

The goal is not to summarize *what* each skill instructs, but to reveal *how* it shapes thinking, *why* those shapes work, and where else in human knowledge and practice the same patterns appear.
> [!note] Normalization Note
> This report originally listed 34 numbered skill entries. After normalization against the canonical `SKILLS_MAP.json` v3.0.0, it now presents **30 cognitive skills**; `turn-discipline` and `atomic-breakdown` (each duplicated in the original) appear once, and `react-best-practices` and `sql-insight` are moved to Appendix A as workflow skills with cognitive machinery.

---
## The Four Skills Under Analysis

1. **`design-an-interface`** — API and module design through forced divergence
2. **`debug-like-expert`** — Deep, read-only root cause analysis
3. **`prompt-improver`** — Vague prompt enrichment through research-grounded questioning
4. **`decompose-into-slices`** — Milestone planning via vertical slices and dependency graphs

---
## Part 1: Individual Skill Decompositions

### Skill 1: `design-an-interface`

**What it does as a package:**
This skill treats interface design not as a creative act but as a **comparative discovery process**. It forces the designer to generate *incommensurable* alternatives before any evaluation occurs. The key move is assigning **artificial, contradictory constraints** to parallel agents (minimize methods vs. maximize flexibility vs. ports-and-adapters), which guarantees that the designs occupy different conceptual spaces rather than being variations on a theme.

**The cognitive strategy:**
- **Constraint-Based Ontological Expansion** — By forcing radically different constraints, you make the *design space itself* visible. The first idea is almost never the best because it is anchored to the first metaphor that came to mind. The skill breaks that anchor by making "first idea" impossible.
- **Caller-Sovereign Assessment** — The skill explicitly forbids evaluating designs by implementation difficulty. This is a perspective inversion: the only valid frame is the caller's mental model. What is easy to build is epistemically irrelevant to what is good to use.
- **Compression-First Epistemology** — The "deep module" principle (small interface, hidden complexity) is not merely engineering advice. It is an ideology about how knowledge should be organized: complexity should be *concentrated* behind narrow boundaries, not *distributed* across many surfaces. This mirrors expert cognition, where large inferential structures are compressed into single manipulable tokens (chunking).

**Where else this appears:**
- **Architecture charrettes** — Intensive design sessions where multiple teams produce competing schemes for the same building in a single day
- **TRIZ methodology** — Russian engineering innovation system that uses 40 contradictory principles to force non-obvious solutions
- **A/B testing culture** — The idea that you must have genuinely different alternatives, not just parameter tweaks, to learn anything
- **Charlie Munger's "invert, always invert"** — The practice of solving problems by considering the opposite

---

### Skill 2: `debug-like-expert`

**What it does as a package:**
This skill transforms debugging from a reactive fix-it activity into a **structured scientific investigation**. Its most radical move is the **read-only rule**: you are forbidden from changing code during diagnosis. This creates a strict separation between understanding and acting, preserving causal traceability.

**The cognitive strategy:**
- **Self-Skeptical Empiricism** — The skill imports Karl Popper's philosophy of science into troubleshooting. Every hypothesis must be tested; every fix must be validated. The explicit rule to treat your own code with *more* skepticism than unfamiliar code is a direct countermeasure to **confirmation bias** and the **curse of knowledge** (assuming your mental model is correct because you built it).
- **Epistemic Purity Protocol** — The separation between diagnosis and surgery mirrors the scientific method's separation between observation and intervention. It fights **action bias** — the human tendency to do something rather than sit with uncertainty.
- **Evidence-Grounded Inquiry** — Before any hypothesis, you gather evidence. Before any fix, you explain why it addresses the root cause. This is **bottom-up sensemaking**: let the structure of the problem emerge from the evidence rather than imposing a pre-existing theory.

**Where else this appears:**
- **Medical differential diagnosis** — Physicians are trained to generate multiple hypotheses before testing, and to avoid treating until the diagnosis is firm
- **Aircraft accident investigation** — NTSB investigators are forbidden from speculating publicly; they gather evidence first, then build a chain of causation
- **Lean manufacturing's "5 Whys"** — But with the critical addition that each "why" must be evidenced, not assumed
- **Socratic method** — The discipline of questioning your own assumptions before proposing answers

---

### Skill 3: `prompt-improver`

**What it does as a package:**
This skill handles ambiguity not by guessing, but by **systematically converting vagueness into structured choice**. It uses a four-phase loop: research → generate questions → get clarification → execute with full context. The critical insight is that a vague prompt is not a failure of the user but a **signal that the problem space is under-constrained**.

**The cognitive strategy:**
- **Inductive Problem Framing** — Research comes before hypothesis. You explore the codebase, check history, and gather context before asking questions. This mirrors **grounded theory** from qualitative research: let the data generate the categories, not the other way around.
- **Model-Elicitation Dialogue** — The skill doesn't ask open-ended "what do you want?" questions. It presents a draft model (research findings + multiple-choice options) and invites the user to correct it. This surfaces **tacit knowledge** — things the user knows but hasn't articulated.
- **Progressive Disclosure** — Information is gated by relevance. The skill references deeper documents but doesn't dump them. This is **cognitive load management**: reveal detail only when the current model can accommodate it.

**Where else this appears:**
- **Therapeutic counseling** — Good therapists don't ask "how do you feel?" (too vague); they offer observations and invite correction
- **User research interviews** — The technique of showing a prototype to elicit reactions rather than asking users to imagine what they want
- **Legal discovery** — Lawyers gather documents before forming theories of the case; premature theories lead to missed evidence
- **Journalistic interviewing** — Research the subject deeply before the interview so your questions are grounded and specific

---

### Skill 4: `decompose-into-slices`

**What it does as a package:**
This skill transforms project planning from a linear task list into a **dependency graph of vertical, demoable probes**. Each slice is a "tracer bullet" — a thin thread that cuts end-to-end through all layers to prove the system *can* work before investing in breadth.

**The cognitive strategy:**
- **Uncertainty-Retiring Integration** — Early slices prove the hardest path works. This is **punctuated equilibrium** applied to planning: small, reversible investments that preserve the ability to change direction. It mirrors **optionality theory** from finance — keep your options open by making small, non-committal bets.
- **Topological Cognition** — The shift from "first A, then B, then C" to "A and B are independent; C consumes both" is a fundamental reframe. Work is not a story; it is a graph. This is how modern build systems and compilers think, applied to human planning.
- **Observable-State Definition of Done** — A slice is complete not when code is written, but when an external observer can see a behavioral change. This fights **invisible progress illusion** — the tendency to feel productive because internal artifacts exist even though nothing externally verifiable has happened.
- **Exploration-Exploitation Boundary Maintenance** — The strict separation between "spikes" (learning) and "slices" (building) prevents research tasks from masquerading as deliverables. This is the classic **explore vs. exploit** trade-off made explicit and procedural.

**Where else this appears:**
- **Agile/Scrum user stories** — The "vertical slice" principle is core to Scrum: a story must deliver user-visible value
- **Startup MVP methodology** — Eric Ries's "build-measure-learn" loop is essentially vertical slicing: build the smallest thing that validates the riskiest assumption
- **Film production** — Directors shoot "master scenes" first (end-to-end coverage) before picking up close-ups, ensuring the narrative thread works
- **Cooking** — A chef tests a new dish by making one complete plate before scaling up prep for all ingredients
- **Military reconnaissance** — Send a small team through the entire route before committing the full force


---
## Part 1 (Expanded): Individual Skill Decompositions — Skills 5–30

---

### Master Script: Diverge → Converge (Expanded)

#### Skill 5: `deep-research-swarm`
**What it does as a package:**
Multi-agent deep research orchestration that deploys parallel sub-agents across dimensions to create **contradiction-detection coverage**, then validates through cross-verification before any synthesis. It treats research not as information gathering but as **epistemic triangulation** — converging on truth from multiple independent angles.

**The cognitive strategy:**
- **Parallel Epistemic Probing** — Rather than one deep dive, it sends multiple agents with different methodological lenses. This guarantees that blind spots in one angle are caught by another. It is the research equivalent of stereo vision.
- **Contradiction as Signal** — The skill explicitly hunts for disagreements between sub-agent findings. Where most research workflows treat contradictions as noise, this skill treats them as **the most valuable data** — they mark the boundary of current understanding.
- **Confidence-Weighted Synthesis** — Findings are not averaged; they are weighted by the strength of their evidentiary backing. A single well-supported finding overrides three weakly-supported ones.

**Where else this appears:**
- **Intelligence analysis** — CIA's "Analysis of Competing Hypotheses" (ACH) method requires analysts to generate multiple hypotheses and seek evidence against each
- **Peer review** — The scientific process of independent experts evaluating the same claim from different expertise angles
- **Jury trials** — Multiple jurors evaluate evidence independently before deliberation; the diversity of initial votes predicts accuracy
- ** ensemble forecasting** — Meteorologists run multiple models with different initial conditions; the spread between them indicates forecast uncertainty

---

#### Skill 6: `scientific-problem-selection`
**What it does as a package:**
Named scientific decision frameworks (intuition pumps, parameter paradox, adversity principle) that force **structured evaluation of research ideas before committing years to execution**. It treats problem selection as a decision under uncertainty, not as a matter of personal passion.

**The cognitive strategy:**
- **Named Intuition Pumps** — Rather than vague "gut feeling," it provides concrete mental models ("parameter paradox," "adversity principle") that force the scientist to evaluate their idea through specific conceptual lenses. This makes tacit reasoning explicit and debatable.
- **Pre-Mortem Analysis** — The adversity principle forces the researcher to imagine the project has failed and work backward to identify why. This inverts the natural optimism bias that dominates early-stage planning.
- **Optimization Function Explicitation** — The parameter paradox forces the scientist to name what they are actually optimizing for (impact, feasibility, novelty, career risk). Most researchers optimize implicitly and wonder why they feel conflicted.

**Where else this appears:**
- **Venture capital due diligence** — VCs evaluate startups by imagining the failure modes first; the "pre-mortem" is standard practice
- **Medical triage** — Emergency physicians use named algorithms (START, SALT) to force structured decision-making under time pressure
- **Strategic planning** — Shell Oil's scenario planning generates multiple futures and forces executives to evaluate strategies against each
- **Chess opening preparation** — Grandmasters evaluate openings not by "liking" them but by analyzing their performance across specific positional parameters

---

### Master Script: Evidence Before Theory (Expanded)

#### Skill 7: `kimi-genesis-orch`
**What it does as a package:**
A dual-use meta-cognitive skill: it teaches how to think hard before acting, AND how to write prompts for other agents. The preflight is mandatory — the skill is **not loaded** until the agent has articulated what changed, what is needed, and what the smallest inspectable next step is.

**The cognitive strategy:**
- **Orientation as Non-Optional** — The first gate forces a one-sentence orienting statement before any action. This fights **action bias** by making "I don't know enough yet" an explicit, valid state. Most agents skip orientation because it feels like delay; this skill makes it the price of admission.
- **8-Slot Worker Constraint** — When writing prompts for subagents, the skill forces the designer into exactly 8 slots. This is **artificial scarcity as design tool** — constraints force clarity. An unlimited prompt becomes a vague prompt.
- **Grounding Over Abstraction** — The skill demands that every concept be grounded in a specific file, path, or command. Abstract thinking is not banned; it is required to pay a "grounding tax."

**Where else this appears:**
- **Military mission planning** — The "commander's intent" is a one-sentence orientation that must be understood before any tactical planning begins
- **Journalistic ledes** — A good news lead orients the reader in one sentence; everything else is detail
- **Therapeutic intake** — Good therapists refuse to problem-solve until the client has oriented them to the current emotional state
- **Pilot preflight checklists** — No takeoff until the pilot has explicitly confirmed orientation (altimeter, fuel, weather)

---

#### Skill 8: `web-research`
**What it does as a package:**
Exhaustive multi-phase research with an **EXPLORE→DRILL→EXPLORE MORE loop** that forces breadth before depth and actively mandates searching for **disconfirming evidence** before synthesis. It treats the first page of Google results as a trap, not a resource.

**The cognitive strategy:**
- **Breadth-First Epistemology** — The discovery phase requires 3-5 parallel search angles before any deep dive. This prevents **anchoring** on the first source found. The skill assumes the first source is probably wrong or incomplete.
- **Disconfirmation Mandate** — Before synthesis, the agent must explicitly search for evidence that contradicts the emerging hypothesis. This is Popperian falsification applied to web research.
- **Context7 Technical Grounding** — For technical topics, the skill requires documentation lookup before any opinion formation. This prevents the common pattern of forming a theory from blog posts and then seeking docs that confirm it.

**Where else this appears:**
- **Academic literature reviews** — Systematic reviews require explicit search for negative results; publication bias makes this mandatory
- **Due diligence** — Lawyers and accountants are trained to look for "red flags" before building a positive case
- **Intelligence analysis** — The "devil's advocate" role exists specifically to challenge the consensus interpretation
- **Clinical trials** — Phase I/II trials are designed to find failure modes before large-scale commitment

---

#### Skill 9: `forensics`
**What it does as a package:**
Post-mortem analysis of failed auto-mode runs that treats runtime artifacts as a **pristine archaeological record that must never be polluted**. It reconstructs symptom-to-cause chains with **mandatory citations** rather than speculative diagnosis. It reads; it does not re-run.

**The cognitive strategy:**
- **Archaeological Discipline** — The skill forbids modifying or re-running anything during investigation. The artifacts are treated as a crime scene: touch nothing, document everything. This preserves causal traceability that re-running would destroy.
- **Citation-Required Diagnosis** — Every claim about what went wrong must cite a specific log line, file, or timestamp. This eliminates the "I think it was probably..." pattern that dominates post-mortems.
- **Symptom-to-Cause Chain Building** — Rather than jumping to root cause, the skill builds a chain of evidence from observed symptom → proximate cause → root cause. Each link must be evidenced.

**Where else this appears:**
- **Forensic pathology** — Autopsies follow a strict protocol: external examination before internal, documentation before conclusion
- **Aircraft black box analysis** — NTSB investigators read the CVR and FDR without attempting to "reproduce" the crash
- **Digital forensics** — Law enforcement uses write-blockers to ensure evidence is read-only; any modification destroys chain of custody
- **Archaeological stratigraphy** — Excavation proceeds layer by layer; jumping to the bottom destroys the chronological record

---

#### Skill 10: `security-review`
**What it does as a package:**
Threat-model-driven security review using STRIDE that forces **systematic threat-model thinking across every attack surface before any remediation**. Its radical rule: **CODE BEFORE CHECKLISTS** — every finding must cite file:line. A threat model that doesn't read the code is theater.

**The cognitive strategy:**
- **Systematic Attack Surface Enumeration** — STRIDE (Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege) is a **cognitive scaffold** that prevents the reviewer from relying on intuition. Without a named framework, reviewers check what they remember to check.
- **Evidence-Before-Remediation** — The skill forbids proposing fixes before the threat model is complete. This prevents the common pattern of "fixing" the first vulnerability found while missing the architectural flaw that enables ten more.
- **File:Line Citation Requirement** — Every finding must be grounded in specific code. This eliminates hypothetical vulnerabilities ("this *could* be vulnerable to SQL injection") and forces concrete analysis ("line 42 concatenates user input directly into the query").

**Where else this appears:**
- **Building safety inspections** — Inspectors use checklists (electrical, structural, fire) systematically; skipping categories is malpractice
- **FDA drug trials** — Adverse events are tracked by specific patient, dose, and batch; vague reports are rejected
- **Financial auditing** — SOX compliance requires specific transaction citations; "the books look fine" is not a valid audit conclusion
- **Military after-action reviews** — Each tactical decision is traced to specific orders, timestamps, and communications

---

#### Skill 11: `orchestrator`
**What it does as a package:**
Multi-agent coordination with a **dual preflight system** and an 8-slot template for worker prompts. The orchestrator doesn't just dispatch work — it **manages the cognitive load of coordination**. It includes a consensus protocol and a fresh-spawn recovery rule for context exhaustion.

**The cognitive strategy:**
- **Coordination as Cognitive Load Management** — The skill recognizes that managing multiple agents is itself a complex task that requires its own scaffolding. The 8-slot template is not for the workers; it is for the orchestrator to maintain clarity about what each worker is doing.
- **Consensus Protocol** — Before any action is taken on subagent outputs, the orchestrator must verify that multiple perspectives agree. This prevents **confirmation bias** in evaluating subagent results (trusting the one that agrees with your prior view).
- **Fresh-Spawn Recovery** — When context is exhausted, the skill mandates spawning a fresh agent rather than continuing with degraded memory. This is the operational equivalent of "when tired, sleep" — a rule that prevents the quality collapse that comes from pushing through cognitive exhaustion.

**Where else this appears:**
- **Air traffic control** — Controllers manage multiple aircraft using strict slot-based protocols; deviation causes accidents
- **Surgical teams** — The WHO surgical checklist forces consensus ("time out") before incision; everyone must agree on the procedure
- **Film directing** — Directors manage multiple departments (camera, lighting, sound) through explicit delegation with check-backs
- **Emergency response** — Incident command systems use explicit role assignment and consensus before resource deployment

---

#### Skill 12: `research-summarization`
**What it does as a package:**
Atomic decomposition of research materials into **file-level extracts and concept-level synthesis** with 4D evidence quality assessment (Authority, Recency, Corroboration, Methodology). It produces structured intelligence with **traceable claims, confidence ratings, and explicit contradiction documentation**.

**The cognitive strategy:**
- **Atomic Claim Extraction** — Rather than summarizing in paragraphs, the skill breaks sources into discrete, addressable claims with IDs. This prevents **lost nuance** — the flattening of complex arguments into single-sentence summaries.
- **4D Evidence Quality** — Every claim is rated on four dimensions, not gut feeling. This forces the agent to evaluate sources explicitly rather than implicitly.
- **Contradiction Preservation** — Conflicting claims are documented, not resolved by omission. The skill produces a "contradictions" section that is often more valuable than the "agreements" section.

**Where else this appears:**
- **Systematic literature reviews** — Cochrane reviews require explicit quality assessment and contradiction tracking
- **Legal case briefs** — Good briefs document opposing arguments before dismantling them; hiding them is malpractice
- **Intelligence estimates** — National Intelligence Estimates include "alternative views" sections that document internal disagreements
- **Scientific meta-analyses** — Forest plots explicitly show studies that disagree with the overall trend

---

### Master Script: Separation of Phases (Expanded)

#### Skill 13: `spec-lock`
**What it does as a package:**
Locks intent before any work starts through an internal articulation loop (INGEST→RESEARCH→ARTICULATE→QUESTION) that surfaces contradictions, error modes, and hidden dependencies **before the user ever sees a question**. Nothing is written to disk until the user confirms.

**The cognitive strategy:**
- **Internal Drafting Before External Communication** — The skill forces the agent to do the hard thinking internally before asking the user anything. This prevents the common pattern of asking the user to do the agent's thinking for it.
- **Contradiction Surfacing** — The articulation phase explicitly hunts for internal contradictions in the proposed approach. If the agent cannot articulate a coherent plan, it has no right to ask the user for direction.
- **Zero-Commitment Exploration** — Nothing is written to disk during the spec-lock phase. This makes exploration costless — the agent can think freely without creating artifacts that create implicit commitment.

**Where else this appears:**
- **Architectural programming** — Architects produce multiple "parti" diagrams internally before presenting to clients
- **Therapeutic formulation** — Clinicians develop a case formulation internally before sharing it with the patient
- **Legal strategy memos** — Lawyers write internal memos evaluating multiple strategies before recommending one to the client
- **Product discovery** — Good PMs do customer research and synthesis before writing a single PRD

---

#### Skill 14: `grill-me`
**What it does as a package:**
A relentless sequential interview that **stress-tests a plan or design until every decision branch is resolved**. One question at a time, it walks the decision tree in dependency order, kills fuzzy language, and surfaces hidden assumptions before execution.

**The cognitive strategy:**
- **Dependency-Ordered Interrogation** — Questions are asked in the order of logical dependency, not ease of answer. You cannot answer "what database?" before "what throughput?" This forces the plan to be internally consistent.
- **Fuzzy Language Detection** — The skill treats words like "easy," "fast," "should work" as errors. It forces the speaker to replace them with specific, measurable claims.
- **Assumption Surfacing** — Every decision is traced to an underlying assumption. The goal is not to validate the plan but to make its assumptions visible so they can be evaluated.

**Where else this appears:**
- **Socratic method** — The original "grill-me" — relentless questioning until the student exposes the limits of their understanding
- **Cross-examination** — Trial lawyers ask one question at a time in dependency order to expose witness inconsistencies
- **Design critiques** — Architecture school critiques ("crits") involve faculty relentlessly questioning every design decision
- **Fighter pilot debriefs** — Top Gun debriefs use the "tone" method: no statements, only questions, until the pilot sees their own errors

---

#### Skill 15: `cognitive-gate`
**What it does as a package:**
A lightweight triple-gated preflight ritual (ORIENT→AUDIT→VERIFY) that forces orientation before action, scope bounding before expansion, and falsifiable verification before any completion claim. It is a **behavioral dead man's switch** for every turn.

**The cognitive strategy:**
- **Gate as Speed Bump** — Each gate is a deliberate friction point. The agent must write a sentence before proceeding. This tiny cost prevents the massive cost of proceeding without orientation.
- **Scope Bounding as Default** — The audit gate asks: "Is this ≤3 tasks / ≤5 files?" This makes scope creep an explicit opt-in rather than a default drift.
- **Falsifiable Verification** — The verify gate requires a specific, checkable fact. "It works" is banned; "`pytest` exits 0" is required. This makes verification a linguistic habit, not just a technical step.

**Where else this appears:**
- **Nuclear launch protocols** — Multiple explicit confirmations required; no single person can act alone
- **Surgical timeouts** — The WHO checklist forces a pause before incision to confirm patient, procedure, and site
- **Airline preflight** — Pilots run a checklist before every flight; skipping it is a firing offense
- **Code review gates** — CI/CD pipelines that block merge until tests pass are automated cognitive gates

---

#### Skill 16: `tdd`
**What it does as a package:**
Test-driven development with **red-green-refactor loops built around vertical slices**. The ritual strictly separates diagnosis (RED), implementation (GREEN), and cleanup (REFACTOR) into **distinct, non-overlapping mental states**. Refactoring while RED is forbidden.

**The cognitive strategy:**
- **State-Based Cognition** — Each phase has a named mental state. RED = open, exploratory, accepting of failure. GREEN = focused, tactical, minimal-change. REFACTOR = evaluative, aesthetic, risk-tolerant. Mixing them creates cognitive dissonance.
- **Falsification Before Construction** — The test is written first, making it a falsification device. The code exists to make the test pass; the test does not exist to validate the code. This inverts the natural "build then check" bias.
- **Vertical Slice Enforcement** — Tests must cover end-to-end behavior, not just units. This prevents the "everything passes but nothing works" pattern that unit-test-only approaches create.

**Where else this appears:**
- **Scientific experimentation** — Hypothesis (test) before experiment (code); results validate or falsify
- **Manufacturing quality gates** — Each station tests before passing to the next; defects are caught immediately
- **Medical diagnostics** — Order tests (RED) before treatment (GREEN); never treat while still diagnosing
- **Writing workshops** — Separate generating, editing, and polishing into distinct sessions

---

#### Skill 17: `plan`
**What it does as a package:**
Derives an optimized executable plan from a locked spec through a **mandatory internal Parts Inventory** (invisible thinking work) followed by a **Decision Digest** — 3-5 non-fakeable bullets naming chosen vs. rejected options with specific consequences.

**The cognitive strategy:**
- **Invisible Work Made Visible** — The Parts Inventory forces the agent to name every component, dependency, and constraint before proposing a plan. This prevents the "magic happens here" gap that dominates naive planning.
- **Decision Digest as Accountability** — The digest requires naming rejected options and why they were rejected. This prevents **anchoring** on the first viable plan and makes the decision process auditable.
- **Signature-Only Decomposition** — Plans are decomposed to the level of "signatures" (interfaces/contracts) rather than implementations. This keeps the plan stable while allowing implementation flexibility.

**Where else this appears:**
- **Construction estimating** — Contractors inventory every material and labor hour before bidding; missing one item means losing money
- **Film pre-production** — Line producers break scripts into "parts" (locations, cast, props) before scheduling
- **Military operational planning** — The Military Decision Making Process (MDMP) requires COA (Course of Action) development and comparison before commander's decision
- **Chemical synthesis planning** — Organic chemists use retrosynthetic analysis to break target molecules into purchasable precursors

---

#### Skill 18: `swarm-coding`
**What it does as a package:**
Coordinates swarm coding work for substantial software tasks with a **Dedicated Designer Gate** that forces a complete design artifact (contracts, boundaries, interfaces) before any implementation worker is launched. Main agent keeps architecture; workers get bounded contracts.

**The cognitive strategy:**
- **Design-Before-Implementation Gate** — The skill forbids writing implementation code until the design artifact is complete and approved. This prevents the common pattern of "I'll figure out the architecture as I code."
- **Isolation Model** — Workers operate in separate worktrees with explicit contracts. This prevents clobbering and forces interface definition. The physical isolation mirrors the logical isolation.
- **Bounded Delegation** — Workers receive contracts, not open-ended tasks. The contract specifies inputs, outputs, and invariants. This makes worker output verifiable without re-reading their entire implementation.

**Where else this appears:**
- **Construction subcontracting** — General contractors provide detailed specs (contracts) to subcontractors; deviation requires change orders
- **Film production** — Director provides storyboards (design) before cinematographer shoots; DP does not rewrite the script
- **Academic co-authorship** — Lead author defines structure; co-authors write specific sections with explicit deliverables
- **Surgical teams** — Lead surgeon defines approach; assistants perform bounded tasks within that approach

---

#### Skill 19: `code-optimizer`
**What it does as a package:**
Deep code optimization audit using **parallel specialist agents** with pattern-based anti-pattern detection via Grep/Glob BEFORE reading any source code. This prevents **anchoring bias** — accepting the existing implementation as reasonable because it is familiar.

**The cognitive strategy:**
- **Pattern-First Analysis** — The skill requires searching for anti-patterns (N+1 queries, string concatenation in loops, etc.) before reading the code contextually. This forces the reviewer to evaluate against objective patterns rather than subjective impression.
- **Parallel Specialist Agents** — Different agents evaluate different dimensions (performance, memory, concurrency). This prevents the single-reviewer blind spot where one expertise gap means one missed optimization.
- **Anti-Pattern as Baseline** — The code is assumed guilty until proven innocent. The default assumption is that inefficiencies exist; the burden of proof is on the code to demonstrate it is already optimal.

**Where else this appears:**
- **Manufacturing quality audits** — Inspectors use checklists and measurement tools before subjective evaluation
- **Code review bots** — Automated tools (linters, static analyzers) flag patterns before human reviewers assess architecture
- **Medical second opinions** — Specialists evaluate the same case from different expertise angles
- **Financial forensic accounting** — Auditors run pattern searches for fraud indicators before analyzing individual transactions

---

#### Skill 20: `planning-with-files`
**What it does as a package:**
Manus-style file-based planning that treats the **filesystem as Disk** (persistent, unlimited) and the **context window as RAM** (volatile, limited). Uses a 2-Action Rule, 3-Strike Error Protocol, and 5-Question Reboot Test. Auto-tracks progress via hooks.

**The cognitive strategy:**
- **Memory Hierarchy Exploitation** — The skill explicitly models the agent's memory as a two-tier system: fast but volatile (context) and slow but persistent (files). This prevents the "I forgot what we decided" pattern by offloading state to disk.
- **2-Action Rule** — After two actions, the agent must update the progress file. This prevents long sequences of unrecorded work that create unrecoverable state if context is lost.
- **3-Strike Error Protocol** — If the same error occurs three times, the agent must stop and re-read the plan rather than retrying. This prevents the "try harder" spiral that dominates stuck agents.

**Where else this appears:**
- **Pilot flight logs** — Every flight phase is logged; if interrupted, the pilot can resume from the log
- **Laboratory notebooks** — Scientists record procedures so experiments can be reproduced or resumed
- **Database transaction logs** — Write-ahead logging allows recovery from crashes by replaying the log
- **Checkpoint/restart in HPC** — Long simulations write periodic checkpoints so they can resume after failure

---

#### Skill 21: `handoff`
**What it does as a package:**
Prepares a clean cross-session handoff with a **structured state preservation ritual** that prevents fresh agents from re-deriving mental state. WRITE FOR A STRANGER. CURRENT STATE ONLY. Five distinct steps: identify → update summaries → write continue.md → sanity check → stop cleanly.

**The cognitive strategy:**
- **Stranger-Optimized Writing** — The handoff document is written for an agent with zero context. This forces the writer to include everything that would otherwise be assumed. It fights the **curse of knowledge** by making the writer's implicit knowledge explicit.
- **Current-State-Only Constraint** — The handoff includes only what is true now, not the history of how we got here. This prevents the "origin story" bloat that makes handoffs unreadable.
- **Sanity Check as Gate** — Before stopping, the agent must verify that the handoff is sufficient by checking if a stranger could resume. This is a **consumer-sovereignty test** applied to documentation.

**Where else this appears:**
- **Shift handoffs in nursing** — SBAR (Situation, Background, Assessment, Recommendation) forces current-state focus
- **Submarine watch turnover** — Incoming officers are briefed on current state only; history is in the log
- **Software runbooks** — Good runbooks assume the on-call engineer knows nothing about the service
- **Archaeological site reports** — Excavation reports are written for future researchers who did not participate

---

#### Skill 22: `api-design`
**What it does as a package:**
Designs or reviews HTTP/REST/GraphQL APIs by treating **current assumptions as perishable** and honoring protocol semantics (honest status codes, non-optional pagination) over implementation convenience. Deep module principle: complexity concentrated behind narrow boundaries.

**The cognitive strategy:**
- **Future-Caller Empathy** — The skill forces the designer to imagine callers who do not share the designer's context. This fights **curse of knowledge** — the assumption that what is obvious to the builder is obvious to the user.
- **Protocol Semantics Over Convenience** — Honest status codes and mandatory pagination are required even when they make implementation harder. The caller's mental model (REST semantics) is privileged over the implementer's convenience.
- **Perishable Assumption Tagging** — The skill requires tagging assumptions that may change ("this endpoint assumes OAuth2"). This makes the API's implicit context visible.

**Where else this appears:**
- **Library science** — Cataloging systems are designed for future searchers who don't know the cataloger's categories
- **Legal drafting** — Contracts are written for future judges who know nothing of the negotiation context
- **Urban planning** — Zoning codes are written for future developers who cannot read the planner's intent
- **Technical writing** — Procedures are written for users who have never seen the product before

---

#### Skill 23: `write-docs`
**What it does as a package:**
Collaborative document authoring workflow for proposals, technical specs, and long-form prose that must work for **fresh readers**. The **cold-read ritual** forces evaluation from a stranger's perspective before any document is considered complete.

**The cognitive strategy:**
- **Cold-Read Ritual** — Before declaring a document complete, the agent must read it as if encountering it for the first time. This is a **perspective inversion** that catches the curse of knowledge.
- **Progressive Disclosure** — Information is layered: summary first, detail available. This respects the reader's cognitive load rather than dumping everything at once.
- **Context-Transfer Testing** — The document is evaluated by whether a stranger can make decisions from it. If the reader must ask "what does this mean?" the document has failed.

**Where else this appears:**
- **Usability testing** — Products are tested with naive users who have never seen them before
- **Peer review** — Papers are reviewed by experts who did not participate in the research
- **Legal plain-language movements** — Laws rewritten so non-lawyers can understand them
- **Medical informed consent** — Forms are tested for readability with patients, not just lawyers

---

#### Skill 24: `observability`
**What it does as a package:**
Adds agent-first observability to code — structured logs, health endpoints, failure-state persistence. **"Log decisions, not activity"** — a forcing reframing that requires mapping failure modes BEFORE instrumenting. Explicitly for the benefit of **future-you at 3 AM**.

**The cognitive strategy:**
- **Decision-Centric Logging** — The skill forbids logging what happened ("function X called") and requires logging why decisions were made ("chose cache because TTL < 5s"). This transforms logs from activity traces into reasoning traces.
- **Failure-Mode Mapping Before Instrumentation** — You cannot add observability without first naming the failure modes you are trying to detect. This prevents the "log everything and hope" anti-pattern.
- **Future-You as Consumer** — The skill explicitly frames observability for the future agent who arrives with no memory. This is **consumer sovereignty applied to temporal displacement**.

**Where else this appears:**
- **Black box recorders** — Designed for investigators who know nothing of the flight context
- **Medical charts** — Written for the next shift, who knows nothing of the current patient's history
- **Scientific lab notebooks** — Written for future researchers who must reproduce the experiment
- **Captain's logs** — Written for future commanders who inherit the ship mid-mission

---

### Master Script: Anti-Pattern as Definition (Expanded)

#### Skill 25: `verify-before-complete`
**What it does as a package:**
Blocks completion claims until **verification evidence has been produced in the current message**. The evidence gate that kills the "it should work" bias. Evidence before claims, always — running verification must happen now, not earlier in the session.

**The cognitive strategy:**
- **Fresh Evidence Requirement** — Verification must be in the current message. Earlier session output does not count. This prevents the "I ran tests an hour ago" pattern where the agent claims completion based on stale evidence.
- **Falsifiable Output Standard** — "It works" is banned. Specific commands with specific outputs are required. This makes verification a linguistic discipline, not just a technical one.
- **Broken Claim Detection** — Any completion claim without fresh verification is automatically flagged as broken. This is a **behavioral dead man's switch** that prevents premature completion.

**Where else this appears:**
- **Quality control gates** — Products cannot ship without fresh inspection stamps
- **Drug batch testing** — Each batch is tested before release; previous batch results do not count
- **Financial reconciliation** — Accounts are balanced daily; yesterday's balance does not prove today's
- **Safety inspections** — Aircraft are inspected before every flight, not just after maintenance

---

#### Skill 26: `sidekick`
**What it does as a package:**
Prompt refinement specialist that transforms rough task descriptions into **professional-grade Bento-Box XML worker prompts**. Constraint-based architecture that separates data from instructions via explicit negative boundaries.

**The cognitive strategy:**
- **Constraint-Based Architecture** — The skill forces the prompt designer to define what the worker must NOT do as clearly as what it must do. This negative space definition prevents scope creep in subagent execution.
- **Data-Instruction Separation** — The Bento-Box XML format strictly separates the data context from the instructions. This prevents the "prompt injection" pattern where data is misinterpreted as commands.
- **Worker Sovereignty** — The prompt is designed for the worker's cognitive needs, not the designer's convenience. This is consumer sovereignty applied to prompt engineering.

**Where else this appears:**
- **Military orders** — Standard operating procedures separate mission context from tactical instructions
- **Legal briefs** — Facts and arguments are separated into distinct sections
- **Medical orders** — Diagnosis and treatment plan are separated to prevent misinterpretation
- **Software interfaces** — API contracts separate data schemas from behavioral specifications

---

#### Skill 27: `research-prompt-builder`
**What it does as a package:**
Builds analyst-grade autonomous research prompts for downstream workers with **structured skepticism** and checkpoint gates that force proof-of-work artifacts and adversarial review before advancing to the next research phase.

**The cognitive strategy:**
- **Proof-of-Work Gates** — Workers must produce specific artifacts (claim lists, source tables) before advancing. This prevents the "trust me, I researched it" pattern.
- **Adversarial Review Mandate** — Before synthesis, the worker must explicitly challenge its own findings. This is a self-contained Popperian falsification loop.
- **Checkpoint-Based Progression** — Research proceeds in phases with explicit checkpoints. This prevents the "stream of consciousness" research pattern that produces unfalsifiable conclusions.

**Where else this appears:**
- **PhD qualifying exams** — Students must demonstrate specific competencies before advancing to candidacy
- **Grant proposal stages** — NIH uses phased innovation grants with go/no-go decisions at each phase
- **Building inspections** — Each construction phase must pass inspection before the next begins
- **Software milestones** — Agile sprints require demoable increments before planning the next

---

#### Skill 28: `skill-index`
**What it does as a package:**
The **meta-cognitive lens through which all other skills are understood**. It teaches 7 diagnostic markers, 5 master cognitive scripts, and a 6-layer taxonomy to classify any skill by what it does to the agent's thinking. It is the skill that teaches you how to read skills.

**The cognitive strategy:**
- **Classification as Comprehension Gate** — The skill forces the agent to classify a skill before using it. Misclassification (treating a cognitive strategy as a workflow) produces **compliance theater** — following steps without the mind-state the steps were designed to induce.
- **Diagnostic Marker Scanning** — Rather than reading a skill linearly, the agent scans for 7 markers (questions as gates, cognitive failure modes, preflight rituals, etc.). This transforms skill reading from passive consumption into active diagnosis.
- **Master Script Recognition** — Every skill is mapped to one of five master scripts. Recognizing which script a skill is running reveals what bias it is trying to prevent.

**Where else this appears:**
- **Literary criticism** — Critics classify texts by genre before analyzing them; misclassification leads to misreading
- **Medical diagnosis** — Symptoms are classified by syndrome before treatment; treating a viral infection with antibiotics is misclassification
- **Scientific paradigm selection** — Kuhn's "Structure of Scientific Revolutions" — scientists classify problems by paradigm before solving them
- **Cognitive behavioral therapy** — Therapists classify thought patterns (catastrophizing, all-or-nothing) before applying interventions




---

### Master Script: Separation of Phases (Expanded — Continued)

#### Skill 29: `turn-discipline`
**What it does as a package:**
A turn-by-turn execution discipline that forces a **two-part oscillation**: Execute what was confirmed, then Think about what's next. Every turn has 5 thinking phases (RE-ORIENT → EXPLORE → MAP TRAJECTORY → ARTICULATE → WAIT) with **hard rules** preventing execution without exploration and presentation without articulation.

**The cognitive strategy:**
- **Two-Part Turn Structure** — Part A (Execute) and Part B (Think) are never mixed. Execution requires focus and decisiveness; thinking requires openness and suspension of judgment. Mixing them creates half-executed work or half-thought plans.
- **3-Turn Trajectory Mapping** — For every option, the agent must map what the user sees and decides in the next 3 turns. If you cannot map 3 turns ahead, the option is too vague to propose. This prevents the "build the API" anti-pattern — a goal masquerading as a plan.
- **Decision Gate** — The default is WAIT, not PROCEED. Silence is not consent. This is a **behavioral dead man's switch** that prevents the agent from deciding for the user.

**Where else this appears:**
- **Chess analysis sessions** — Strong players analyze multiple candidate moves before recommending one; they don't start calculating deeply before confirming the position
- **Medical grand rounds** — Residents present the full differential diagnosis before recommending treatment
- **Legal case conferences** — Associates present multiple strategies with pros/cons before partners decide
- **Design reviews** — Designers explore multiple approaches internally before presenting options to stakeholders
- **Military operations** — Each phase (reconnaissance, planning, execution) is separated by explicit decision points

---

#### Skill 30: `atomic-breakdown`
**What it does as a package:**
A meta-skill for decomposition that **classifies any input into 6 types** (System, Concept, Feature, Problem, Decision, Ambiguous) and applies the correct strategy from a routing table. It produces a **unified dependency graph** with inspectable parts, explicit relationships, and anti-pattern checks.

**The cognitive strategy:**
- **Classification Before Decomposition** — The skill refuses to decompose until it has classified the input type. This prevents applying the wrong decomposition frame to the wrong input type — the equivalent of treating a viral infection with antibiotics.
- **6-Type Routing Table** — Each input type has a complete strategy with its own vocabulary, anti-patterns, and output format. System decomposition uses atomicity tests; Concept breakdown uses progressive layering; Feature decomposition uses 3-layer topology; Problem diagnosis uses read-only evidence gathering; Decision evaluation uses weighted scoring; Ambiguous routing uses confidence thresholds.
- **Mixed Input Synthesis** — Real requests span multiple types. The skill decomposes each dimension separately, then synthesizes into a unified graph with one primary strategy and secondary constraints.

**Where else this appears:**
- **Medical triage** — Patients are classified (emergency, urgent, routine) before treatment is assigned
- **Library classification** — Books are cataloged by type before being shelved by subject
- **Chemical analysis** — Samples are identified before being broken down into constituent tests
- **Legal case routing** — Cases are classified (criminal, civil, administrative) before assignment to specialized courts
- **Software architecture** — C4 model separates system, container, component, and code levels

---

## Appendix A: Domain Workflow Skills with Cognitive Machinery

These two skills are classified as workflow/utility skills in the canonical `SKILLS_MAP.json` v3.0.0, but they contain cognitive-forcing mechanisms that make them worth noting alongside the cognitive strategy taxonomy.

### A1: `react-best-practices`
**What it does as a package:**
A comprehensive performance optimization guide for React/Next.js with **57 rules across 8 categories**, prioritized by impact (CRITICAL → LOW). Each rule has a bad/good code pair with explicit impact metrics. It is a **domain-specific anti-pattern catalog** that treats performance as a measurable property, not a vibe.

**The cognitive strategy:**
- **Impact-Prioritized Rule System** — Rules are sorted by impact level, not alphabetical order. This prevents the agent from optimizing low-impact items (SVG precision) while ignoring critical ones (waterfall elimination). The priority system is a **cognitive scaffold** that prevents misallocation of attention.
- **Bad/Good Code Pair Format** — Every rule shows incorrect code first, then correct code, with the specific difference highlighted. This is **anti-pattern as definition** applied to React: it is easier to agree that "awaiting sequentially" is wrong than to agree on the exact definition of "good async code."
- **Measurable Impact Claims** — Each rule includes specific metrics ("2-10× improvement", "200-800ms import cost"). This makes the skill **falsifiable** — a claim without a number is a vibe, not a rule.

**Where else this appears:**
- **Aviation checklists** — Procedures are prioritized by consequence severity; engine failure before cabin lighting
- **Medical treatment guidelines** — Interventions are ranked by evidence quality and impact; CPR before bandages
- **Financial risk frameworks** — Controls are prioritized by potential loss magnitude
- **Security hardening guides** — Vulnerabilities are ranked by CVSS score, not subjective severity

---

### A2: `sql-insight`
**What it does as a package:**
A SQL query assistant with **13 optimization rules**, EXPLAIN plan interpretation, and schema extraction. It treats SQL performance as a **diagnostic discipline** — gather evidence (schema, EXPLAIN output) before forming hypotheses (optimization suggestions).

**The cognitive strategy:**
- **Rule-Based Anti-Pattern Detection** — The `optimize` command detects 13 specific anti-patterns (SELECT *, leading wildcard LIKE, scalar subqueries, etc.) without needing a database connection. This is **pattern-first analysis** — evaluate against objective rules before subjective impression.
- **EXPLAIN Interpretation as Evidence** — The skill runs EXPLAIN and interprets the plan, identifying full table scans, missing indexes, and disk sorts. This is **evidence before theory** applied to query optimization: the plan reveals what the database actually does, not what the query looks like it does.
- **Safety-First Architecture** — Read-only connections, SQL whitelisting, dangerous keyword blocking, and multi-statement rejection. This is **phase separation** — the diagnostic tool cannot accidentally modify data.

**Where else this appears:**
- **Medical diagnostics** — Checklists of symptoms before differential diagnosis; lab tests before treatment
- **Financial auditing** — Automated pattern detection for fraud indicators before human review
- **Code review bots** — Linters and static analyzers flag patterns before human reviewers assess architecture
- **Building inspections** — Checklists (electrical, structural, fire) before occupancy approval

---

---
## Part 2: The Meta-Frameworks — Five Master Scripts (Expanded)

When viewed from altitude, all thirty cognitive skills are running the same five master cognitive scripts. These are not forced connections; they are the recurrent patterns that make the skills coherent.

---

### Master Script 1: Diverge → Converge

**The pattern:** Generate a wide, diverse field of options first; only then evaluate and select. The value is in the *contrast* between alternatives, not in any single alternative.

**Where it appears across all thirty cognitive skills:**
- `design-an-interface`: Generate 3+ radically different designs, then compare
- `prompt-improver`: Research broadly across codebase and docs, then ask focused questions
- `decompose-into-slices`: Explore the full milestone scope, then draft multiple slice arrangements before settling
- `deep-research-swarm`: Deploy parallel sub-agents across dimensions, then triangulate
- `scientific-problem-selection`: Generate multiple research directions via intuition pumps, then evaluate
- `plan`: Internal Parts Inventory generates multiple component arrangements before Decision Digest
- `code-optimizer`: Parallel specialist agents evaluate different optimization dimensions before synthesis

**Natural examples (not forced):**
- **Brainstorming protocols** — The rule that you must generate 20+ ideas before evaluating any (IDEO methodology)
- **Evolution** — Nature doesn't design one organism; it generates variation and selects
- **Creative writing** — Authors often write three different endings before choosing one
- **Judicial reasoning** — Good judges consider multiple interpretations of a statute before settling on one
- **Chess** — Strong players consider multiple candidate moves (divergence) before calculating deeply (convergence)
- **Venture capital** — Portfolio theory: invest in multiple uncorrelated bets rather than one "sure thing"
- **Pharmaceutical discovery** — High-throughput screening tests thousands of compounds before lead optimization

**Why it works:** The first solution that comes to mind is anchored to the most accessible mental model. Divergence breaks that anchor by forcing the problem into different conceptual spaces. The comparison between spaces reveals trade-offs that no single space could expose.

---

### Master Script 2: Evidence Before Theory

**The pattern:** Gather data before forming hypotheses. Let the structure of the problem emerge from observation rather than imposing a pre-existing framework.

**Where it appears across all thirty cognitive skills:**
- `debug-like-expert`: Gather evidence, map the system, then form hypotheses
- `prompt-improver`: Research codebase and history before generating questions
- `decompose-into-slices`: Explore codebase modules before proposing slices
- `kimi-genesis-orch`: Orientation and grounding before any prompt generation
- `web-research`: Discovery phase before deep dive; disconfirming evidence before synthesis
- `forensics`: Read artifacts before forming diagnosis; citation-required claims
- `security-review`: Read code before threat modeling; file:line citations
- `orchestrator`: Research worker requirements before dispatching
- `research-summarization`: Atomic claim extraction before thematic synthesis
- `atomic-breakdown`: Orient and classify before decomposing

**Natural examples (not forced):**
- **Medical diagnosis** — Doctors order tests before diagnosing; diagnosing before testing is malpractice
- **Archaeology** — Excavation precedes interpretation; you don't decide what a site means before you dig
- **Journalism** — "Get the facts first. You can distort them later." (Mark Twain, attributed)
- **Detective work** — Sherlock Holmes's method: observe everything, then deduce; never deduce then observe selectively
- **Data science** — Exploratory data analysis (EDA) before modeling; modeling before EDA leads to overfitting
- **Astronomy** — Tycho Brahe gathered decades of observational data before Kepler derived laws from it
- **Ethnography** — Anthropologists conduct fieldwork for months before forming cultural theories

**Why it works:** Human cognition is **theory-laden** — we see what we expect to see. Gathering evidence first creates a **friction** that slows down the rush to judgment. It also surfaces **anomalies** — data that doesn't fit your implicit theory — which are often where the real insight lives.

---

### Master Script 3: Separation of Phases

**The pattern:** Strictly separate understanding from acting, planning from executing, or diagnosing from fixing. Never let one phase pollute the other.

**Where it appears across all thirty cognitive skills:**
- `debug-like-expert`: Read-only diagnosis; no code changes during investigation
- `decompose-into-slices`: Draft slices, quiz user, get approval, *then* write the roadmap
- `spec-lock`: Internal articulation before external communication; nothing written to disk until confirmed
- `grill-me`: Interrogation before execution; decision tree resolution before building
- `cognitive-gate`: ORIENT→AUDIT→VERIFY as mandatory sequence before any action
- `tdd`: RED→GREEN→REFACTOR as distinct, non-overlapping mental states
- `plan`: Parts Inventory before Decision Digest before execution
- `swarm-coding`: Design artifact before implementation workers
- `planning-with-files`: 2-Action Rule forces periodic state saves
- `handoff`: State preservation before stopping; sanity check before completion
- `turn-discipline`: Execute approved → explore next → present options as distinct phases
- `forensics`: Read-only artifact analysis; no re-running during investigation

**Natural examples (not forced):**
- **The scientific method** — Observation → Hypothesis → Experiment → Conclusion are distinct phases; you don't change your hypothesis mid-experiment to fit the data
- **Court trials** — Discovery phase, then trial phase; new evidence introduced during trial is heavily restricted
- **Surgery** — Diagnosis by one team, operation by another; the surgeon who diagnosed rarely operates (conflict of interest)
- **Writing** — First draft (generating) and editing (evaluating) are separated; trying to do both simultaneously produces writer's block
- **Manufacturing** — Design and production are separate departments; the same person rarely does both
- **Military operations** — Intelligence gathering, planning, and execution are separated by organizational boundaries
- **Psychotherapy** — Assessment phase and treatment phase are distinct; treatment begins only after formulation

**Why it works:** Each phase has different cognitive requirements. Diagnosis requires **openness** and **suspension of judgment**; fixing requires **decisiveness** and **commitment**. Mixing them creates **action bias** (fixing before understanding) or **analysis paralysis** (never committing because understanding feels incomplete). Phase separation also preserves **causal traceability** — you can look back and see what you knew when you decided.

---

### Master Script 4: Consumer / Caller Sovereignty

**The pattern:** Evaluate work from the consumer's perspective, not the producer's. The difficulty of production is irrelevant to the quality of the product.

**Where it appears across all thirty cognitive skills:**
- `design-an-interface`: "Do not estimate effort. Rank by what the caller experiences."
- `decompose-into-slices`: Demoability is the metric — what can an external observer see?
- `api-design`: Future-caller empathy; protocol semantics over implementation convenience
- `write-docs`: Cold-read ritual; evaluation by stranger comprehension
- `observability**: Future-you at 3 AM as the consumer of logs
- `handoff`: WRITE FOR A STRANGER; current state only
- `sidekick`: Worker sovereignty; prompts designed for worker's cognitive needs
- `research-summarization`: Output evaluated by whether downstream skills can consume it

**Natural examples (not forced):**
- **User-centered design** — Don Norman's "The Design of Everyday Things": objects should be evaluated by how well users understand them, not by how clever the designer was
- **Restaurant reviews** — A critic doesn't rate the dish by how hard it was to cook; they rate the experience of eating it
- **Teaching** — A lesson is good not if the teacher worked hard on it, but if the student learned from it
- **Music production** — A song is judged by the listener's experience, not the musician's technical difficulty
- **Product management** — "The customer doesn't care about your roadmap. They care about their problem."
- **Book editing** — Editors evaluate manuscripts by reader experience, not writer effort
- **City planning** — Walkability scores measure pedestrian experience, not engineering complexity

**Why it works:** Producers naturally suffer from **implementation bias** — they value what was hard to build because they *felt* the effort. Consumers don't share that experience. The skill corrects for this by making the consumer's frame of reference mandatory. This also prevents **premature optimization** of the wrong thing — optimizing for ease of production rather than quality of consumption.

---

### Master Script 5: Anti-Pattern as Definition

**The pattern:** Define what something *is* by exhaustively defining what it is *not*. The negative space is clearer and more concrete than the positive description.

**Where it appears across all thirty cognitive skills:**
- `design-an-interface`: "Three-variants-of-the-same-idea: kill and re-spawn"
- `decompose-into-slices`: "Horizontal slices. Research-only slices. Foundation slices with no demo."
- `debug-like-expert`: "No drive-by fixes. No solutions without evidence."
- `verify-before-complete`: "It works" is banned; specific commands with specific outputs are required
- `cognitive-gate`: Scope creep is the default; bounded scope is the explicit choice
- `tdd`: Refactoring while RED is forbidden; mixing phases is defined as error
- `code-optimizer`: Code is assumed guilty until proven innocent; anti-patterns are the baseline
- `sidekick`: Explicit negative boundaries define what workers must NOT do
- `research-prompt-builder`: Proof-of-work gates define what constitutes insufficient research
- `skill-index`: Misclassification (workflow vs. cognitive) is defined by what it produces, not what it contains

**Natural examples (not forced):**
- **Theology** — Apophatic theology ("via negativa"): God is defined by what God is not, because positive descriptions are inadequate
- **Law** — Much of contract law defines valid contracts by listing what makes them void (duress, fraud, incapacity)
- **Security** — "Principle of least privilege" — define access by what is forbidden, not by what is allowed
- **Art** — The sculptor who says "I just remove everything that isn't the statue"
- **Music** — John Cage's 4'33" — the piece is defined by the absence of played notes
- **Diet** — Many dietary rules are negative ("don't eat X") rather than positive ("eat exactly Y") because negatives are easier to verify and enforce
- **Mathematics** — Proof by contradiction defines truth by the impossibility of falsehood
- **Safety engineering** — Fault tree analysis defines safety by enumerating failure modes

**Why it works:** Positive definitions tend toward **vagueness** because they must encompass all valid instances. Negative definitions are **concrete** because each anti-pattern is a specific, observable failure mode. It is easier to agree that "all schemas in one slice" is wrong than to agree on the exact definition of a "good slice." Anti-patterns also serve as **cognitive shortcuts** — they are faster to recognize and reject than to evaluate positively.

---
## Part 3: The Hidden Ideology — Epistemic Humility Made Procedural (Expanded)

At the deepest level, all thirty cognitive skills share a single underlying ideology: **the operator (human or AI) is assumed to be overconfident, biased, and hasty, and the skill builds guardrails against those defaults.**

This is not pessimism about human capability. It is **realism about cognitive architecture**. Every skill contains mechanisms that assume the following biases will activate unless countered:

| Bias | Skill Countermeasures |
|---|---|
| **Anchoring** (first idea dominates) | `design-an-interface`: Force 3+ radically different designs. `deep-research-swarm`: Parallel epistemic probing. `scientific-problem-selection`: Named intuition pumps. `spec-lock`: Internal drafting before commitment. `cognitive-gate`: Orientation before action. `orchestrator`: Consensus protocol. `code-optimizer`: Pattern-first analysis. `atomic-breakdown`: Classification before decomposition. |
| **Confirmation bias** (seeking confirming evidence) | `debug-like-expert`: Treat your own code as guilty until proven innocent. `web-research`: Disconfirmation mandate. `security-review`: STRIDE systematic enumeration. `forensics`: Read-only archaeological discipline. `orchestrator`: Fresh-spawn recovery prevents context-anchored confirmation. `research-summarization`: Contradiction preservation. `tdd`: Test as falsification device. `grill-me`: Dependency-ordered interrogation surfaces inconsistencies. |
| **Action bias** (doing something rather than sitting with uncertainty) | `debug-like-expert`: Read-only diagnosis phase. `cognitive-gate`: Mandatory orientation gate. `tdd`: RED phase forces sitting with failing tests. `spec-lock`: Zero-commitment exploration. `swarm-coding`: Design-before-implementation gate. `planning-with-files`: 3-Strike Error Protocol forces pause. `turn-discipline`: Explore before presenting. `forensics`: No re-running during investigation. |
| **Curse of knowledge** (assuming others share your mental model) | `api-design`: Future-caller empathy. `write-docs`: Cold-read ritual. `handoff`: WRITE FOR A STRANGER. `observability`: Future-you at 3 AM. `debug-like-expert`: Treat familiar code with more skepticism. `decompose-into-slices`: Demoability as metric. `sidekick`: Worker sovereignty. |
| **Implementation bias** (valuing what was hard to build) | `design-an-interface`: Forbid effort-based ranking. `decompose-into-slices`: Caller-sovereign evaluation. `api-design`: Protocol semantics over convenience. `write-docs`: Evaluation by reader experience. `research-summarization`: Output evaluated by downstream consumability. `atomic-breakdown`: Classification before decomposition prevents tool-first bias. `turn-discipline`: Articulation as filter. |
| **Premature convergence** (settling too early) | `prompt-improver`: Research before questions. `web-research`: Breadth-first epistemology. `design-an-interface`: Divergence before selection. `deep-research-swarm`: Contradiction as signal. `scientific-problem-selection`: Pre-mortem analysis. `spec-lock`: Internal articulation before external communication. `orchestrator`: Consensus protocol. `research-prompt-builder`: Checkpoint-based progression. `research-summarization`: Confidence-weighted synthesis. |
| **Invisible progress illusion** (feeling productive without observable output) | `verify-before-complete`: Fresh evidence requirement. `decompose-into-slices`: Demo line requirement. `tdd`: RED phase makes invisible progress visible as failure. `observability**: Decision-centric logging makes reasoning visible. `planning-with-files`: 2-Action Rule forces progress recording. `handoff`: Sanity check as gate. `code-optimizer`: Anti-pattern detection makes inefficiency visible. |

This is the **high-reliability organization** mindset applied to individual cognition. Just as airlines and nuclear plants build procedures that assume operators will make errors, these skills build procedures that assume the thinker will be biased. The skill doesn't trust the thinker; it **orchestrates** the thinker.

---
## Part 4: The Layer Taxonomy — Six Cognitive Layers

Not all cognitive strategies are the same type of cognitive strategy. When you classify a skill, map it to one of these layers. The question is: *Which layer is the load-bearing one?* That determines how you apply it.

| Layer | Purpose | Skills | How to Identify |
|---|---|---|---|
| **Meta-Cognitive** | How you think before you act | `kimi-genesis-orch`, `design-an-interface`, `debug-like-expert`, `prompt-improver`, `spec-lock`, `grill-me`, `sidekick`, `web-research`, `write-docs`, `skill-index`, `orchestrator`, `code-optimizer`, `plan`, `research-prompt-builder`, `atomic-breakdown`, `research-summarization`, `turn-discipline` | Has preflight, forcing questions, strategy catalog. Teaches *thinking moves*. |
| **Forcing Function** | Gates or rituals that prevent drift | `cognitive-gate`, `verify-before-complete`, `tdd`, `observability`, `turn-discipline` | Behavioral "dead man's switches." Has a named ritual (e.g., "Red-Green-Refactor"). |
| **State & Memory** | Persistent thinking across sessions | `decompose-into-slices`, `deep-research-swarm`, `forensics`, `planning-with-files`, `handoff` | Treats filesystem as disk, context window as RAM. Uses artifacts to survive truncation. |
| **Orchestration** | Multi-agent complexity management | `orchestrator`, `swarm-coding`, `security-review`, `api-design`, `code-optimizer` | Defines isolation models, coordination specs, or "how to think about multiple agents." |
| **Domain Specialist** | Deep expertise in a specific domain | `scientific-problem-selection`, `plan`, `research-prompt-builder` | Has named anti-patterns, caller-sovereign evaluation, or domain-specific forcing mechanisms. |
| **Workflow / Utility** | Direct execution with clear steps | *(101 workflow skills in SKILLS_MAP.json)* | Tool references, sequential steps, checkable output. Usually `type: standard` or no type. |

**Key insight:** A single skill can span multiple layers. `decompose-into-slices` is primarily State & Memory (dependency graph as persistent thinking) but also contains Meta-Cognitive elements (tracer bullet philosophy). `orchestrator` is both Meta-Cognitive (8-slot template) and Orchestration (consensus protocol). The question is: *Which layer is the load-bearing one?* That determines how you apply it.

---
## Part 5: The Atomic Strategies Catalog — 36 Reusable Cognitive Moves

Between the five master scripts and the thirty cognitive skills lies a middle layer: **atomic strategies**. A master script is "Diverge→Converge." A strategy is "spawn parallel Architect (FOR) and Critic (AGAINST) with confidence scoring." A skill is the full `adversarial` workflow that orchestrates that strategy into a complete cognitive process.

**Why this matters:** Strategies are reusable cognitive moves that appear across multiple skills. They are too specific to be master scripts, too reusable to be locked inside single skills.

| # | Strategy | Master Script | Found In | What It Prevents |
|---|---|---|---|---|
| 1 | **Preflight/Cold-Read Ritual** | Evidence Before Theory | `kimi-genesis-orch`, `debug-like-expert`, `prompt-improver`, `spec-lock`, `cognitive-gate`, `orchestrator`, `plan`, `turn-discipline` | Jumping in without orientation |
| 2 | **Forcing Questions** | Separation of Phases | `kimi-genesis-orch`, `spec-lock`, `grill-me`, `orchestrator`, `cognitive-gate`, `atomic-breakdown` | Proceeding without articulating assumptions |
| 3 | **Audit Checks** | Separation of Phases | `kimi-genesis-orch`, `orchestrator`, `cognitive-gate`, `turn-discipline` | Blindly trusting readiness |
| 4 | **Read-Only Diagnosis Phase** | Separation of Phases | `debug-like-expert`, `forensics`, `tdd` (RED) | Fixing before understanding |
| 5 | **Phase Separation Gates** | Separation of Phases | `tdd`, `spec-lock`, `plan`, `debug-like-expert`, `cognitive-gate`, `swarm-coding`, `decompose-into-slices`, `handoff`, `planning-with-files`, `turn-discipline` | Phase pollution |
| 6 | **Checkpoint-Rollback Pattern** | Separation of Phases | `safe-experiment`, `planning-with-files` | Irreversible mistakes |
| 7 | **3-Level Validation** | Separation of Phases | `safe-experiment` | Insufficient validation |
| 8 | **Discovery Checkpoint Gate** | Separation of Phases | `research-synthesis` | Premature deep dive |
| 9 | **Divergent Design Generation** | Diverge→Converge | `design-an-interface` | Anchoring on first idea |
| 10 | **Parallel Multi-Angle Exploration** | Diverge→Converge | `deep-research-swarm`, `fuzzy-routing` | Single-perspective bias |
| 11 | **Adversarial FOR/AGAINST Synthesis** | Diverge→Converge | `adversarial` (flow) | Confirmation bias in evaluation |
| 12 | **Decision Digest with Rejected Options** | Diverge→Converge | `plan` | Hidden trade-offs |
| 13 | **Epistemic Triangulation** | Evidence Before Theory | `deep-research-swarm`, `web-research`, `research-summarization` | Echo chamber |
| 14 | **Fuzzy Routing with Confidence Thresholds** | Evidence Before Theory | `fuzzy-routing` (flow) | Overconfidence in classification |
| 15 | **Confidence Scoring (0.0-1.0)** | Evidence Before Theory | `adversarial` (flow), `research-summarization` (flow) | Unstated uncertainty |
| 16 | **Evidence Quality Assessment (4D)** | Evidence Before Theory | `research-summarization` (flow) | Cherry-picking |
| 17 | **Atomic Claim Extraction with IDs** | Evidence Before Theory | `research-summarization` (flow) | Lost nuance in summarization |
| 18 | **File-Level Triage (5-class)** | Evidence Before Theory | `research-summarization` (flow) | Reading everything equally |
| 19 | **Concept Clustering (cross-file)** | Evidence Before Theory | `research-summarization` (flow) | Source-siloed thinking |
| 20 | **Cross-Reference Analysis Table** | Evidence Before Theory | `adversarial` (flow) | Superficial synthesis |
| 21 | **Contradiction Resolution** | Evidence Before Theory | `research-summarization` (flow), `deep-research-swarm` | Ignoring contradictions |
| 22 | **Caller-Sovereign Evaluation** | Consumer Sovereignty | `design-an-interface`, `api-design`, `write-docs`, `decompose-into-slices` | Implementation bias |
| 23 | **Cold-Read Ritual** | Consumer Sovereignty | `write-docs`, `handoff` | Curse of knowledge |
| 24 | **Vertical Tracer Bullets** | Consumer Sovereignty | `decompose-into-slices` | Layer-cake decomposition |
| 25 | **Progressive Layering with Analogies** | Consumer Sovereignty | `atomic-breakdown` (flow) | Knowledge gap |
| 26 | **Analogy-Driven Explanation** | Consumer Sovereignty | `atomic-breakdown` (flow) | Over-jargon |
| 27 | **Weighted Multi-Criteria Scoring** | Anti-Pattern Definition | `trade-off-analysis` (flow) | Hidden preference bias |
| 28 | **Anti-Pattern Detection** | Anti-Pattern Definition | `verify-before-complete`, `sidekick`, `code-optimizer`, `observability`, `research-prompt-builder` | Accepting bad as normal |
| 29 | **Atomic Decomposition with Emergent Properties** | Anti-Pattern Definition | `atomic-decomposition` (flow) | Superficial understanding |
| 30 | **Heavy Data Density Rule** | Anti-Pattern Definition | `feature-decomposition` (flow) | Thin decomposition |
| 31 | **Topological Relationship Mapping** | Separation of Phases | `atomic-decomposition` (flow), `decompose-into-slices` | Flat task lists |
| 32 | **Feature Decomposition (3-Layer Topology)** | Separation of Phases | `feature-decomposition` (flow) | Missing dependencies |
| 33 | **8-Slot Worker Template** | Separation of Phases | `orchestrator` | Vague worker prompts |
| 34 | **Consensus Protocol** | Separation of Phases | `orchestrator` | Premature action without consensus |
| 35 | **Recovery Rule (Fresh-Spawn)** | Separation of Phases | `orchestrator` | Context exhaustion |
| 36 | **Design-Before-Implementation Gate** | Separation of Phases | `swarm-coding` | Design drift |

---
## Conclusion

These thirty cognitive skills are not merely "how to design an API" or "how to debug." They are **cognitive prosthetics** — externalized thinking structures that compensate for known weaknesses in human reasoning. When stripped to their essence, they reveal a coherent philosophy:

1. **Generate broadly before evaluating narrowly** (Diverge → Converge)
2. **Observe before theorizing** (Evidence Before Theory)
3. **Separate understanding from action** (Phase Separation)
4. **Judge from the consumer's seat** (Consumer Sovereignty)
5. **Define by what you refuse** (Anti-Pattern as Definition)

These are not software engineering techniques. They are **thinking techniques** that happen to be applied to software. They would be equally valid in architecture, medicine, investigative journalism, scientific research, or any domain where complexity outpaces intuition.

The complete taxonomy — 5 master scripts, 6 layers, 36 atomic strategies, and 30 cognitive skills — provides a navigable map of the meta-cognitive space. Use it to classify skills, to understand what a skill is trying to do to your thinking, and to compose new cognitive workflows from reusable atomic strategies.

---

*Expanded report generated from SKILLS_MAP.json v3.0.0 authority. 30 cognitive skills decomposed. 5 master scripts. 6 layers. 36 atomic strategies.*

---

*See also *Expansive Territory Mapping - Cognitive Strategies for Agentic AI* for related synthesis.*
