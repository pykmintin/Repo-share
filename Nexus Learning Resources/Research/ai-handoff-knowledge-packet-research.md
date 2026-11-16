> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# AI-to-AI Handoff: What Actually Works

**Purpose.** One document answering three questions: **what goes in a handoff packet,
what prompt makes an AI produce it, and how to tell whether it worked.** Built from three
sources that each proposed a *different* answer — a research brief, a research report,
and an export summary. Where they disagreed, this document reconciles them and shows its
work. **Part II** is the full report verbatim; **Part III** is what the brief knew that
the report didn't; the 238 sources and the raw export are at the end.

---

## 1. The answer

A handoff that works is **recipient-oriented, schema-constrained, provenance-preserving,
and audited**. Not a summary. Three findings carry the weight:

| Finding | Evidence | What it means for you |
|---|---|---|
| **Handoff Debt** | 2,172 takeovers | Context cuts successor effort **20–63%**, but solved-rate gains are format-dependent and sometimes insignificant. **Format is the variable** — how you write it beats how much you write. Raw traces are most complete but noisiest; structured notes are compact but can omit critical details. |
| **Constraint Weakening** | 1,296 episodes | Normal compression deactivates **100%** of blockers; preserving all four state fields → **0%**. A summary keeps a constraint's *topic* and loses its *binding force*. |
| **Handoff Hallucinations** | 3 boundary failure types | **Intrinsic** (sender error), **extrinsic** (transformation error), **context-collapse** (stripped uncertainty). Type III is the killer: every sentence true, the aggregate overconfident, because uncertainty was stripped. |

**The one instruction that matters:** do *not* summarize the conversation. Construct a
minimum-sufficient state transfer for an agent that has never seen it. Everything below
is that instruction made concrete.

No single established "optimal" protocol exists yet. The schema and prompt here are the
best-supported synthesis, graded for evidence in §7.

---

## 2. The packet schema

The three sources disagreed. Reconciliation, field by field:

| Field | Report (12) | Export (10) | Brief (9 classes) | Decision |
|---|:--:|:--:|:--:|---|
| Objective · Current State | ✓ | ✓ | ✓ | **Keep** — unanimous |
| Verified Facts | ✓ | — | ✓ | **Keep separate** from Evidence — 2/3; you need the claim *and* its pointer |
| Decisions | ✓ | ✓ | ✓ | **Keep** — with why, alternatives rejected, open/closed |
| Constraints | ✓ | ✓ | ✓ | **Keep + harden** — binding-force fields (below) |
| Technical State | ✓ | ✓ | ✓ | **Keep** — absorb Files/Locations (brief listed it separately) |
| Evidence / Provenance | ✓ | ✓ | ✓ | **Keep** — separate from Facts |
| Failed Approaches | ✓ | ✓ | ✓ | **Keep** — typed records, not prose |
| Open Questions | ✓ | ✓ | — | **Merge with Uncertainty** into one field (below) |
| Uncertainty | — | — | ✓ | **Absorbed** — but its sub-fields are mandatory |
| Next Action | ✓ | ✓ | — | **Keep** |
| Receiver Instructions | — | ✓ | ✓ | **Keep — the report dropped the most important field** |
| Agent guidance | — | — | ✓ | **Merged into Receiver Instructions** — same job |
| Suggested Skills | ✓ | — | — | **Keep** — free, useful for agent frameworks |
| Miscellaneous Context | ✓ | — | — | **Cut** — a junk drawer that invites fluff |

### The schema

```yaml
objective:            # original + current goal, and why it changed
current_state:        # done / remaining / position / next intended action

verified_facts:       # each: statement · confidence · evidence pointer
decisions:            # each: choice · why · alternatives rejected · open|closed
constraints:          # each: statement · mustBeResolvedBeforeAction · consequenceIfIgnored
technical_state:      # files, symbols, config, deps, commands, env assumptions
evidence:             # file:line, test output, command, URL — pointers only
failed_approaches:    # each: tried · exact failure · why · do-not-repeat

open_questions:       # hypotheses · unresolved questions
  uncertainty:        # assumptions · things needing verification
                      # what the sender believes but cannot verify
                      # contradictory evidence (handles that disagree)
                      # temporal: what was known, when

next_action:          # the single best next step, plus inspect-first ordering
receiver_instructions:
  inspect_first: []
  avoid: []
  high_value_uncertainty: []
  believed_not_verified: []
suggested_skills: []  # skills/tools the next session should call
```

Two deliberate choices worth knowing:

- **Constraints carry binding force.** Each constraint states what happens if it is
  ignored and whether it must be resolved before acting. This is the direct fix for
  Constraint Weakening — plain compression was shown to deactivate 100% of blockers.
- **Uncertainty is a first-class section, not a footnote.** Stripped uncertainty is the
  mechanism behind hallucination Type III. Contradictory evidence and "what was known
  when" live here too — the report never named either.

**Format:** Markdown or YAML bullets. Not narrative prose (invites fluff), not strict JSON
unless the receiver expects it — most models handle bullets reliably. Keep file paths
backquoted; keep facts and their pointers adjacent so a small packet stays recoverable:

```
Finding:    The API rejects X.
Evidence:   repo/file.py:183 · test output: … · source URL: …
Confidence: verified
Details:    [expandable/reference]
```

**Why no framework does this for you.** OpenAI Agents SDK, Swarm, LangGraph, AutoGen,
Semantic Kernel, CrewAI, Google A2A, MCP, AWS, and Kore.ai were all checked. Every one of
them transfers *control* or shared *runtime* state **inside its own ecosystem**. **None
produces a model-neutral, portable knowledge packet.** The packet has to be a document
you carry between systems — not a framework feature.

---

## 3. The prompt

Merged from all three sources — the report's paragraph, the brief's framing instruction,
and the export's 5-step process:

```
You are ending a session. Another AI — different model, zero prior context — will
continue this task. Do not summarize the conversation. Construct a minimum-sufficient
state transfer for an agent that has never seen it.

1. EXTRACT. Fill the schema in §2 from your working context.
2. ADOPT THE RECEIVER. Read your draft as that fresh agent. List every question you
   still cannot answer from it. Retrieve those answers from the original context.
3. ATTACH PROVENANCE. Every claim in Verified Facts gets file:line, command output, or
   URL — or it is downgraded to Uncertainty. Never leave an assumption in Verified Facts.
4. AUDIT. Every constraint carries binding force. Every failed approach is a typed
   record. Nothing settled is re-narrated — reference it by path or URL instead.
   Redact secrets. Remove any claim the original conversation does not support.
5. CUT. Minimum sufficient, ordered by what the receiver needs first. Keep the live
   thread (what's in flight, why, what's next); drop everything already in the artifacts.

Role: {coding | research | planning | debugging | general} — tailor emphasis, not schema.
A coding handoff leads with paths and error output; a research handoff leads with
citations and open hypotheses.

Write the result to handoff.md.
```

