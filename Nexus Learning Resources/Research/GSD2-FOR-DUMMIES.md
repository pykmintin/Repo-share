> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# GSD2 For Dummies

Practical guide for Josh and any agent operating GSD2.

This is not a marketing doc. It is the short version of what matters in real use.

## 1. What GSD2 Actually Is

GSD2 is not "better prompts."

It is a runtime that tries to control an AI worker by:

- keeping state on disk in `.gsd/`
- rebuilding state from files instead of trusting conversation memory
- creating fresh sessions for units of work
- dispatching work through rules instead of vague "keep going"
- supervising retries, timeouts, and stuck loops
- verifying outputs against expected artifacts and behaviors

That is a real architectural upgrade over classic GSD-style prompt orchestration.

## 2. The Real Answer: Is GSD2 Model-Agnostic?

Short answer:

- Architecturally: partly yes
- Operationally: no
- Outcome quality: definitely no

What "model-agnostic" can honestly mean here:

- GSD2 can route work to different providers and models.
- GSD2 keeps most workflow state outside the model.
- GSD2 reduces dependence on a single giant fragile chat session.
- GSD2 can survive some crashes, retries, and provider issues better than v1-style systems.

What it does **not** mean:

- any model will perform equally well
- weak models will suddenly plan well
- providers with flaky tool behavior will become reliable
- all tools will behave the same across SDKs and wrappers
- autonomous runs will become safe just because the orchestrator is stronger

The right reading is:

**GSD2 is less model-coupled than old prompt frameworks, but it is still model-sensitive.**

It moves some problems from "LLM memory and drift" into "runtime orchestration and verification." That is good. It does not remove model quality as a core variable.

## 3. What GSD2 Probably Fixes Structurally

These are problems GSD2 is actually designed to reduce:

- Context rot from giant sessions.
- Losing the thread after long autonomous runs.
- Crash recovery being basically nonexistent.
- Status living in fuzzy chat history instead of inspectable files.
- The model forgetting prior decisions because the conversation got too large.
- Auto mode looping blindly without any external state machine.
- No clear notion of completion other than "the model said it finished."

If your old pain was mostly:

- drift
- overfilled context windows
- brittle resume behavior
- weak operator visibility
- poor recoverability

then GSD2 is addressing real causes, not just symptoms.

## 4. What GSD2 Does Not Fix

These issues can still happen even with a stronger orchestrator:

- A weak model can still misunderstand code or requirements.
- A cheap model can still produce shallow plans.
- Bad tool integrations still create bad outcomes.
- Verification can miss things if the checks are weak.
- Wrong decomposition upstream creates wrong execution downstream.
- Routing can downgrade quality if budget pressure pushes work to cheaper models.
- The system can stop cleanly and still be wrong.
- Fresh sessions can reduce drift but also lose useful subtle context if summaries are poor.

This matters because a lot of "model-agnostic" claims really mean:

> "We can swap providers without the whole app exploding."

That is not the same as:

> "The behavior and quality will stay equally good."

## 5. Where You Will Probably See The Same Old Issues

Expect the same issues if the root cause is one of these:

- poor model judgment
- unreliable tool calling
- weak repo understanding
- bad task slicing
- over-automation on fuzzy work
- low-quality verification criteria
- cost routing that gets too aggressive

Examples:

- If a model is bad at subtle refactors, GSD2 will not make it good at subtle refactors.
- If a provider has unstable long-run tool execution, GSD2 may recover better, but the run is still unstable.
- If the planner writes vague tasks, the worker will still execute vague tasks badly.
- If validation checks the wrong things, the system can pass bad work.

## 6. Where GSD2 Is Likely Better Than Old GSD

GSD2 should be meaningfully better when:

- work is large enough that session hygiene matters
- you need resumability
- you want inspectable artifacts instead of chat-memory state
- you need bounded loops, retries, and stopping conditions
- you want explicit milestone and slice progression
- you want better separation between planning, execution, and validation

This is the strongest practical benefit:

**GSD2 gives you a better failure shape.**

Instead of "the model wandered off and now nobody knows why," you are more likely to get:

- a stopped run
- a file that shows expected state
- a validation failure
- a retry boundary
- a recoverable checkpoint

That is a big improvement, even if the underlying model is imperfect.

## 7. Hard Truth About Adoption

Do not ask:

- "Is GSD2 fully model-agnostic?"

Ask:

- "Which failures become less likely because the runtime owns state?"
- "Which failures remain because the model still has to think, code, and use tools?"
- "Can I inspect, interrupt, resume, and verify this system when it goes wrong?"

If your standard is "same quality across all models," the answer is no.

If your standard is "less fragile, more recoverable, less dependent on one giant chat session," the answer is yes.

## 8. How To Think About GSD2

Think of it like this:

- The model is the labor.
- GSD2 is the project manager and operating system.
- `.gsd/` is the shared memory and paper trail.
- Validation is the QA layer.
- You are still the executive override.

The model still does real thinking. GSD2 just tries to put guardrails around where that thinking can go wrong.

## 9. Mental Model For The `.gsd/` Folder

Treat `.gsd/` as the source of truth for the project.

Important idea:

- conversations are disposable
- artifacts are durable

Typical artifact roles:

- `PROJECT.md`: what this project is trying to do
- `REQUIREMENTS.md`: what must be true
- `DECISIONS.md`: why choices were made
- `KNOWLEDGE.md`: project-specific working knowledge
- `PREFERENCES.md`: budgets, model settings, behavior preferences
- `STATE.md`: rendered operational state
- milestone files: scope, roadmap, validation, summary
- slice files: plan, research, summary, continue state
- task files: plan and summary per task

If these files are sloppy, GSD2 becomes sloppy.

## 10. Operator Best Practices

For the human:

- Start with one bounded milestone, not a huge vague project.
- Keep requirements concrete and testable.
- Write decision rationale down early.
- Check the roadmap before auto mode runs too far.
- Prefer clear slices with real dependencies.
- Use validation criteria that can actually catch failure.
- Treat summaries as critical state, not paperwork.
- Watch budget routing so quality is not silently downgraded at the wrong time.
- Pause when the system is confused. Do not "let it cook" through ambiguity.
- Read what the system thinks the current state is before overriding it.

Good operator questions:

- What artifact is missing?
- What is the current unit?
- Why does validation think this is incomplete?
- Is the planner being vague or is the worker failing?
- Did budget pressure downgrade the model for work that needed a better model?
- Is this task actually suitable for autonomous execution?

## 11. Agent Best Practices

For any agent working inside or around GSD2:

- Read the relevant `.gsd/` artifacts before acting.
- Treat disk state as primary, not prior chat assumptions.
- Do not improvise project structure when files already define it.
- Update summaries and continuation artifacts carefully.
- Make completion claims only when artifacts and verification agree.
- Escalate ambiguity instead of papering over it with confident prose.
- Prefer narrow, well-bounded tasks over fuzzy multi-goal runs.
- Respect slice and task boundaries.
- Use the roadmap and decisions files to avoid silent architectural drift.
- If the current unit is unclear, stop and inspect state rather than guessing.

Agents should think:

- "What file proves this unit is done?"
- "What verification would fail if my assumption is wrong?"
- "Am I executing, or am I inventing missing planning?"
- "Has the system already recorded a decision that I am about to contradict?"

## 12. Planning Best Practices

Good plans:

- have one clear goal per slice
- define concrete tasks
- separate research from implementation
- include demo criteria
- include validation criteria
- avoid tasks that secretly contain multiple unrelated subproblems

Bad plans:

- "refactor auth"
- "improve architecture"
- "finish integration"
- "make it production ready"

Those are drift generators.

## 13. Validation Best Practices

Validation is where GSD2 either becomes trustworthy or fake-safe.

Do this:

- define observable truths
- define required artifacts
- define key links and wiring
- run commands where possible
- include behavioral checks, not just file existence
- use human review on risky architectural work

Do not do this:

- treat green logs as proof of correctness
- rely only on summaries
- validate only the happy path
- assume code compiles means the task is good

Weak validation turns GSD2 into a very organized way to be wrong.

## 14. Model Selection Guidance

Use stronger models for:

- architecture
- planning
- debugging
- subtle refactors
- risky migrations
- ambiguous requirements

Use cheaper models for:

- formatting
- straightforward documentation
- low-risk mechanical tasks
- simple artifact updates

Do not let the system save money in the exact places where judgment matters most.

## 15. When To Pause Or Intervene

Pause when you see:

- repeated retries on the same unit
- oscillation between states
- vague plans
- fake progress via summary-writing
- validation that keeps passing obviously bad work
- a model obviously outmatched by the task
- artifact drift where files disagree

Intervene by:

- tightening the task definition
- splitting the slice
- upgrading the model
- improving validation criteria
- correcting decisions or requirements on disk
- forcing a rethink rather than another blind retry

## 16. A Safe Adoption Strategy

Do not migrate your entire working style at once.

Use this rollout:

1. Run GSD2 on one contained milestone.
2. Keep old GSD workflows for lightweight or manual work.
3. Measure actual pain reduction:
   - less drift
   - better resumes
   - clearer failures
   - better operator visibility
4. Check where failures still happen:
   - planning quality
   - model quality
   - tool quality
   - validation quality
5. Expand only after you know which category of failure dominates.

## 17. Red Flags

Be skeptical if:

- people call it model-agnostic without naming limits
- validation is mostly cosmetic
- planning is vague but auto mode is heavily used
- the cheap model is handling high-judgment work
- summaries are treated as truth without code or behavior checks
- the operator cannot explain current state from the files

## 18. The Short Version

GSD2 is not magic.

It is a better control system.

That means:

- fewer failures from context drift and session fragility
- better recoverability
- better inspectability
- better lifecycle structure

But still:

- model quality matters
- provider quality matters
- tool quality matters
- validation quality matters
- operator judgment matters

Use GSD2 when you want stronger orchestration.

Do not assume stronger orchestration means the model has become interchangeable.

## 19. Default Operating Rules

If you remember nothing else, remember this:

- Files over chat memory.
- Validation over vibes.
- Bounded tasks over vague missions.
- Strong models for high-judgment work.
- Pause on ambiguity.
- Summaries are state, not decoration.
- If the system is cleanly wrong, your checks are too weak.

---

*See also *GSD2 For Dummies - Practical Guide* for related synthesis.*
