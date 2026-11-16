# The actual system: a case study

**Purpose:** Explain what the owner has, what it does, where the pieces connect, and why. This is *not* an installer or a blueprint that says every proposed feature is already running.

## 1. The real architecture

| Component | Responsibility | Actual state |
|---|---|---|
| Markdown workspace | Holds notes, plans and research in a shared file tree, with `Working-DIR` as its Obsidian vault root | Exists; this package is not the complete workspace |
| `Research/raw/` | Incoming source material awaiting review | Used by the knowledge workflow |
| `Research/` | Source documents, research notes and evidence | Exists; selected examples in [Research](Research/) |
| `Wiki/` | Synthesised concept notes, connected by links to research and other notes | Exists; selected examples in [Wiki](Wiki/) |
| Obsidian | Browsing, wiki links, backlinks, templates and personal knowledge navigation | Configured against the broader workspace; selected [configuration examples](Obsidian-Setup/core-plugins.json) are included |
| Registered Obsidian agent skill | Guidance for notes, curation and vault health; keeps the curated index distinct from automatically generated indexes | Exists in the owner's setup; the full operational skill and personal paths are **not** part of this release |
| Nexus | SQLite-based read model and import/search tools covering note, video and AI-session records held elsewhere | Schema, importer and local query logic exist; a fully deployed agent-facing discovery service is **not established** |

The original setup is described as a **Karpathy LLM Wiki pattern**. “Karpathy” describes a source-to-synthesis style of AI-assisted knowledge organisation, **not** a separate service to install and not a claim that the whole system was invented by one person.

### Data flow

1. Gather sources under `Research/raw/`, preserving the original evidence.
2. Review and organise useful material into `Research/`.
3. Synthesise with an AI assistant into `Wiki/`, retaining sources and linking related concepts.
4. Explore and refine that knowledge in Obsidian with wiki links, backlinks and an index.
5. Optionally ingest the same Markdown into Nexus for indexed retrieval. **Nexus does not become the original source of the notes.**

This is a *conceptual flow*, not a claim that a particular automatic task is constantly running.

## 2. Why it is organised this way

**Research is not the same as an AI's conclusion.** By keeping sources and Wiki summaries separate, you can check a claim, update an interpretation, and see what came from which source.

**Portable Markdown is the foundation.** The knowledge can be read even without Obsidian or Nexus. Obsidian adds navigation; Nexus adds another retrieval method.

**An index is not truth.** Wiki links make findings easier to discover, not more reliable. Source attribution and review are still needed.

**A generated database is not the archive.** Nexus imports canonical material that exists elsewhere. The private databases are deliberately excluded; this release contains only an [example schema](Nexus/schema/content_library.sql) and [read-only query reference](Nexus/scripts/discovery_query.py).

**Plans and proof are different.** The dated implementation audit recorded that Nexus import/search components existed, but full purpose-first retrieval and deployment to an agent client were not yet accepted. Nothing in this release claims otherwise.

## 3. A real example of a research-to-Wiki relationship

Read the [original research hub](Research/Knowledge%20Synthesis%20and%20Retrieval%20-%20Research%20Hub.md) and compare it with the [Wiki synthesis](Wiki/Knowledge%20Synthesis%20%26%20Retrieval%20Hub.md). The research raises design and implementation questions; the Wiki tries to make concepts accessible and cross-linked. A summary should not be treated as evidence for claims absent from the sources.

For a simpler independent demonstration, use the [miniature example vault](Example-Vault/README.md).

## 4. What was proposed, older or unverified

The original Nexus documents describe future agent-facing Discovery & Adoption improvements. These are **plans**, not a deployed service. An older Wiki design used an MCP memory layer for finalised knowledge; it is not the current authority for this Nexus/Obsidian workflow. Some historical triage-and-writer agent prompts described subagent execution; they are not a standing requirement.

The selected research also contains product/tool observations from different dates. Those are *research findings at the time*, not proof that a particular product remains installed, connected, secure or best today.

## 5. What to take away

The reusable idea is not the owner’s machine configuration. It is the **evidence pipeline**: capture sources, form linked understanding, preserve provenance, validate and retrieve. Build that on a handful of your own files first, then add automation or indexing only where it solves a real problem.

Next: [Learn with your AI](LEARN-WITH-YOUR-AI.md).
