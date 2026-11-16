> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Executive Recommendation
Adopt a **hybrid model** that enforces only a few essential conventions (for metadata and structure) while leaving most of the note content flexible. This balances consistency and tooling support with minimal user overhead. We recommend distinguishing between a *Research* layer (raw/literature/work notes) and a *Wiki* layer (final “evergreen” concept notes). Research notes (raw data, transcripts, literature notes) should contain more source details and freeform content, whereas Wiki notes should be atomic concept notes with polished phrasing and explicit citations. Each Wiki note should state one clear idea (per Zettelkasten principles) and “disclose [its] sources” fully. Titles of Wiki notes should be descriptive, declarative phrases (often stated positively) that capture the note’s single idea. In short, use **lightweight templates**: require a standard YAML header (for key metadata) plus a structured heading, but **do not force a rigid scheme** on all notes or break the existing vault. The minimum frontmatter should include a creation timestamp (e.g. `created: YYYY-MM-DD`) and a YAML list of `tags` or `aliases` if used. More elaborate fields (like `type`, `status`, `source`) can be added as optional properties as needed. Internally, use Obsidian’s wiki-style `*Links*` for note-to-note connections. Embed citations via markdown or footnotes and preferably link back to the original research note or source. Avoid non-standard Markdown or nested YAML (which Obsidian does not support).

This hybrid approach supports robust indexing and future tooling (like Dataview queries or AI agents) by giving notes a predictable YAML header and clear linking, without imposing a heavy formalism on users. It also remains fully backward-compatible: existing notes remain valid and can be incrementally retrofitted. In summary, require only what improves retrieval (e.g. a timestamp and tag list) and recommend best practices (atomic titles, source citations), but leave finer judgments (note content, link targets, tag semantics) to the user.

# Comparison of Approaches

| Approach         | Conventions                                | Pros                                                         | Cons                                                                  |
|------------------|--------------------------------------------|--------------------------------------------------------------|-----------------------------------------------------------------------|
| **1. Minimal** (no enforced structure) | - No required frontmatter; freeform Markdown.  <br>- Note titles can be anything; no note-type field. <br>- No mandatory tags/fields.  | + Maximum flexibility; no new burden on users. <br>+ Legacy notes remain untouched. <br>+ Simple for occasional notes. | – Metadata inconsistent across notes. <br>– Harder to index or query (tags and dates may be missing). <br>– Tools (Nexus importer, Dataview) may find irregular data confusing (as one user noted, “No use of frontmatter… made metadata and content… inconsistent and confusing”). <br>– Reliance on human memory/tagging; more “bureaucracy” falls to user. |
| **2. Strict Templates** (heavy frontmatter) | - All notes follow a fixed template (YAML fields like `title`, `tags`, `type`, `status`, etc.). <br>- Enforce note-type categories (e.g. `noteType: literature` vs `permanent`). <br>- Possibly enforce folder locations or file naming patterns. | + Highly consistent; easy for Nexus to parse and for agents to use. <br>+ Facilitates strong querying (every note has uniform fields). <br>+ Makes note purpose explicit (via `type` or tags). | – High overhead: users must fill many fields for every note. <br>– Hard to apply to existing 302 notes without rewriting (contra requirement). <br>– Rigid: can stifle flexibility for atypical notes (e.g. quick notes, sketches). <br>– Less user-friendly (consistent use of tags, fields); risk of “bureaucratic overhead.” |
| **3. Hybrid (Recommended)** | - **Minimal required YAML**: e.g. `created: YYYY-MM-DD`, and optionally `tags:` or `aliases:`. <br>- Optional `type` or `status` fields for advanced use. <br>- Templates for *new* notes provided (Research vs Wiki). <br>- No enforced file/folder naming; legacy notes remain valid. | + Good balance: ensures some structure (dates, tags) for indexing while minimizing extra work. <br>+ New notes can opt into richer metadata (e.g. Research notes tag). <br>+ Compatible with existing vault (no bulk rewrite needed). <br>+ Retains much flexibility for authors (content format, headings). | – Slight ambiguity: users must apply conventions voluntarily. <br>– Slight learning curve to use tags/frontmatter properly. <br>– Nexus importer must handle notes both with and without new fields.  |

