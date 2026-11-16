> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Context Window State Tracking & Working Memory Management Research Compilation

**Research Phase**: 1 (Documentation)
**Scope**: Bilingual (English/Chinese) research on context cataloging, relevance tracking, and meta-cognitive strategies for LLM agents
**Environment**: VS Code Kimi Extension with MCP Tools (filesystem, playwright, sequential-thinking, branch-thinking, memory)
**Date**: 2026-02-08

---

## Section 1: Working Memory Architecture & Context Cataloging

### 1.1 Working Memory as Active Management (Chinese Sources)

**Source**: Zhihu Technical Deep Dive [^18^]
**Title**: "大模型灵魂拷问：如何优雅的管理上下文" (The Soul of Large Models: How to Gracefully Manage Context)

**Key Concept - Working Memory (工作记忆) Definition**:
> "在单个任务或会话期间，对活跃上下文进行主动管理和操作的有限容量机制。目标是在有限的注意力预算内，最大化任务相关信息密度，抑制冗余和噪声。它将LLM的上下文窗口从被动缓冲区转变为可控的工作空间。"

**Translation**: "During a single task or session, a limited-capacity mechanism for actively managing and operating active context. The goal is to maximize task-relevant information density within a limited attention budget, suppressing redundancy and noise. It transforms the LLM context window from a passive buffer into a controllable workspace."

**Core Techniques**:

1. **输入凝缩 (Input Condensation)**
   "通过重要性选择或编码压缩，减少上下文的物理token数，同时保留关键信息。"
   *Translation*: "Through importance selection or encoding compression, reduce the physical token count of context while retaining key information."

2. **观测抽象 (Observation Abstraction)**
   "将复杂或高维的观测数据（如DOM树、视频帧）转换为结构化的、紧凑的语义表示。"
   *Translation*: "Convert complex or high-dimensional observation data (such as DOM trees, video frames) into structured, compact semantic representations."

3. **状态巩固 (State Consolidation)**
   "将随时间增长的历史信息动态压缩成一个固定大小的状态表示。"
   *Translation*: "Dynamically compress growing historical information over time into a fixed-size state representation."

4. **层次折叠 (Hierarchical Folding)**
   "将长对话历史分解为不同层次（如子目标、主要阶段）。只保留当前活跃的子目标的详细信息，而将已完成或暂时不相关的部分折叠成摘要。"
   *Translation*: "Decompose long dialogue history into different levels (such as sub-goals, main phases). Only retain detailed information for currently active sub-goals, while folding completed or temporarily irrelevant parts into summaries."

**Implementation Architecture - Rhea Dual Memory System**:
> "Rhea使用一个双记忆模块。一个记忆模块专门存储文本指令（I），捕捉专家行为和任务细节；另一个记忆模块专门存储情节记忆（E），存储历史观察、动作和思考。"

*Translation*: "Rhea uses a dual-memory module. One memory module is dedicated to storing text instructions (I), capturing expert behavior and task details; another memory module is dedicated to storing episodic memory (E), storing historical observations, actions, and thoughts."

**Cumulative Contextual Decay (累积上下文衰减)**:
> "早期上下文的微小错误会被累积和放大。"
> "关键指令在上下文中被冗余信息淹没，即上下文稀释（Context Dilution）。"
> "长对话的上下文的改变会导致Agent的焦点偏离其最初的全局指令，即上下文漂移（Context Drift）。"

*Translation*:
- "Small errors in early context are accumulated and amplified."
- "Key instructions are drowned out by redundant information in the context, i.e., Context Dilution."
- "Changes in context in long dialogues cause the Agent's focus to deviate from its original global instructions, i.e., Context Drift."

**Source**: Tencent Cloud - Agent Memory Practices [^19^]

**Catalog Design Principle**:
> "记忆模块的目录设计应该把短期记忆和长期记忆做清晰划分，当前agent迭代执行任务所需上下文的就是短期记忆(工作记忆)，而记录完整迭代过程的是长期记忆。"

**Translation**: "The catalog design of the memory module should clearly distinguish between short-term memory and long-term memory. Short-term memory (working memory) maintains the context needed for the current agent iteration to execute tasks, while long-term memory records the complete iteration process."