**Receiver simulation (step 2) is mandatory for non-trivial handoffs.** It is what
separates recipient-oriented distillation from summarization — the distinction the whole
research turns on. The 7-step version of this (extract → simulate → find gaps → retrieve
→ revise → audit → emit) is *plausible but unproven* as a complete process; the 5-step
above keeps its substance without claiming more than the evidence supports.

---

## 4. The audit

Run before handing over. Each line is checkable:

- [ ] Every **constraint** states its consequence if ignored and whether it blocks action
- [ ] Every **failed approach** is present as a typed record with its exact failure
- [ ] Every **fact** has provenance, or has been downgraded to Uncertainty
- [ ] No **assumption sits in Verified Facts**; no belief is stated as established
- [ ] **Uncertainty** retained — hypotheses, contradictions, and what-was-known-when intact
- [ ] **Decisions** carry rationale and rejected alternatives, not just outcomes
- [ ] Nothing **settled elsewhere** (specs, plans, commits, diffs) is re-narrated — referenced by path
- [ ] No **secrets**, credentials, or sensitive values survive
- [ ] No transcript fluff, no generic background the receiver already has
- [ ] **Next action** is a single concrete step, not a topic

## 5. The recipient test

Give a fresh AI **only** the packet. Ask:

> *"What do you need to know to continue this task correctly?"*

Score its answer against the original context. Missed a constraint, a failure, or an
uncertainty → the packet failed. Also useful: ask one question that is answerable only
from full context and see whether the packet suffices.

### Owner-observed case (2026-10-21): check receiver access before packaging

During a Claude handoff for overlapping Plugin Catalog, Overseer/VPS and browser plans,
an assistant **assumed** Claude lacked filesystem/repository access and generated **336
staging copies (~3.2 MB)** without first establishing what Claude could access. The
owner rejected the duplicate dump; those copies and the temporary collector were
removed. This is a dated workflow failure, **not evidence that Claude has access**
or a measured cross-agent benchmark.

**Lesson to preserve for future memory/context design:** first establish the receiver's
*actual* file, repository, connector and tool access; mark untested access **unknown**.
Provide a compact convergence map of decisions, conflicting plans, current Git/worktree
states and source locations. Retrieve relevant canonical evidence progressively; copy
only a justified, unavailable slice, never a parallel archive of files already held
in their authoritative homes. A candidate one-line memory is: *"Check receiving-agent
access before packaging; prefer a source-linked work map and on-demand reads over
bulk duplicate staging."* The memory is a reminder, **not** another project plan or
source-of-truth store.

**Test case:** a fresh receiving agent asked to reconcile parallel work should identify
which sources it can reach, separate committed changes from uncommitted state and
proposals, locate disagreements without guessing, and request or fetch only missing
evidence. Count unnecessary copied files and context tokens alongside successful
retrieval of the binding decisions; a zero-copy handoff that omits necessary evidence
also fails.

**Metrics.** The goal is not *fewer tokens* — it is **maximum useful task state per
token**. Candidates:

- **Downstream:** task-continuation success · downstream task success · **time to
  productive action** · **unnecessary re-investigations** · **model calls required after
  handoff**
- **Retention:** retained facts · retained constraints · retained decisions · retained
  evidence
- **Noise:** token count · redundant-token count · hallucinated-claim count ·
  missing-critical-fact count

Check these against existing evaluation methodologies; **if no standard exists, propose a
practical benchmark.**

## 6. Failure modes

Merged from all three sources, deduplicated:

- **Raw transcript dump** — the receiver re-reads fluff and burns tokens. Most common failure.
- **Type III hallucination** — no false sentence, an overconfident aggregate, because
  uncertainty was stripped. The most dangerous form.
- **Constraint weakening** — topic survives, binding force does not. Blocker silently deactivated.
- **Lost negatives** — failures omitted, so the receiver repeats them.
- **Belief presented as fact** — the receiver "will not re-check" (Pocock); a false premise
  derails everything after it.
- **Lost temporal and contradictory evidence** — the receiver can't tell what was known
  when, or that two handles disagree.
- **Silent information loss** — the classes summarization most often destroys: **subtle
  constraints, edge cases, provenance, exact technical details, and *why* a decision was
  made.** Each has to be carried explicitly or it does not survive compression.
- **Over-compression** — drop Open Questions or Failed Attempts and the receiver duplicates
  work. Brevity has a floor; find it with §5.
- **Junk-drawer sections** — "miscellaneous context" and generic background invite fluff.
- **Context leaks** — secrets and keys must be redacted.

## 7. What's established, and what isn't

Graded by the brief's own standard:

- **Well-supported:** context handoffs reduce successor effort 20–63% (2,172 takeovers);
  compression deactivates constraints (1,296 episodes); structured memory beats no memory
  (transfer continuity ≈ 0.9 vs ≈ 0.3); failed approaches must be typed records.
- **Plausible, not proven:** recipient-oriented framing over generic summarization;
  schema-constrained packets; receiver simulation as a mandatory step.
- **Adjacent evidence only:** Chain of Verification reduces hallucination, but has never
  been tested on handoff packets.
- **Open:** the brevity/completeness optimum; whether a truly model-neutral packet is
  realistic; adaptive schemas by role; whether the receiver can query back.

*Do not confuse "AI-generated summaries are useful" with evidence that any particular
handoff strategy is optimal.* The items above are separated deliberately.

---
---

# Part II — Full report (verbatim)



**Terminology & Context.**  We define an *AI handoff* as the process where one AI agent transfers the necessary state of a task to another disconnected AI. The goal is a **portable state packet** – a minimum-sufficient representation of the task's status that lets a fresh agent continue seamlessly. Unlike generic summarization, this packet should be structured explicitly to convey *task state* (objectives, progress, next steps), *facts* and knowledge acquired, *decisions made*, *constraints*, *failures attempted*, *open questions*, and any *technical/environmental context*.

**Existing Tools & Projects.**  Several community tools illustrate handoff strategies:

- **AIHero `/handoff` skill** (by Matt Pocock) – A prompt/skill for Claude/Codex agents that "compacts the conversation into a handoff document" for a fresh agent. It explicitly instructs: *"Write a handoff document summarising the current conversation so a fresh agent can continue the work. … Include a 'suggested skills' section naming which skills the next agent should call. Do not duplicate content already captured in other artifacts (specs, plans, ADRs, issues, commits, diffs); reference them by path or URL instead. Redact any sensitive information…"*. Pocock emphasizes that the handoff should carry **"the live thread (what's in flight, why, and what's next)"** and suggested next skills, while *omitting* any settled details already in source documents. This skill highlights key principles: copy no redundant info (use links instead), preserve decisions and intent, and hint next actions (e.g. "[continue grilling session]" if it was a design discussion).

