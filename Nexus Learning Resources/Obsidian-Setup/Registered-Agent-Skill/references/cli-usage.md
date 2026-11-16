> **Learning reference (November 2026):** Selected from a larger personal vault. This source or synthesis is a historical reading example, not evidence that a proposed feature is deployed. Topics outside this sample are italicized instead of linked. Verify dated claims and cited sources before relying on them.

# Obsidian CLI Usage

Use the `obsidian` CLI to interact with a **running** Obsidian instance.

**Binary:** `Obsidian.com` (not `Obsidian.exe`). The wrapper is at `~/.local/bin/obsidian.cmd`.

---

## Syntax

**Parameters** take a value with `=`:

```bash
obsidian create name="My Note" content="Hello world"
```

**Flags** are boolean switches with no value:

```bash
obsidian create name="My Note" silent overwrite
```

For multiline content use `\n` for newline and `\t` for tab.

---

## File Targeting

Many commands accept `file` or `path` to target a file. Without either, the active file is used.

- `file=<name>` — resolves like a wikilink (name only, no path or extension needed)
- `path=<path>` — exact path from vault root, e.g. `folder/note.md`

---

## Vault Targeting

Commands target the most recently focused vault by default. Use `vault=<name>` as the **first** parameter to target a specific vault:

```bash
obsidian vault="My Vault" search query="test"
```

---

## Common Patterns

### Read and write notes

```bash
obsidian read file="My Note"
obsidian create name="New Note" content="# Hello" template="Template" silent
obsidian append file="My Note" content="New line"
obsidian prepend file="My Note" content="Prefix line"
obsidian move file="Old Name" path="folder/New Name.md"
obsidian delete file="My Note"  # sends to trash, not permanent
```

### Search and metadata

```bash
obsidian search query="search term" limit=10
obsidian search query="status:done" format=json matches
obsidian tags sort=count counts
obsidian tasks daily todo
obsidian backlinks file="My Note"
obsidian orphans
obsidian deadends
obsidian unresolved
obsidian properties file="My Note" format=tsv
obsidian property:set name="status" value="done" file="My Note"
```

### Daily notes

```bash
obsidian daily:read
obsidian daily:append content="- [ ] New task"
obsidian daily:prepend content="# Morning review"
```

### Vault diagnostics

```bash
obsidian vault
obsidian files folder=Wiki total
obsidian folders
obsidian wordcount
obsidian recents limit=10
```

### Advanced: list formatting

```bash
obsidian files folder="Daily Notes" format=json
obsidian tasks all format=json
obsidian tags all format=tsv
```

---

## Plugin Development

### Develop/test cycle

After making code changes to a plugin or theme, follow this workflow:

1. **Reload** the plugin to pick up changes:
   ```bash
   obsidian plugin:reload id=my-plugin
   ```
2. **Check for errors** — if errors appear, fix and repeat from step 1:
   ```bash
   obsidian dev:errors
   ```
3. **Verify visually** with a screenshot or DOM inspection:
   ```bash
   obsidian dev:screenshot path=screenshot.png
   obsidian dev:dom selector=".workspace-leaf" text
   ```
4. **Check console output** for warnings or unexpected logs:
   ```bash
   obsidian dev:console level=error
   ```

### Additional developer commands

Run JavaScript in the app context:

```bash
obsidian eval code="app.vault.getFiles().length"
```

Inspect CSS values:

```bash
obsidian dev:css selector=".workspace-leaf" prop=background-color
```

Toggle mobile emulation:

```bash
obsidian dev:mobile on
```

---

## Tips

- Use `--copy` on any command to copy output to clipboard.
- Use `silent` to prevent files from opening.
- Use `total` on list commands to get a count instead of a full list.
- Use `format=json` for structured output you can parse programmatically.

For the full command list, run `obsidian help`.