**Reference-Based Architecture Pattern**:
> "通过一个单独的ID（id: workflow_001）保留在上下文中，完整数据存入记忆(数据库或者向量库)，Agent用到时通过ID去检索具体内容。这样可以避免大段内容直接进入到上下文中。"

**Translation**: "Retain only a separate ID (id: workflow_001) in the context; store complete data in memory (database or vector library). When the Agent needs it, retrieve specific content through the ID. This avoids large segments of content directly entering the context."

### 1.2 Context Window as Working Memory (English Sources)

**Source**: Anthropic - Building Effective Agents [^1^]

**Short-term Memory Definition**:
> "We use the term 'context window' as it refers to 'working memory.' In agent systems, it's a container of recent tokens (and their associated computational artifacts like KV cache) that holds everything the model has direct access to when generating the next output."

**Tool Result Clearing Pattern**:
> "Clearing tool calls and results - Once a tool has been called deep in the message history, why would the agent need to see the raw result again? Many successful agent systems 'clear' the context window of previous reasoning and tool interactions once the agent advances past a particular phase."

**Note on Context Rot**:
> "The longer the context, the more likely the model is to miss important details, even if they are present in the text."

**Source**: Comet - Context Window Management [^8^]

**Context as Short-term Memory**:
> "An LLM's context window acts as its working memory. It's limited, precious, and surprisingly easy to fill up with junk."

**Prioritization Hierarchy**:
> "Original user intent (The North Star): This is non-negotiable. The core task or question the user wants solved must be kept clear and prominent throughout. If it gets buried, the agent loses the plot."
> "Recent tool results: The output of the last 2-3 tool calls is often critical for the agent's next decision. Was the file read successful? What was the error message? Keep these readily available."
> "Older tool results (compressed): Did the agent run a search 20 steps ago? Summarize the findings into key facts and store them. Don't keep the full raw output unless it's tiny."

---

## Section 2: Relevance Tracking & Context Attribution

### 2.1 ARC-JSD Attribution Method (English Sources)

**Source**: Microsoft Research / Anthropic - Context Attribution [^6^]

**Method Definition**:
> "We propose a post-hoc explanation method, ARC-JSD, that is particularly suited for attribution of RAG contexts and is applicable to any modern LLM. ARC-JSD attributes the response back to specific sentences within the retrieved context by comparing the distribution of the tokens generated by a model against a baseline distribution."

**Technical Implementation**:
> "ARC-JSD leverages the Jensen-Shannon Divergence (JSD), which is a symmetric and smoothed version of the KL divergence that measures the similarity between two probability distributions."
> "Specifically, we define the attribution score for the k-th retrieved context sentence as:
> JSD(P(y|x) || P(y|x_{\k}))
> where x_{\k} denotes the input prompt without the k-th sentence."

**Layer-wise Attribution**:
> "We use a linear probe trained on activations from an intermediate layer (specifically layer 20) and find that these probes give good performance at predicting JSD scores."

**Source**: Choyotechnologies - Attention Head Analysis [^17^]

**Attention Head Distribution**:
> "The top context-attributing attention heads predominantly reside in the intermediate to upper layers of the model. Specifically, the 15th, 20th, and 28th attention heads exhibit the most substantial context attribution... Additionally, MLP layers in the same regions (15, 20, 28) contribute significantly to context attribution."

**Mechanistic Attribution**:
> "Mechanistic attribution involves extracting the internal activations from the residual stream of the Transformer, projecting these onto specific directions, and binning these projections into labels. This process helps identify which components of the neural network are responsible for specific behaviors."

### 2.2 Contextual Precision Metrics (English Sources)

**Source**: VMware / Anyscale - Contextual Precision [^5^]

**Metric Definition**:
> "Contextual Precision is a metric that evaluates whether all of the retrieved nodes that are present in your retrieval_context are actually relevant to the given input."

**Scoring Methodology**:
> "We go through each node in the retrieval_context, and use an LLM to evaluate whether the node is relevant or not to the given input. Then, we sum up the scores of the relevant nodes, and divide it by the total number of nodes in the retrieval_context."

**Formula**:
> "Score = Σ(relevant nodes) / Total nodes"

**Contextual Recall**:
> "Contextual Recall measures the extent to which the retrieval_context aligns with the attributed_ground_truth."

**Note on Attribution**: The contextual precision metric requires the concept of "ground truth" or "attributed ground truth" to determine relevance.