- **Edo Tensei (Pain Labs)** – A VS Code extension that **extracts full session logs** from supported AI coding tools and generates a "ready-to-paste handoff prompt". It supports two modes: *Path Mode* (only file paths plus a short guide) and *Full-Text Mode* (entire conversation text). Notably, Edo Tensei provides an **agent skill template** guiding the receiving AI. The skill is a *structured SOP* telling the next agent how to "locate likely session files, read only the recent relevant portion, stop when confidence is low, and return a clean handoff summary". In other words, it delegates detailed parsing of raw logs to the new agent while ensuring it yields a concise summary. This demonstrates a hybrid approach: dump raw context, but structure the retrieval.

- **AI Context Bridge (thehimanshushukla)** – A CLI tool that continuously records AI-chat context (saving resumes on commits and checkouts) and pre-generates *"resume prompts"* for multiple LLM coding tools. Its design emphasizes capturing **"current task, branch, decisions, files changed, and next steps"** as core context. It ranks context by relevance so that *"session context always has priority and is never truncated"*. In practice, when a model hits a rate limit or session ends, the user can paste the appropriate resume-prompt file (e.g. `.ctx/resume-prompts/claude.md`) into the new agent, restoring much of the critical state. This illustrates an automated approach to context handoff: saving detailed logs and a distilled prompt (tailored to each model's budget) without manual summarization.

- **Model Context Protocol (MCP).**  Several of the above tools (AI Context Bridge, Edo Tensei) support MCP, an open standard for agents to share context over HTTP/webhooks. For example, Edo Tensei includes an MCP server enabling agents to *programmatically* discover and retrieve past sessions (and even install agent skills). This suggests an architecture where handoff packets could be exchanged via a service interface rather than just text prompts.

**Academic Research & Memory Models.**  The literature acknowledges that agent memory must be externalized for long tasks. Ravindran et al. (Microsoft 2026) propose **Portable Agent Memory**, a structured protocol for cross-agent memory transfer. They define a five-part schema *M = (Episodic, Semantic, Procedural, Working, Identity)*:

- **Episodic (E):** timestamped events/interactions (akin to conversation logs).
- **Semantic (S):** factual knowledge (triples with confidence).
- **Procedural (P):** learned skills or workflows.
- **Working (W):** current goals, subgoals, and pending actions (the "mental workspace").
- **Identity (I):** persona, preferences, policies.

This taxonomy suggests what kinds of information to capture: tasks and decisions (Working), facts and data gathered (Semantic), steps of planned workflows (Procedural), and user preferences or roles (Identity). In a pilot study, Portable Agent Memory achieved high *continuity* (cross-model handoff success) scores ~0.83–0.92, far above a no-memory baseline. In practice, they serialize memory in JSON (Merkle-DAG with provenance) so any agent can verify and load it. While full cryptographic schemes may be overkill for most, the emphasis on structured memory (rather than raw chat transcripts) is a strong precedent.

Another recent study (Omri et al., Stanford 2026) surveys *agent memory systems*, concluding that external memory (structured logs, databases, or summaries) is essential for sustained multi-step tasks. They note that simply dumping the entire conversation into one context leads to quadratic cost and "lost-in-the-middle" forgetting. This motivates *compression* of history into key facts. In particular, OpenAI's specifications and others recommend **structured summarization** over narrative. For example, GeoDocs (May 2026) advises triggering a summary when token usage grows large, and compressing history into a fixed schema: **decisions** made, **facts** established, **open questions** pending, **pending tool calls**, and **user preferences**. This schema aligns closely with our categories: it explicitly calls out decisions (what's settled), facts (verified info), open questions (uncertainties), and even tool-related state. GeoDocs finds that this structured "running summary" prevents context bloat while preserving the semantics the agent needs.

**Prompting & Distillation Techniques.**  Based on the above, the key to instructing an AI to produce a good handoff is to **frame the task as preparing the next agent for action**. The prompt should emphasize *utility*, not echoing the past dialogue. For instance, rather than saying *"Summarize the conversation"*, one might instruct:

> *"You are preparing another AI to continue this work. It has never seen this conversation. Extract only the information it needs to make the correct next decisions, without rehashing the investigative dialogue."*

This "recipient-oriented" framing forces the AI to adopt the perspective of the newcomer. Pocock's handoff skill does this implicitly by asking the agent to imagine the next session's purpose. One can also use an iterative approach: first have the agent **draft** a candidate summary, then **self-audit** it. For example, instruct the agent: *"Now review your draft and ensure each fact, decision, or claim is supported by the original conversation. Remove any fluff or unverified assumption."* This mirrors the Edo-Tensei guideline: "read the document before you hand it over, and downgrade anything you only assumed". In practice, a two-step prompt ("write packet" then "audit packet") can catch hallucinations and omissions.

Other tactics reported by practitioners include:

- **Simulate being the receiver:** *"Imagine you are the next agent starting fresh on this task. What do you need to know? Summarize accordingly."* (This forces selectivity in what to include.)
- **Schema-based prompting:** Provide section headers or JSON fields to fill. For example: *"Produce a JSON or Markdown with sections: Objective, Progress, Decisions, Facts, Next Steps, etc."* This helps control format and completeness. GeoDocs' schema (decisions/facts/questions) can be embedded in the prompt.
- **Highlight negative/failed attempts:** Explicitly instruct: *"List any approaches that were tried and failed, with brief reasons."* Without this, models may omit negatives.
- **Call out evidence:** Ask for sources or file references for key facts. E.g. *"For each fact, include its origin (file, URL, or command) if available."* This instills provenance.

There is some evidence that these prompting strategies improve transfer quality. For instance, embedding the next-task context ("what will the next session be for?") in the handoff prompt leads the agent to preserve relevant reasoning. And using a fixed schema (as in GeoDocs) makes summaries more consistent and auditable.

**Handoff Packet Structure.**  Our research suggests an effective packet should have explicit sections or fields. A recommended schema might include:

- **Objective(s):** The original goal and any sub-goals. What problem is being solved?
- **Current State:** Brief description of what's been done (completed work) and what remains (next steps).
- **Verified Facts:** Key findings or confirmed information learned (with references).
- **Decisions:** Choices made so far and why (including design decisions or algorithm choices). Also list alternatives that were rejected and why.
- **Constraints:** Any hard requirements or preferences (user constraints, resource limits, performance targets).
- **Technical State:** Relevant system details – e.g. code files, architecture, config, environment assumptions, or data sources. (E.g. file paths or URIs to inspect.)
- **Evidence/Provenance:** Pointers to source code, data files, test results, or logs that back up the facts and current state. Include exact file locations or command outputs if needed.
- **Failed Attempts:** Approaches already tried and their outcomes. (Including error messages or test failures.) This *negative knowledge* prevents redundant work.
- **Open Questions/Uncertainties:** Hypotheses still untested, questions left unresolved, or ambiguities (to focus next effort).
- **Next Actions/Recommendations:** Guidance for the next agent (what to check or do first, high-value tasks).
- **Suggested Skills/Tools:** If using agent frameworks, list which tools or skills the next agent should use (as per AIHero's format).
- **Miscellaneous Context:** Any other context not captured above (e.g. deadlines, team preferences).

This mirrors formats from sources: GeoDocs' schema covers decisions, facts, questions, etc.. The AIHero handoff suggests including a *"suggested skills"* section and omitting redundant specs (pointing by URL instead). Edo Tensei takes a different angle: instead of listing everything, it points to raw logs (path mode) and instructs the next agent to read them partially. This "pointer + reading guide" approach is token-efficient (the next agent fetches details as needed) but requires tooling support. In practice, a hybrid format often works: use Markdown or YAML bullet schema for human readability and ease of prompting, but allow inserting file paths (backquoted) and even small code snippets if crucial.

We do *not* recommend purely narrative paragraphs: too much verbosity invites fluff. Instead, use bullet points or simple Markdown tables for clarity. (JSON or YAML can be used if the receiving system expects it, but most LLMs handle Markdown lists robustly.) What matters is that the packet is concise, unambiguous, and scannable. For example:

```markdown
**Objective:** Implement feature X with performance ≥Y.

**Current State:**
- Data structures designed; initial prototype coded.
- Prototype passes unit tests on small data, but fails on large input (OOM error).

**Facts:**
- Large input triggers a recursion limit (confirmed by log at [`module/solver.py:220`]).
- User prefers Python solution (not C++).

**Decisions:**
- Using quicksort algorithm (chose it for average-case performance) – alternative heap approach was rejected due to complexity.
- Chose to use recursion; iterative version untested.

**Constraints:**
- Must run under 1 second on 1e6 items.
- Memory < 200MB.
- Language: Python 3.9 (per user environment).

**Technical Details:**
- Relevant code: `solver.py` (esp. function `recursive_sort`), `requirements.txt`.
- Environment: Linux Ubuntu, 64-bit.
- Dependencies: NumPy 1.24, no GPU.

**Failed Attempts:**
- Added manual tail-recursion optimization (still failed with RecursionError).
- Tried heap-based sort (chunked test passed, but merged code untested).

**Open Questions:**
- Is input pre-sorted sometimes? (Check data distribution.)
- Would C implementation via Cython be allowed?

**Next Steps:**
1. Profile memory usage (e.g., with `tracemalloc`).
2. Try iterative quicksort version (see [StackOverflow link]).
3. Consider switching to heapsort if recursion proves unsolvable.

**Suggested Skills:** unit-test, profiling, debugging.
```

This example shows how much was cut: a naive summary might have repeated the entire conversation and log transcripts. The packet above is **~200 words** versus a potential 2,000-word dialogue. It retains **only actionable context**: it omits idle chit-chat, theory discussion, etc. On the other hand, if *over*-compressed, one might drop too much (e.g. forgetting to mention the recursion failure), which can mislead the next agent. The balance is critical.

**Cross-Model & Role Variations.**  The packet should be as **model-neutral** as possible. Avoid provider-specific jargon or assumptions. For instance, don't say "GPT user", just "the user". Cite external docs or data plainly. However, small adjustments can help certain roles: a coding agent might benefit from highlighting file paths and code modules, whereas a research agent might need citation keys or PDF references. In structured prompts, you can parametrize the format or content for the intended receiver (e.g. prefix the packet with "As a *coding assistant*, here's your brief:" versus "As a *research assistant*…").

Broadly, we have found no need for fundamentally different schemas by model; all benefit from structured bullets of the categories above. Differences are in emphasis: a planner handoff might de-emphasize code paths and focus on decision tree; a debugger handoff should list error codes and stack traces; a research handoff should list references and unanswered hypotheses. It's wise to include a field like **Context Tags** (e.g. "role:coding", "role:research") or a brief note so the receiver knows how to interpret the packet.

**Common Pitfalls.**  AI-generated handoffs fail when they include *too much noise* or *miss critical details*. Pitfalls include:

- **Dumping raw transcript:** Pasting long conversation history means new agent re-reads fluff and wastes tokens. This is common when agents "summarize" by copying dialogue instead of distilling state.
- **Unverified assumptions:** Presenting beliefs as facts misleads the next agent. (E.g. saying "function X is implemented" when it was only hypothesized.) Pocock warns that a next agent *"will not re-check"* statements, so any false premise derails work. Always distinguish confirmed fact vs guess.
- **Missing negatives:** If failures/attempts aren't noted, the receiver may unknowingly repeat them. For example, not stating that "method Y was tried and failed" can waste effort. Always explicitly list failed approaches and error outputs.
- **Losing constraints:** Small user preferences (e.g. "use YAML config") or technical limits can be forgotten. Keep a "Constraints" section keyed out.
- **Generic fluff:** Phrases like "the model has been trained on [domain]" or repeating requirements already in project docs are wasteful. Only convey information unique to this task session. (Edo Tensei's ethos: *"do not duplicate content already captured in other artifacts"*.)
- **Context leaks:** Sensitive data (passwords, keys) must be redacted; many tools automatically remove these.

**Evaluation & Metrics.**  There is no single agreed metric, but useful ideas include: *continuity score* (as in Ravindran's work), measuring how well an agent can pick up after a handoff relative to ideal. One can also count how many key facts/decisions from the original were retained in the packet (recall), token count, and measure downstream success (e.g. time to reach correct result with vs without handoff). The Portable Memory paper reports **Transfer Continuity** ≈ 0.9 with structured memory vs ≈ 0.3 baseline. In practice, a simple sanity test is: give the receiving agent only the packet and ask it **"What do I need to know to continue correctly?"** or to outline next steps; if it misses something obvious, the packet was incomplete. Automated evals could test fact overlap, question-answering against the packet, or re-simulation: e.g. ask the second agent a question solvable with full context and see if it succeeds using only the handoff.

**Prompt Skill & Quality Control.**  Based on these findings, a recommended handoff skill (prompt) for the originating agent is:

```
You have just completed an AI session on a project. Create a **handoff document** summarising the task state for a fresh agent to continue. Include sections for objectives, current state, completed work, remaining work, key facts discovered, decisions made (with rationales), constraints, evidence/provenance (file paths, outputs), failed attempts, and open questions. Write it as concise bullet points or structured Markdown, not full dialogue. Do NOT copy settled content from specs or code; instead reference external docs by path/URL. Include a "Suggested Skills" list naming any agent skills/tools the next session should use. Redact any sensitive info. If given an argument describing the next session focus, tailor the summary to that. After drafting, review the document and remove any unverified claims (downgrade assumptions). Save the result as `handoff.md` in the temp directory.
```

This incorporates the guidance from [13], [23], and [7].  The QA step ("review and remove unverified claims") enforces the audit.

For the receiving agent, a useful meta-check is a prompt like: *"You are a new agent. Read the handoff document and answer: 'What do I need to know from this to continue the task?'"* Comparing its answer to the original context can validate completeness.

**Concrete Example.**  Consider a simplified scenario: Chat A debugging a Python parser. A poor handoff might be:

> *"In our conversation, we discovered that input file formats vary widely and the existing parser crashes on XML. We tried adding exception handling but it didn't work, so we considered rewriting the parser from scratch. The user wants it by Friday and has no preference on language. Anyway, the next agent should start coding the fix."*

This narrative is unfocused and still incomplete. A better *packet* would be:

```markdown
**Objective:** Fix the XML parsing bug in `parser.py` so it handles all required formats without crashing.

**Current State:** Prototype parser crashes on XML (see crash log snippet below). Basic JSON parsing works. No fix implemented yet.

**Verified Facts:**
- `parse_file()` raises a ValueError on certain XML tags (confirmed by tests in `test_parser.py`).
- The user's deadline is Friday; language constraint is Python (project spec).

**Decisions:**
- Using Python's `xml.etree` library (already imported).
- We will not rewrite in a new language (out of scope).

**Constraints:**
- Must pass existing unit tests in `tests/`.
- Memory usage must stay under 100MB.

**Evidence:**
- Crash log: ValueError trace at `parser.py:88` (XML namespace error).
- Test output: `'test_xml_empty_namespace'` failed (see `reports/log.txt`).

**Failed Attempts:**
- Added try/except around `fromstring()` call (still crashed; exception was swallowed too late).
- Attempted pip installing `lxml` (incompatible with current env).

**Open Questions:**
- Does XML schema need to be validated first?
- Are there other unsupported tags?

**Next Steps:**
1. Inspect `parser.py` around line 88 to handle namespace issue.
2. Run `pytest` locally after change.
3. Update `CHANGELOG.md` with fix description.

**Suggested Skills:** debugging, unit-testing, code-review.
```

This structured packet is **much shorter** than the full chat, and contains concrete pointers (file names, line numbers, test names). It explicitly omits irrelevant chatter ("Anyway, … should start coding"). It would enable the next coder to immediately open `parser.py` at line 88, run the failing test, and know not to repeat earlier failed attempts.

An example of *over*-compression: if someone left out **Open Questions** or **Failed Attempts**, the next agent might duplicate work (e.g. re-trying the same incorrect fix). Conversely, if they had left in all verbose logs and backstory, the summary would be noisy and redundant.

**Automation & Implementation.**  These processes can be partly automated. For instance, tools like Edo Tensei or AI Context Bridge handle log collection and prompt generation across IDEs. A simple DIY pipeline could be:

1. Extract the conversation or code session history (via CLI or API).
2. Invoke the LLM with the handoff prompt above (possibly via Python using OpenAI/Anthropic SDK), passing the history as context.
3. Capture the LLM's output as the packet file.
4. Run a second LLM call (or a specialized prompt) to audit the packet.
5. Output final handoff file (e.g. `handoff.md`) or copy to clipboard.

In practice, VS Code or terminal integrations (as in Edo Tensei) or MCP-based agents can streamline these steps. One could also write a simple script that reads the last N messages from a chat log and formats them before invoking the summary prompt. The **Model Context Protocol (MCP)** standard is emerging as a way for agents to query and transfer context programmatically, potentially making future handoffs seamless.

**Open Questions.**  Despite these advances, challenges remain. It is still unclear how to **optimize the balance** between brevity and completeness. We need metrics for "useful density" of context. Some open issues:

- *Evaluation benchmarks:* How to systematically measure handoff quality? (Transfer Continuity is a start.)
- *Adaptive schemas:* Might a packet adapt its structure depending on task type or agent role?
- *Agent alignment:* Ensuring the summarizer's interpretation matches the next agent's needs (e.g. different models may parse instructions differently).
- *Dynamic feedback:* Could the receiving agent request clarification from logs or pose questions back to the originator?
- *Real-time tools:* Integrating handoff prompts into IDEs (Edo Tensei is a first step) or chat platforms to make this "invisible" to the user.

In conclusion, producing an "optimal knowledge packet" requires careful prompting and structure. Empirically, instructing agents with a recipient-oriented brief, using fixed schemas, and automating context capture (as done by AIHero, Edo Tensei, Context Bridge, etc.) achieves far better continuity than naive transcripts. By codifying these practices (prompts, schemas, QC checks), developers can build reusable skills that reliably transfer state across any LLM agent, making multi-agent workflows efficient and robust.

**Sources:** Industry practice guides and tools (AIHero, Edo Tensei, Context Bridge) and recent AI research on agent memory and summarization inform the above recommendations.

---

# Part III — From the research brief, not the report

The report in Part II was commissioned by a 617-line research brief. Its four unique
clusters — information-density metrics, information-loss classes, "agent guidance", and
the evidence-grading standard — are **already absorbed into Part I** (§2, §5, §6, §7) and
are not repeated here. What remains:

**Cross-model stress cases.** The report's cross-model section is generic; the brief
names the actual pairings: Claude→Gemini, Gemini→GPT, GPT→Claude, DeepSeek→Claude,
GLM→GPT, and **small→large and large→small**. It asks whether structure should change per
receiver, whether to prefer **semantic vs literal summaries**, whether **reasoning-model
vs non-reasoning-model** needs different handling, and whether a model-neutral packet is
realistic at all. The report answers only that no fundamentally different schema is
needed — the emphasis changes, the structure does not.

**Role-to-role transitions.** Rather than treating "role" as one label, the brief
enumerates the pairs worth testing: Researcher→Planner, Planner→Implementer,
Implementer→Reviewer, Reviewer→Implementer, Researcher→Researcher, coding agent→coding
agent. It proposes the reusable form: a **`handoff-to-next-agent` skill with the
receiving role as an input** — which is what §3's `Role:` placeholder implements.

**Landscape terminology** the report never touches: AI scribe agents, context
translators, history mappers, blackboard architectures, shared-state architectures,
handoff schemas.

**Structural targets.**

- The **18-section deliverable list** the report was commissioned to produce (terminology
  map, evidence/provenance strategies, evaluation methodology, open research questions, …).
- The **over-compression target**: a 5,000-token conversation summary vs a 600-token
  task-state packet, plus an explicit request for examples where over-compression makes
  the handoff *worse*.

> **Open gap.** The export advertised seven concrete deliverables, specified but never
> written as files. **None exist on this box.**
>
> 1. **`SKILL.md`** — 5-step process, mandatory receiver simulation for non-trivial
>    handoffs, **token-budget priority rules**, role variants for
>    coding / research / planning / debugging / general.
> 2. **Strict JSON packet schema** — `additionalProperties: false` throughout, structured
>    evidence sources, constraint binding-force fields (`mustBeResolvedBeforeAction`,
>    `consequenceIfIgnored`), required provenance.
> 3. **22-point audit checklist** — covering completeness, constraint preservation,
>    anti-hallucination, and noise. (§4 here is the 10-line distillation.)
> 4. **Recipient test** — copy-paste procedure: fresh AI gets only the packet, answers
>    "What do you need to know to continue?", scored against gold state. (§5 here.)
> 5. **Worked examples** — bad (transcript dump), better (600-token packet),
>    over-compression failure, plus three sourced failure-mode examples from
>    **Fiddler AI**, **Handoff Hallucinations**, and **Handoff Debt**.
> 6. **Python automation script** and framework integration instructions.
> 7. **10-section packet schema** — OBJECTIVE, CURRENT STATE, DECISIONS, CONSTRAINTS,
>    EVIDENCE, FAILED APPROACHES, OPEN QUESTIONS, TECHNICAL STATE, NEXT ACTION,
>    RECEIVER INSTRUCTIONS. (Reconciled into §2.)
>
> Parts I–III cover the same ground in prose and YAML. The still-buildable artifacts are
> the JSON schema (2) and the automation script (6).

---
## Provenance

- Material came from two Perplexity exports — `export_3062030802823410315.md` and
  `export_9205367848230867099.md`. They were **byte-identical**: same SHA256
  `8A2A398C…A7FB`, same 37,614 bytes, same creation timestamp.
- **Both have been deleted as stale** (TODO/ holds authoritative documents only). This
  file supersedes them: findings, the seven promised deliverables, and all 238 sources
  are carried here. The full exports remain recoverable from git history at
  `TODO/unfinished/raw/export_3062030802823410315.md`.
- The report body in Part II was supplied separately in session and is reproduced here
  without alteration.

## Sources (deduplicated from the original export)

238 footnotes in the original export; 238 unique URLs after deduplication.

- https://docs.kore.ai/agent-platform/orchestrate
- https://www.fiddler.ai/blog/trace-agent-handoffs-multi-agent-llm-systems
- https://docs.livekit.io/agents/logic/chat-context/
- https://agentfactory.panaversity.org/docs/Building-Agent-Factories/openai-agents-sdk/handoffs-message-filtering
- https://openai.github.io/openai-agents-js/guides/handoffs/
- https://futureagi.com/glossary/multi-agent-handoff/
- https://developers.telnyx.com/docs/inference/ai-assistants/agent-handoff
- https://openai.github.io/openai-agents-js/openai/agents/classes/handoff/
- https://openai.github.io/openai-agents-python/handoffs/
- https://openai.github.io/openai-agents-python/ref/handoffs/
- https://openai.github.io/openai-agents-python/ja/handoffs/
- https://openai.github.io/openai-agents-js/ko/openai/agents/classes/handoff/
- https://zenn.dev/explaza/articles/260127-openai-agents-sdk-handoff
- https://developers.openai.com/api/docs/guides/agents
- https://arxiv.org/html/2506.14728v1
- https://huggingface.co/datasets/rl-llm-wiki/knowledge-base/commit/0d359139b78ff136a0940aaa740598be7560eb2a
- https://arxiv.org/html/2512.02543v1
- https://papers.cool/arxiv/2506.14728
- https://arxiv.org/pdf/2609.36630v1.pdf
- https://arxiv.org/html/2505.17612v2
- https://www.emergentmind.com/topics/in-context-distillation
- https://aclanthology.org/2026.acl-long.1607.pdf
- https://docs.inkeep.com/guides/agent-engineering/handoff-protocol
- https://www.taskade.com/blog/agent-handoff-explained
- https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/handoff
- https://www.taskade.com/wiki/ai-agents/agent-handoff
- https://yarmoluk.github.io/context-engineering-agents/chapters/08-context-handoff/
- https://atlan.com/know/context-engineering/context-engineering-for-multi-agents/
- https://www.augmentcode.com/guides/agent-handoff-patterns-human-agent-interface
- https://docs.langchain.com/oss/python/langchain/multi-agent/handoffs
- https://handover.sh/protocol
- https://cellcog.ai/blog/ai-agent-handoff-protocols/
- https://turn8.co/wp-content/uploads/2026/05/G2-How-to-Enable-Users-and-Hand-Over-AI-Agent-Operations-to-the-Business.pdf
- https://mcpservers.org/servers/44-pixels/handover-mcp
- https://handover.sh/research
- https://decagon.ai/glossary/what-is-an-ai-agent-handoff-schema
- https://handover.sh/guides/how-to-hand-off-context-between-ai-agents
- https://arxiv.org/html/2404.13501
- https://www.alphaxiv.org/abs/2404.13501
- https://arxiv.org/abs/2603.07670
- https://arxiv.org/pdf/2605.06716.pdf
- https://arxiv.org/abs/2602.06052
- https://arxiv.org/html/2606.30306v1
- https://arxiv.org/html/2607.25380v1
- https://arxiv.org/html/2601.14192v2
- https://arxiv.org/html/2502.14321v2
- https://www.alphaxiv.org/abs/2506.19676
- https://arxiv.org/html/2505.02279v1
- https://arxiv.org/html/2510.13821v1
- https://www.alphaxiv.org/overview/2505.02279v2
- https://arxiv.org/html/2504.16736v2
- https://www.techbrew.com/stories/2025/11/25/ai-agents-communication-protocols
- https://www.alphaxiv.org/abs/2505.02279
- https://developers.openai.com/cookbook/examples/agents_sdk/session_memory.md
- https://cloud.tencent.com/developer/article/2651821
- https://docs.agno.com/use-cases/product-agents/sessions-and-memory
- https://developers.cloudflare.com/agents/runtime/lifecycle/sessions/
- https://code.claude.com/docs/en/agent-sdk/session-storage
- https://github.com/cloudflare/agents/blob/main/docs/agents/sessions.md
- https://docs.agno.com/basics/sessions/session-summaries
- https://docs.agno.com/reference/session/summary_manager
- https://www.alphaxiv.org/abs/2608.24569
- https://web3.arxiv.org/pdf/2406.11455
- https://openai.com/business/guides-and-resources/a-practical-guide-to-building-ai-agents/
- https://pi.dev/packages/pi-session-handoff?name=context\&page=8
- https://developers.openai.com/api/docs/guides/agents/orchestration.md
- https://docs.langchain.com/oss/python/langchain/multi-agent/handoffs-customer-support
- https://openai.github.io/openai-agents-js/guides/agents/
- https://arxiv.org/pdf/2608.28907.pdf
- https://learn.engineering.vips.edu/agent-protocols/agent-blackboard-pattern
- https://tetrate.io/learn/ai/multi-agent-systems
- https://www.emergentmind.com/topics/lbmas-implementation
- https://www.emergentmind.com/topics/blackboard-event-bus
- https://redis.io/blog/multi-agent-systems-coordinated-ai/
- https://www.emergentmind.com/topics/blackboard-based-llm-multi-agent-system-bmas
- https://apxml.com/courses/multi-agent-llm-systems-design-implementation/chapter-1-core-principles-multi-agent-llm/architectural-frameworks-llm-mas
- https://arxiv.org/html/2507.01701v1
- https://pain-labs.github.io/Edo-Tensei/
- https://open-vsx.org/extension/Pain-Labs/edo-tensei/changes
- https://www.journals.uchicago.edu/doi/pdf/10.1086/733652
- https://www.oreateai.com/blog/what-is-edo-tensei/c6fd5edd02296a2b2c7bffe7a3ba191d
- https://zenodo.org/records/10119805/files/2309002_188001_6_14.pdf?download=1
- https://inria.hal.science/hal-03395425/document
- https://aminoapps.com/c/o-t-a-k-i-a-n-o-s/page/item/edo-tensei/ERJE_klnuLIJbnPr0nJeZqk4qDRm1Jrnkjw
- https://edo-tensei.ru/
- https://handover.sh/docs
- https://github.com/44-pixels/handover-mcp
- https://handover.sh/guides
- https://handover.sh/guides/ai-agent-handoff-skill
- https://mcpmarket.com/server/handover
- https://mcpservers.org/servers/handover-sh-install
- https://handover.sh/guides/preserve-context-across-ai-coding-agents
- https://handover.sh/
- https://www.linkedin.com/posts/tushar-kumar-a041171a1_vibecoding-aiagents-buildinpublic-ugcPost-7459690707725754369-smDq
- https://glama.ai/mcp/servers/Yongthyuan/agent-context-bridge
- https://marketplace.visualstudio.com/items?itemName=jeurboy.ai-context-bridge
- https://chromewebstore.google.com/detail/context-bridge-extract-an/edcijgpolhofmmfgamonenldclgjimeh?hl=en
- https://cxbridge.io/blog/seamless-human-handoff-when-ai-cant-answer
- https://github.com/EthanSK/agent-bridge
- https://www.linkedin.com/posts/satwikbardhan_claudeai-claudeinchrome-claude-activity-7470901458075324416-T-P7
- https://www.context.ai/
- https://www.sei.cmu.edu/blog/evaluating-llms-for-text-summarization-introduction/
- https://arxiv.org/html/2407.00908v1
- https://ar5iv.labs.arxiv.org/html/2410.23609
- https://aclanthology.org/anthology-files/anthology-files/pdf/ranlp/2025.ranlp-1.74.pdf
- https://arxiv.org/pdf/2502.08514.pdf
- https://ar5iv.labs.arxiv.org/html/2404.01261
- https://aclanthology.org/2025.ranlp-1.74/
- https://www.isca-archive.org/interspeech_2025/gong25c_interspeech.pdf
- https://link.springer.com/article/10.1007/s44443-025-00333-7?error=cookies_not_supported\&code=a3acfded-9d7b-42d2-b788-cad42f98a87f
- https://www.ibm.com/think/architectures/patterns/genai-document-summarization
- https://ar5iv.labs.arxiv.org/html/2606.08000
- https://arxiv.org/html/2401.10415v2
- https://www.diva-portal.org/smash/get/diva2:1886192/FULLTEXT01.pdf
- https://aclanthology.org/2025.naacl-long.38.pdf
- https://patents.google.com/patent/WO2025042780A1/en
- https://arxiv.org/html/2403.02901v3
- https://www.alphaxiv.org/abs/2510.20797v2
- https://arxiv.org/html/2603.29193v1
- https://aclanthology.org/2026.acl-long.682.pdf
- https://cseweb.ucsd.edu/~jmcauley/reviews/emnlp26h.pdf
- https://arxiv.org/html/2407.01527v2
- https://ar5iv.labs.arxiv.org/html/2404.09937
- https://arxiv.org/html/2308.14508v2
- https://scale.com/blog/long-context-instruction-following
- https://llmlingua.com/llmlingua.html
- https://github.com/microsoft/llmlingua
- https://www.microsoft.com/en-us/research/blog/llmlingua-innovating-llm-efficiency-with-prompt-compression/
- https://github.com/microsoft/LLMLingua/blob/main/Transparency_FAQ.md
- https://github.com/microsoft/LLMLingua/tree/main
- https://microsoft.github.io/promptflow/integrations/tools/llmlingua-prompt-compression-tool.html
- https://www.alphaxiv.org/abs/2310.05736
- https://github.com/microsoft/LLMLingua/blob/main/DOCUMENT.md
- https://github.com/Rlegaspi562/agent-handoff-skill/blob/main/agent-handoff-setup/templates/PROMPT.template.md
- https://github.com/amkentech/agent-handoff-protocol
- https://skillmd.com/skills/openclaw/handoff
- https://skills.rest/skill/next-session-handoff
- https://lobehub.com/fr/skills/cameronraysmith-vanixiets-meta-generate-handoff-prompt
- https://lobehub.com/skills/blacktop-dotfiles-handoff
- https://github.com/ctop007/paseo-zh/blob/main/skills/paseo-handoff/SKILL.md
- https://github.com/choughton/llm-handoff
- https://www.emergentmind.com/topics/context-distillation
- https://www.emergentmind.com/topics/on-policy-context-distillation-opcd
- https://www.emergentmind.com/topics/contextual-knowledge-distillation-ckd
- https://www.emergentmind.com/topics/deep-context-distillation-with-plug-n-play-modules
- https://www.alphaxiv.org/abs/2503.16385
- https://global-distillation.com/library
- https://www.alphaxiv.org/abs/2502.11104
- https://github.com/hch-wang/Negative_Knowledge/blob/main/README.md
- https://microsoft.github.io/debug-gym/blog/2026/08/negative-pi/
- https://arxiv.org/html/2402.11651v2
- https://arxiv.org/pdf/2606.21024.pdf
- https://github.com/hch-wang/Negative_Knowledge
- https://ar5iv.labs.arxiv.org/html/2407.05682
- https://github.com/reason-wang/nat
- https://openreview.net/pdf?id=4fh0Z9nwjx
- https://lobehub.com/skills/cameronraysmith-vanixiets-meta-generate-handoff-prompt
- https://pi.dev/packages/pi-session-handoff
- https://arxiv.org/abs/2608.24569
- https://www.anthropic.com/engineering/effective-context-engineering-for-ai-agents
- https://www.anthropic.com/engineering/writing-tools-for-agents
- https://www.anthropic.com/engineering/effective-harnesses-for-long-running-agents
- https://www.anthropic.com/engineering
- https://github.com/sullivan-street-projects/anthropic-docs-local/blob/master/engineering/effective-context-engineering.md
- https://dev.to/kazuya_dev/aws-reinvent-2025-what-anthropic-learned-building-ai-agents-in-2025-aim277-16lc
- https://sspai.com/post/103243
- https://arxiv.org/pdf/2603.09619.pdf
- https://developers.googleblog.com/en/a2a-a-new-era-of-agent-interoperability/
- https://docs.cloud.google.com/gemini/enterprise/docs/invoke-agent-a2a
- https://developers.googleblog.com/agents-adk-agent-engine-a2a-enhancements-google-io/
- https://codelabs.developers.google.com/intro-a2a-purchasing-concierge
- https://github.com/a2aproject
- https://github.com/google/A2A/blob/main/README.md
- https://github.com/a2aproject/A2A/blob/main/docs/specification.md
- https://www.a2aprotocol.org/en
- https://developers.openai.com/cookbook/examples/orchestrating_agents
- https://www.splunk.com/en_us/blog/learn/openai-swarm-framework.html
- https://www.infoq.com/news/2024/10/openai-swarm-orchestration/
- https://www.noze.it/en/insights/openai-swarm/
- https://github.com/openai/swarm
- https://aiengineeringfromscratch.com/lesson?path=phases/16-multi-agent-and-swarms/11-handoffs-and-routines
- https://microsoft.github.io/autogen/stable//user-guide/agentchat-user-guide/swarm.html
- https://venturebeat.com/business/openais-swarm-ai-agent-framework-routines-and-handoffs
- https://www.irjet.net/archives/V13/i1/IRJET-V13I0185.pdf
- https://arxiv.org/pdf/2505.24726.pdf
- https://www.emergentmind.com/topics/iterative-self-reflective-prompting
- https://aclanthology.org/2024.findings-naacl.237.pdf
- https://futureagi.com/blog/evaluating-llm-self-reflection-loops-2026/
- https://openreview.net/pdf?id=L7vC3OYb2p
- https://galileo.ai/blog/reflection-tuning-llms
- https://prompton.wordpress.com/2025/07/01/🧠-unlock-ais-hidden-power-with-self-criticism-prompting-🚀/
- https://developers.google.com/tech-writing/two/llms
- https://arxiv.org/html/2410.14545v1
- https://arxiv.org/pdf/2608.14457.pdf
- https://aclanthology.org/2025.findings-emnlp.1094v2.pdf
- https://arxiv.org/html/2607.25630
- https://web3.arxiv.org/pdf/2512.03340
- https://ar5iv.labs.arxiv.org/html/2503.10675
- https://opus.lib.uts.edu.au/bitstream/10453/184085/2/Evaluating-the-Adaptability-of-Large-Language-Models-for-Knowledgeaware-Question-and-Answering.pdf
- https://www.ultralytics.com/glossary/chain-of-verification-cove
- https://mirascope.com/docs/v1/guides/prompt-engineering/chaining-based/chain-of-verification
- https://www.research-collection.ethz.ch/server/api/core/bitstreams/468e77de-b21f-4ede-b179-8a52b01a1c5a/content
- https://learnprompting.org/docs/advanced/self_criticism/chain_of_verification
- https://github.com/567-labs/instructor/blob/main/docs/prompting/self_criticism/chain_of_verification.md
- https://github.com/instructor-ai/instructor/blob/main/docs/prompting/self_criticism/chain_of_verification.md
- https://arxiv.org/html/2505.09031v1
- https://eajournals.org/bjms/wp-content/uploads/sites/21/2025/07/LLM-Powered-Self-Auditing-Framework.pdf
- https://code.claude.com/docs/en/memory
- https://code.claude.com/docs/en/context-window
- https://support.claude.com/en/articles/14554000-claude-code-power-user-tips
- https://hatchworks.com/blog/claude/claude-code/
- https://support.claude.com/en/articles/14555877-claude-code-communications-kit
- https://note.com/aicu/n/n2de873963795?hl=en
- https://code.claude.com/docs/fr/glossary
- https://code.claude.com/docs/fr/best-practices
- https://crewbench.laxels.com/
- https://link.springer.com/chapter/10.1007/978-3-032-31319-5_22?error=cookies_not_supported\&code=534f6804-8b22-4597-8d30-000dd23d6b55
- https://link.springer.com/chapter/10.1007/978-3-032-31319-5_22?error=cookies_not_supported\&code=4815251b-20df-442e-878d-5e43ec448d91
- https://runtimewire.com/article/snorkel-librarydesignbench-agent-written-libraries
- https://arxiv.org/html/2606.08878v1
- https://arxiv.org/html/2606.02875v2
- https://developers.openai.com/api/docs/guides/agent-evals
- https://www.confident-ai.com/blog/llm-agent-evaluation-complete-guide
- https://arxiv.org/pdf/2605.17304.pdf
- https://arxiv.org/html/2606.09395v1
- https://arxiv.org/pdf/2607.25335.pdf
- https://arxiv.org/html/2404.02319v1
- https://pmc.ncbi.nlm.nih.gov/articles/PMC11979239/
- https://arxiv.org/html/2607.18476v1
- https://developers.openai.com/api/docs/guides/latency-optimization
- https://www.jetbrains.com/pages/ai-agents/architecture/context-management/
- https://redis.io/blog/context-compaction/
- https://www.splunk.com/en_us/blog/artificial-intelligence/context-engineering-production-agents.html
- https://datahub.com/blog/context-window-optimization/
- https://mastra.ai/articles/context-engineering
- https://platform.claude.com/cookbook/tool-use-context-engineering-context-engineering-tools
- https://mlflow.org/articles/ai-agent-tool-use-best-practices-for-practitioners/
- https://link.springer.com/chapter/10.1007/978-3-032-31319-5_22