**Evaluation:** The **hybrid model** scores best overall. It mitigates the inconsistency of minimal conventions by at least requiring a canonical frontmatter structure (making `created` dates, `tags`, etc. queryable), while avoiding the rigidity of full templates. By making most fields optional, it preserves freedom and ensures the 302 legacy notes still work without rewriting. It also aligns with expert advice that occasional structure (dates, sources) is important, but that atomic content and linking rely on author judgment.

# Canonical Conventions

Below we outline recommended conventions. Strict requirements are marked **(R)**, strong recommendations **(✓)**, options **(○)**, and prohibitions **(✗)**. Citations give evidence or examples.

- **Research vs Wiki Notes:**
  - *Research notes* (raw data, literature notes, interview transcripts, working notes) serve as input. They can be written more casually, may use bullet lists or callouts, and should clearly record sources (e.g. a `source:` field or author/year, or embedded citation). **Wiki notes** (evergreen concept notes) contain one idea per note and are written formally (complete sentences). They should include explicit references to supporting research (via wiki-links or citations) and use content-derived headings. In practice, tag Research notes as `#research` or place in a “Research” folder, and Wiki notes as `#concept` or in “Wiki”. Separate note types are *not strictly necessary*, but classifying notes (e.g. via a `type:` field or folder/tag) can help both users and tools distinguish them.