### 2.3 Dynamic Pruning Strategies (English Sources)

**Source**: Datagrid - Context Window Optimization [^20^]

**Dynamic Context Pruning**:
> "Monitor context utilization rates and contribution to response quality. Identify contexts that are underperforming or not being utilized, and adjust your selection criteria accordingly."

**Dependency Mapping**:
> "Build maps showing which information connects to other parts of the workflow before aggressive pruning. This ensures that critical paths remain intact."

**Sliding Windows**:
> "Recent interactions stay detailed, older exchanges compressed to summaries preserving business logic without conversational filler."

**Semantic Enhancement**:
> "Add metadata and relationship information to context chunks to improve utility and track relevance."

**Source**: arXiv - Context Fragmentation [^2^]

**Semantic Fragmentation**:
> "Related information gets scattered across context, making it hard for the model to connect the dots."
> "Solution: Group related info together. Use natural breaks in the content."

**Source**: Qiankunli Blog - Rolling Summary [^9^]

**The "Stuck at Threshold" Problem**:
> "我们实现通用Agent会发现当历史对话超过一万个token之后，请求对话模型通常会陷入一种'Stuck at Threshold'的状态。对话模型无法自主的进行很长的推理，而是陷入'自我重复'。"

**Translation**: "We find when implementing general Agents that when conversation history exceeds 10,000 tokens, requesting the dialogue model usually falls into a 'Stuck at Threshold' state. The dialogue model cannot autonomously perform long reasoning, but falls into 'self-repetition'."

**Rolling Summary Implementation**:
```python
class AgentState:
    summary: string  # Rolling summary of all past conversation
    messages: Array[string]  # Recent messages since last summary
```

---

## Section 3: Meta-Cognitive Prompting & Self-Monitoring

### 3.1 Meta-Cognitive Layer Architecture (English Sources)

**Source**: Good Tape - Meta-Cognitive AI [^14^]

**Three Core Functions**:

1. **Self-Monitoring and Uncertainty**
   > "The system keeps a running log of its own reasoning steps (e.g., which chain-of-thought it used, which tool it called, which decision it made). It estimates confidence in a given answer (e.g., 'I'm 85% sure' vs. 'I'm guessing'). It detects anomalies: contradictions, missing inputs, unusual patterns."

2. **Strategy Selection and Tool Routing**
   > "Deciding when to use quick heuristics vs. deep reasoning. Deciding when to call an external tool vs. relying on internal knowledge. Meta-cognitive triggers for tool use: Based on difficulty/uncertainty signals, it decides whether to look up info externally."

3. **Learning from Past Reasoning (Meta-Memory)**
   > "Which reasoning patterns led to good outcomes? Which mistakes keep repeating? This can guide future reasoning so it doesn't relearn from scratch each time."

**Source**: LinkedIn - Meta-Cognitive AI Patterns [^15^]

**Meta-Cognition as Overseer**:
> "A meta-cognitive layer acts as an internal overseer, evaluating the AI's own 'thought processes' in real-time. Instead of just solving a problem, the AI monitors how it's solving it."

**Self-Correction Mechanism**:
> "If the AI detects its logic is drifting or inconsistent with prior steps, the meta-cognitive layer triggers a pause and correction. This allows the AI to recover from potential errors before finalizing an answer."

### 3.2 Introspection of Thought (INoT) (English Sources)

**Source**: arXiv 2410.12324 - INoT [^16^]

**Core Concept**:
> "We explore the potential of LLMs' own evaluation of their thought process within a dialogue scenario. Our methodology leverages a meta-cognitive framework where the LLM not only generates responses but also introspectively assesses the validity of its own reasoning."

**LLM-Read Design**:
> "The process involves designing LLM-Read code within the prompt to enable the LLM to read and evaluate its reasoning steps programmatically. This self-reflection and potential self-denial occur within the LLM itself, rather than relying on external interpretation."

**Error Reduction**:
> "This method significantly reduces errors related to logical and commonsense reasoning in multi-turn dialogues by minimizing the need for repeated external intervention."

### 3.3 Reflection Techniques (English Sources)

**Source**: Sigmund AI - Meta-Cognitive Prompting [^21^]

**Reflection Technique**:
> "Prompt the LLM to: Evaluate the correctness and coherence of its response. Identify potential errors or areas for improvement. Iterate on its answer to refine it."

