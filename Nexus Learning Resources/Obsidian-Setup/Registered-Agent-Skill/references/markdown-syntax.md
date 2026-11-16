> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Obsidian Markdown Syntax Reference

> Condensed from Kepano's obsidian-markdown skill. Covers Obsidian-specific extensions only — standard Markdown (headings, bold, lists, tables, code blocks) is assumed knowledge.

## Wikilinks (Internal Links)

```markdown
[[Note Name]]                          Link to note
[[Note Name|Display Text]]             Custom display text
[[Note Name#Heading]]                  Link to heading
[[Note Name#^block-id]]                Link to block
[[#Heading in same note]]              Same-note heading link
```

**Block IDs:** Append `^block-id` to any paragraph:
```markdown
This paragraph can be linked to. ^my-block-id
```

For lists and quotes, place the block ID on a separate line after the block:
```markdown
> A quote block

^quote-id
```

**Rule:** Use `*wikilinks*` for notes within the vault (Obsidian tracks renames automatically). Use `[text](url)` for external URLs only.

## Embeds

Prefix any wikilink with `!` to embed its content inline:

```markdown
![[Note Name]]                         Embed full note
![[Note Name#Heading]]                 Embed section
![[image.png]]                         Embed image
![[image.png|300]]                     Embed image with width
![[document.pdf#page=3]]               Embed PDF page
![[audio.mp3]]                         Embed audio player
![[video.mp4]]                         Embed video player
![[MyBase.base]]                       Embed base view
![[MyBase.base#View Name]]             Embed specific base view
```

## Callouts

```markdown
> [!note]
> Basic callout.

> [!warning] Custom Title
> Callout with a custom title.

> [!faq]- Collapsed by default
> Foldable callout (- collapsed, + expanded).
```

**Common types:** `note`, `tip`, `warning`, `info`, `example`, `quote`, `bug`, `danger`, `success`, `failure`, `question`, `abstract`, `todo`.

**Aliases:** Some types have aliases (e.g., `hint` → `tip`, `caution` → `warning`, `error` → `danger`).

## Properties (Frontmatter)

```yaml
---
title: My Note
date: 2024-01-15
tags:
  - project
  - active
aliases:
  - Alternative Name
cssclasses:
  - custom-class
---
```

**Default properties:**
- `tags` — searchable labels (array of strings)
- `aliases` — alternative note names for link suggestions
- `cssclasses` — CSS classes for styling

**Property types:**
| Type | YAML Example | Description |
|------|------------|-------------|
| Text | `status: draft` | Single-line string |
| List | `tags: [a, b]` | Array of values |
| Number | `rating: 5` | Numeric value |
| Date | `date: 2024-01-15` | ISO date |
| DateTime | `created: 2024-01-15T10:00:00` | ISO datetime |
| Checkbox | `published: true` | Boolean |

## Tags

```markdown
#tag                    Inline tag
#nested/tag             Nested tag with hierarchy
```

**Rules:**
- Tags can contain letters, numbers (not as first character), underscores, hyphens, and forward slashes.
- Tags can also be defined in frontmatter under the `tags` property (preferred for multi-tag notes).
- Avoid spaces in tags — use hyphens or underscores instead.

## Comments

```markdown
This is visible %%but this is hidden%% text.

%%
This entire block is hidden in reading view.
%%
```

## Obsidian-Specific Formatting

```markdown
==Highlighted text==                   Highlight syntax
```

## Math (LaTeX)

```markdown
Inline: $e^{i\pi} + 1 = 0$

Block:
$$
\frac{a}{b} = c
$$
```

## Diagrams (Mermaid)

````markdown
```mermaid
graph TD
    A[Start] --> B{Decision}
    B -->|Yes| C[Do this]
    B -->|No| D[Do that]
```
````

To link Mermaid nodes to Obsidian notes, add `class NodeName internal-link;`.

## Footnotes

```markdown
Text with a footnote[^1].

[^1]: Footnote content.

Inline footnote.^[This is inline.]
```

## Complete Example

````markdown
---
title: Project Alpha
date: 2024-01-15
tags:
  - project
  - active
status: in-progress
---

# Project Alpha

This project aims to [[improve workflow]] using modern techniques.

> [!important] Key Deadline
> The first milestone is due on ==January 30th==.

## Tasks

- [x] Initial planning
- [ ] Development phase
  - [ ] Backend implementation
  - [ ] Frontend design

## Notes

The algorithm uses $O(n \log n)$ sorting. See [[Algorithm Notes#Sorting]] for details.

![[Architecture Diagram.png|600]]

Reviewed in [[Meeting Notes 2024-01-10#Decisions]].
````