- **Frontmatter (YAML header):** **(R)** If any YAML block is present, it must be valid (triple-dashed delimiters, no nested structures) as per Obsidian’s rules. **Recommended (✓)** fields:
  - `created: YYYY-MM-DD` (date of creation). This provides a stable timestamp (and links to daily notes if used).
  - `tags:` list – use a YAML list with one tag per line (see below). Tags should capture key topics or categories (#project, #topic) and align with any use of inline `#` tags. Keep tag use **sparingly**, using broad categories or hierarchical namespaces (e.g. `#project/Alpha`). The `tags:` property is special in Obsidian and should be used instead of duplicate inline tags when possible.
  - `aliases:` list (optional) – alternate names for the note (also a YAML list).
  - `title:` (optional) – if you want a display title different from the filename. (Obsidian can show a title from frontmatter via plugins, but it’s optional.) **Do not** use `title:` to duplicate the H1 heading – one should serve as the note’s title.
  - Custom fields (e.g. `type:`, `status:`, `source:`) are **optional (○)** but can be useful. For example, literature notes may include `source: "[Title of Paper] (#source-note)"` or a DOI, and transcripts may have `source: ChatGPT` or `agent: Claude`. If used, follow the same YAML syntax rules (keys unique, values scalar or simple lists).

- **Note Title (Filename + H1):**
  - **Filename:** Give each note a clear, concise filename (generally the same as the title). Avoid “dead-end” filenames (like just dates or numbers). Use readable words (you may use spaces or dashes; Obsidian handles both) and capitalize consistently. Filing within folders is optional – many prefer a flat vault and rely on links/tags.
  - **Title Consistency:** The note’s *H1 heading* (if present) should match the filename/title. This doubles as documentation and can improve readability (especially in previews). By convention, form wiki/permanent note titles as **complete phrase statements** (often declarative or imperative) that encapsulate the note’s core idea. For example, “Efficient Team Synchronization Requires Shared Summaries” is better than just “Team Sync”. Positive/forward phrasing is preferred. If a note is a question or problem, you may start with a question title (to be later converted to a claim). **Atomicity:** If you struggle to summarize in one title (or it contains multiple ideas), it’s a sign to split the note.

- **Headings:** Use Markdown headings to structure a note’s content. Typically, each note needs at most one H1 (the title). Further headings (H2, H3, etc.) can organize longer notes. However, avoid long outlines or documentation notes in Research layer — those belong in a Wiki/MOC note instead. For Wiki/permanent notes, an optional “References” or “Sources” section (H2) can list linked sources.

- **Tags:** As noted above, use the `tags:` frontmatter or inline `#` to mark notes with relevant keywords. Tags form **inclusive clusters** (e.g. all #physics notes), so use broad tags (project names, major topics, note categories). Do *not* overuse tags for micro-sorting. For example, tag a literature note with `#journal/Science` or `#topic/MachineLearning`, and a personal project note with `#project/X`. Folders may remain for coarse grouping (e.g. a “Projects” or “Research” folder) but heavy nesting is discouraged in favor of links.

- **Internal Links:** Use Obsidian’s wiki-link syntax `*Other Note Title*` for in-vault references. This is preferred over Markdown links for internal notes because Obsidian can auto-complete and track backlinks. If linking to an external URL, use a standard Markdown link. *Citing sources:* When mentioning a source (book, paper, etc.), consider creating a dedicated *source note* or linking to a PDF. In any case, **always cite your sources** in Wiki notes – either by linking to an existing literature note, using a footnote, or including a URL/DOI. As Ahrens emphasizes, permanent notes should “disclose your sources, [and] make explicit references”. For example: “See *Smith 2020* for the original experiment.” or a footnote `[1] Smith et al. (2020) ...`.

- **Uncertainty Conventions:** There is no standard Obsidian syntax for uncertainty. We recommend handling tentative items explicitly. For example, tag or flag things needing verification with a `#question` or `#todo`, or prefix an item with “(?)”. You could also use a custom frontmatter field like `status: draft` or `status: tentative`. The key is to visually mark uncertainty so it’s not mistaken for settled knowledge. This is largely a user choice (human judgment) and should be flexible.

- **Handling Different Note Kinds:** We suggest small variations in convention by note kind, but keep the formats similar:
  - **Raw Research / Transcripts:** Put these in the Research layer (or an “Inbox”/“Transcripts” folder). Start with minimal YAML: e.g.
    ```yaml
    ---
    created: 2026-08-31
    tags: [research, transcript]
    source: ChatGPT  # or interview, data, etc.
    ---
    ```
    Then use callouts or quotes for the conversation (as ThreadRecall does) so prompts and answers are separate. Do *not* treat transcripts as finalized content: they are source materials. They should be tagged (e.g. `#transcript`, `source: ChatGPT`) so they can be filtered out or referenced, but not confused with curated Wiki content.
  - **Literature Notes:** These capture an author’s ideas. In frontmatter, include bibliographic info if possible (author, year, publication) or a link to a source note. Example minimal template:
    ```markdown
    ---
    created: 2026-08-31
    title: "Doe et al. on Neural Networks"
    author: Jane Doe
    tags: [research, literature-note, neural-networks]
    ---
    # Neural Network Robustness (from Doe et al. 2023)
    - Key insight 1...
    - Key insight 2...
    ```
    End with a “References” link or footnote to the source (URL or PDF). Each bullet is one fact or idea from the source. (This follows the principle: one idea per note, even in research notes, and storing references at top or bottom as [49†L141-L145] suggests.)
  - **Synthesis/Evergreen Notes:** Once you’ve digested research, write a clean, standalone Wiki note. Example (Wiki template):
    ```markdown
    ---
    created: 2026-08-31
    tags: [concept, neural-networks]
    ---
    # Robust Neural Networks Resist Adversarial Perturbations
    Recent studies show that certain architectures inherently resist small input changes [Doe+23]. The central idea is that **each layer enforces a local Lipschitz constraint**, which we outline below.
    - *Mechanism:* The activation bounds prevent large output changes.
    - *Evidence:* Doe et al. proved Theorem 1 (doctored from [Doe+23]) showing error bounds.

    *See also:* [[Neural Network Architecture]], [[Adversarial Example Theory]].
    ```
    This note declares a takeaway idea, supports it, and links to related notes (and the original source via text or footnote).
  - **Project Notes:** These act as “control towers” for a project. Use a template with project metadata. For example:
    ```markdown
    ---
    created: 2026-08-31
    tags: [project, #ProjectX]
    ---
    # Project X – Status and Plan
    **Objective:** (one-sentence description).
    **Lead:** Alice. **Timeline:** 2026 Q1–Q3.
    **Links:** [[Meeting 2026-01-15]], [[Alice Profile]]… (link to people/meetings).
    **Tasks:** – Define dataset; – Train model; – Write report.
    ```
    Include links to relevant meetings, person notes, and status (as Eric Ma does).
  - **Index/MOC Notes:** Treat index or “Map of Content” notes as curated summaries. For example:
    ```markdown
    # Index: Machine Learning Concepts
    - [[Neural Network Architecture]] – overview of common architectures.
    - [[Adversarial Example Theory]] – summary of how inputs can be perturbed.
    - [[Bayes Theorem]] – fundamental result in probability.
    ```
    These need not have frontmatter (or minimal tags like `#index`), but should follow the same heading and linking style.
  - **Temporary/Working Notes:** Use a generic tag (e.g. `#todo` or prefix filename with “WIP-”) and minimal metadata. For instance, a quick brainstorming note can have only the date and a `#draft` tag in frontmatter. These are purged or formalized later.

- **Required vs. Optional vs. Prohibited:**
  - **Required (R):**
    - YAML frontmatter syntax must be valid (always use `---` delimiters). Keys must be unique.
    - If present, `tags:` must be a YAML list (each tag on its own line with `- `). Use only supported types (no nesting).
    - All notes should be UTF-8 Markdown files; unsupported content (e.g. embedded databases or non-Markdown blocks) is forbidden.
  - **Recommended (✓):**
    - Include a `created:` date in frontmatter (ISO format).
    - Start notes with an H1 heading matching the note’s title.
    - Use wiki-links (`*Note*`) for internal references.
    - Tag notes with relevant categories (as YAML or inline).
    - In Wiki notes, include explicit citations/footnotes to sources.
    - Use consistent naming: note titles and filenames should be clear and descriptive.
  - **Optional (○):**
    - Fields like `type:`, `status:`, `author:` or `source:` are optional (but useful if you employ them).
    - Templates for each note kind (like meeting, daily journal) may be used if helpful.
    - Aliases list (`aliases:`) if a note has common alternate titles.
  - **Prohibited (✗):**
    - *Nested YAML* (Obsidian does not support nested objects in frontmatter).
    - *Markdown formatting inside a property value* (frontmatter values must be plain text or links).
    - *Multiple `tags:` blocks* (only one tags property per note).
    - Using plugins or schemes not supported by Nexus (e.g. embedding graphs, MCPVault) is not allowed (per instructions).

# Minimal Note Templates

Below are examples of minimal skeletons for two note types. Adopt these as starting points and adjust fields as needed.

**Research (Literature/Source) Note Template (Markdown):**
```yaml
---
created: 2026-08-31
title: "Deep Learning Advances in 2026"
author: John Doe
tags:
  - research
  - #deeplearning
---
# Key Insight: New Architectures

- *Idea:* Vision Transformers now outperform CNNs on image tasks, thanks to multi-head self-attention.
- *Evidence:* Doe et al. (2026) prove convergence bounds [^1].
- *Quote:* “Attention is all you need” (Doe et al., 2026).

[^1]: Doe, J. (2026). *Advances in Neural Nets*. Journal of AI, 10(4).
```
*(This note’s YAML lists `created`, `title`, `author`, and `tags`. It begins with an H1 heading, followed by bullet points for each idea. A footnote provides the citation.)*

**Wiki (Concept/Evergreen) Note Template:**
```yaml
---
created: 2026-08-31
tags:
  - concept
  - neural-networks
aliases:
  - "NN Robustness"
---
# Neural Network Robustness

Neural nets can be made robust to noise by **regularizing activations**. This concept involves constraining the network’s internal representations. Recent studies show that adding a small adversarial noise during training leads to a more stable model.

Key points:
- Regularization prevents extreme weights.
- Robust models generalize better.

*Sources:* [[Doe et al. 2026]], [[Smith 2024]]. (See also *Adversarial Training*.)
```
*(This Wiki note uses `tags` and `aliases` lists in YAML, an H1 heading for the title, and inline references to source notes.)*

# Legacy-Note Compatibility Rules
- **No mandatory rewrite:** All 302 existing notes remain valid. If a note lacks frontmatter, the importer or viewer should still open it normally (e.g. treat missing YAML as empty). We do **not** force-add metadata to legacy files in bulk. Instead, any missing fields can be added gradually when notes are edited or migrated.
- **Graceful validation:** Nexus validation rules (below) should flag missing recommended fields as *warnings*, not errors. For example, if a note has no `created` field, Nexus should index it by file timestamp or skip that index field, but not reject the note.
- **Flexible linking:** Legacy notes can stay in their current locations/folders. The conventions do not retroactively move or rename old notes. However, if a legacy note is updated, it’s encouraged to add appropriate YAML or headings at that time.
- **Honor existing formats:** If old notes use plain (non-Obsidian) links or unique styling, allow them to persist. The new rules apply primarily to notes going forward.

# Nexus Validation Rules (Safe to Enforce)
Nexus can automatically check structural conventions that are unambiguous:
- **YAML correctness:** If `---` frontmatter is present, it must be valid YAML. For example, every key must be followed by a colon and space, and the block must end with `---`. Reject or warn on parse errors.
- **Required fields (configurable):** For strict indexing, Nexus might require a `created` field (ISO date) and one `tags:` property. At minimum, enforce that if a `date:` or `time:` field is used, it follows the `YYYY-MM-DD` (or `YYYY-MM-DDTHH:MM:SS`) format.
- **Unique keys:** Ensure no duplicate property names (e.g. only one `tags` block per note).
- **Tag format:** If `tags:` exists, check it’s a YAML list (each item prefixed by `- `). All tags must be valid strings (no lists-of-lists). The tag values should start with a letter or `#` (to avoid YAML keys).
- **No nested YAML:** Reject nested objects in frontmatter (Obsidian does not support them).
- **Link syntax:** Optionally, Nexus can check that internal `*Wiki links*` correspond to existing note filenames (if practical).
- **File encoding:** Enforce UTF-8.
- **Prohibited content:** Flag any use of unsupported features (e.g. HTML comment blocks in YAML, or plugins explicitly barred).

Conventions requiring judgment should *not* be automated. For example, Nexus should *not* judge whether a note’s title is well-phrased, or whether the right tags were chosen; those remain human decisions.

# Outstanding Decisions (Owner Input)
Several choices depend on user preference or project context:
- **Frontmatter fields:** Exactly which custom fields to adopt beyond `created`/`tags`. For example, do you want a standard `type:` or `status:` field? If so, what values?
- **Tag taxonomy:** Finalizing tag categories (e.g. `#project/*`, `#topic/*`) and their hierarchy is a convention decision.
- **Title vs. file sync:** Should the filename always match the title heading? Some users prefer a file name and separate `title:` property; others always use the filename as title. This choice affects use of H1 headers.
- **Citation style:** Whether to use inline Markdown links, footnotes, a citation plugin, or embedded BibTeX is up to you. The conventions above are flexible; decide on one consistent method.
- **Legacy notes to upgrade:** Decide if/when to retrofit old notes. For example, you might opt to add frontmatter to only certain categories of legacy notes.
- **Workflow integration:** How these conventions fit into existing tools (e.g. Nexus importer) may need tweaking. For instance, if Nexus expects a `created` field, you must choose a default date for legacy notes.

# Phased Adoption Roadmap
1. **Define & Communicate (0–1 month):** Finalize these conventions in writing and share with the team. Provide the above templates and examples.
2. **Template Deployment:** Install or create template snippets for new notes (Research vs Wiki) so users can easily start new notes with the correct frontmatter and headings. (For example, template hotkeys or Nexus import templates.) Emphasize using these templates from now on (Echoing a user’s advice to “start with templates”).
3. **Soft Rollout:** For the next period (e.g. 1–2 months), encourage using the new conventions in new notes. Periodically review random new notes for compliance and give feedback. Do *not* enforce in Nexus yet. Existing notes remain untouched.
4. **Tooling Support:** Update Nexus importer/parser to recognize the conventions (e.g. parse `created` date). Begin marking missing fields for manual completion. Optionally add a “lint” mode to flag minor deviations (YAML syntax, tag format).
5. **Secondary Migration (3–6 months):** Gradually convert or annotate legacy notes: when an old note is edited, prompt the author to add a frontmatter `created:` (perhaps based on file timestamp) and any relevant tags. This can be done by scripting (Nexus could suggest a create-date if absent) or manually. Continue to allow legacy style in untouched notes.
6. **Validation Phase:** Once most new notes comply, consider tightening rules. For example, make certain fields required (like `created:`) and have Nexus enforce them. Use Dataview or search queries to check repository compliance (e.g. “list notes missing a title or created date”).
7. **Maintenance and Training:** Update onboarding docs. Periodically review if the conventions meet needs; adjust tags or fields as projects evolve. Because this system is designed for low friction, strict enforcement is never goal—focus on *usefulness*.

Throughout, aim for a **durable, low-overhead** system: require only what tooling needs (dates, tags, syntax) and trust authors on content quality. As Obsidian’s own docs emphasize, frontmatter is meant for “small, atomic bits of information” – exactly what we’re using it for – while the bulk of note substance remains in the Markdown body.

# Sources

- Obsidian Help – *Properties (YAML frontmatter)*. Describes how to use `tags`, `aliases`, dates, and notes non-supported features (no nested YAML or Markdown in props).
- Obsidian Help – *Basic Syntax*. Explains internal wiki-links (`*Link*`) vs Markdown links.
- Ma, E. (2026). *Mastering PKM with Obsidian and AI*. Describes separate note types (journals, meeting notes, people, projects) and handling transcripts as input.
- ThreadRecall Labs (2025). *Export ChatGPT History to Obsidian*. Shows how AI conversation notes use frontmatter (source, topic, flags) and Obsidian callouts to structure transcripts.
- Ahrens, S. (2018). *How to Take Smart Notes* (via Forte Labs blog). Emphasizes one idea per note, and that permanent notes should cite sources fully.
- Andy Matuschak’s Working Notes (2020). Recommends atomic notes and strong titles (“Evergreen notes as APIs”).
- UIC Teaching (AtTheseCoordinates blog, 2017). Example of wiki-based literature notes with title, citation in text.
- Obsidian Forum – Zettelkasten templates (user posts). Show examples of frontmatter for literature vs permanent notes.
- Obsidian Forum – “Provide structure” (Edmund, 2022). Notes the importance of frontmatter and timestamps for consistency.
- Obsidian Forum – Naming advice. Andy Matuschak’s rule: titles should describe the whole note, be positive; use tags sparingly.

*Uncertainty:* Where evidence was sparse (e.g. exact tag format, level of required strictness), we opted for practical convention supported by Obsidian’s metadata rules and note-taking principles. The hybrid approach is our **recommendation** based on this evidence and inference about minimizing friction.