**Iterative Generation Process**:
> "Generation → Reflection → Revision cycle"

**Staged Reflection**:
> "Replace direct instruction with explicit staged self-evaluation. The model: Comprehends the input, generates a preliminary answer, reflects critically on its own output for alternatives/biases/contradictions, arrives at a revised final answer with confidence evaluation."

**Take a Step Back**:
> "Meta-cognitive technique for gaining perspective before diving into details."

**Source**: Good Tape - Self-Consistency [^14^]

**Self-Consistency Mechanism**:
> "Generate multiple responses to the same query. Consistency across responses indicates accuracy."

**Measurement Methods**:
> "Content overlap, semantic similarity, BERT score, or n-gram overlap."

**Source**: LinkedIn - Confidence Calibration [^15^]

**Confidence Calibration**:
> "AI reports confidence levels (e.g., 80% confident) alongside answers. Ideally, confidence should align with actual accuracy. Calibration techniques adjust the AI's confidence estimates using metrics like ECE (Expected Calibration Error) and Brier Score."

---

## Section 4: VS Code Kimi Specific Context Behavior

### 4.1 Kimi VS Code Extension Mechanics

**Source**: Kimi Code Official Documentation [^3^]

**Context Management UI**:
> "The status bar shows context usage percentage along with input and output token counts. Use `/compact` when context gets high."

**Manual Compaction**:
> "`/compact` to compress context when it gets long."

**Session Storage**:
> "Sessions are stored locally and can be searched by keyword. The baseline is captured on first modification within a session, and reverting restores to that baseline."

**File Change Tracking**:
> "When Kimi modifies files, changes are tracked and displayed in the File Changes bar. You see a list of modified files with their status (Added, Modified, or Deleted) along with line counts for additions and deletions."

### 4.2 Auto-Compaction Behavior (Chinese Sources)

**Source**: Kimi CLI GitHub Issue #796 [^13^]

**User Report**:
> "好像是context接近100%的时候，会出现这个问题"
> "Error at context: 81.1%."

**Observation**: Context errors occur at approximately 80-81% usage threshold.

**Source**: Kimi CLI Official Docs (Chinese) [^7^]

**Automatic Compression**:
> "会在需要的时候自动对上下文进行压缩"
> *Translation*: "Will automatically compress context when needed."

**`/compact` Command**:
> "用总结替换原有的上下文"
> *Translation*: "Replace original context with summary."

**`/clear` Command**:
> "清空后，AI 会忘记之前的所有对话内容"
> *Translation*: "After clearing, AI will forget all previous conversation content."

**Session File Storage**:
> "通过 `~/.kimi/` 目录下的日志和会话文件，你可以随时回顾与AI的对话历史"
> *Translation*: "Through the log and session files in the `~/.kimi/` directory, you can review conversation history with AI at any time."

### 4.3 Context Window vs Thread Storage

**Key Distinction** (User Observation + Source [^3^][^7^]):
- **Total Input Tokens**: Cumulative count of all tokens processed in session (can reach millions)
- **Context Usage %**: Percentage of 256K context window currently filled with active context
- **Session History**: Full thread persisted in `~/.kimi/context.jsonl` regardless of context window state
- **Auto-compact**: Triggers at approximately 80% threshold (based on user observation and GitHub issue [^13^])

**Implication**: The full conversation thread exists in user data (session storage) even after context compaction occurs. The context window is a subset of available information.

### 4.4 Industry Standard Thresholds

**Source**: Praetorian Architecture - Agent Context Management [^11^]

**Traffic Light System**:
- **< 75%**: Green (Proceed)
- **75-85%**: Yellow (Warning - Should compact)
- **> 85%**: Red (Hard Block - System refuses new agents until compaction)

**Source**: Claude Code GitHub [^12^]

**Configurable Thresholds**:
> "show_warnings_at_percent: 80 - Show context window warnings at 80% context window utilization"
> Note: This is user-configurable in Claude Code, suggesting 80% is a standard warning threshold across LLM CLI tools.

---

## Section 5: Filesystem-Based State Management

### 5.1 Sandbox State Pattern (Chinese Source)

**Source**: LLM-in-Sandbox [^10^]

**SandboxState Class Definition**:
```python
class SandboxState:
    """沙箱状态定义"""
    conversation_history: list  # 对话历史
    file_system: Dict[str, str]  # 文件系统 {文件名: 内容}
    task_description: str  # 任务描述
```

**State Persistence**:
> "def reset(self, task: str) -> SandboxState:
> self.temp_dir = tempfile.mkdtemp(prefix="sandbox_")
> # State persisted to temp files"

**Translation**: State is persisted to temporary files rather than maintained entirely in context window.

### 5.2 Memory File Structure (English Sources)

**Source**: Anthropic - Context Management [^1^]

**Separation of Concerns**:
> "Context window = working memory (RAM). Long-term storage = files, databases."

**Pattern**: Store state in files, load only references/pointers into context window. Retrieve full content on-demand via filesystem operations.

### 5.3 Temp File Streaming Pattern

**User Observation**: With filesystem MCP available, state can be "streamed" to temp files outside context window and retrieved as needed. This allows maintaining larger state than context window permits.

**Implementation Implication**: Agent can write structured state to `~/.kimi/temp_state.json` or `/tmp/` and maintain only metadata/IDs in active context.

---

## Section 6: Summary of Key Research Findings

### 6.1 Working Memory Management
- **Hierarchical Folding**: Decompose by sub-goals, fold completed sections [^18^]
- **Reference Architecture**: Store full content externally, keep IDs in context [^19^]
- **Rolling Summary**: Split into summary + recent buffer [^9^]
- **State Consolidation**: Dynamic compression to fixed size [^18^]

### 6.2 Relevance Tracking
- **ARC-JSD**: Jensen-Shannon Divergence for context attribution [^6^]
- **Attention Heads**: Layers 15, 20, 28 show highest context attribution [^17^]
- **Contextual Precision**: Relevant nodes / total nodes scoring [^5^]
- **Dynamic Pruning**: Monitor utilization and contribution [^20^]

### 6.3 Meta-Cognition
- **Self-Monitoring**: Track reasoning steps and confidence [^14^]
- **INoT**: Introspection of Thought via LLM-Read code [^16^]
- **Staged Reflection**: Comprehend → Generate → Reflect → Revise [^21^]
- **Self-Consistency**: Multiple responses for accuracy verification [^14^]

### 6.4 Kimi-Specific Behavior
- **Auto-compact**: ~80% threshold (user observation confirmed by [^13^])
- **Session Storage**: Full history in `~/.kimi/` regardless of context state [^7^]
- **Commands**: `/compact` (summary replacement) vs `/clear` (amnesia) [^7^]
- **Status Bar**: Shows context % and token counts [^3^]

---

## References

[^1^]: Anthropic - "Building Effective Agents" (2024)
[^2^]: arXiv - "Context Window Fragmentation in LLMs"
[^3^]: Kimi Code Official Documentation - kimi.com/code/docs
[^5^]: VMware/Anyscale - "Contextual Precision in RAG Systems"
[^6^]: Microsoft Research/Anthropic - "ARC-JSD: Context Attribution"
[^7^]: Kimi CLI Official Documentation (Chinese)
[^8^]: Comet - "Context Window Management Best Practices"
[^9^]: Qiankunli Blog - "Rolling Summary Mechanism"
[^10^]: LLM-in-Sandbox - SandboxState Implementation
[^11^]: Praetorian Architecture - "Agent Context Management"
[^12^]: Claude Code GitHub - Context Warning Configuration
[^13^]: Kimi CLI GitHub Issue #796 - Context Threshold Errors
[^14^]: Good Tape - "Meta-Cognitive AI Architecture"
[^15^]: LinkedIn - "Meta-Cognition in AI Systems"
[^16^]: arXiv 2410.12324 - "Introspection of Thought (INoT)"
[^17^]: Choyotechnologies - "Attention Head Analysis for Context Attribution"
[^18^]: Zhihu - "大模型灵魂拷问：如何优雅的管理上下文"
[^19^]: Tencent Cloud - "Agent Memory Best Practices"
[^20^]: Datagrid - "Context Window Optimization Strategies"
[^21^]: Sigmund AI - "Meta-Cognitive Prompting Techniques"

---

**Document Status**: Phase 1 Research Complete
**Next Phase**: Implementation (condensation into agent initialization packets)

---

*See also *LLM Context Window as Working Memory — Research Synthesis* for related synthesis.*
