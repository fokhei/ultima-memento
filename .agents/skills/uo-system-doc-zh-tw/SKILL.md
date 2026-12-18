---
name: uo-system-doc-zh-tw
description: >-
  Creates Traditional Chinese (繁體中文) Markdown reference guides for in-game systems
  (such as magic schools, spellbooks, abilities, or item collections) in this Ultima
  Memento / Ruins & Riches workspace. Use when the user asks to document or generate
  a Traditional Chinese Markdown overview and table from `World\Source` scripts.
---

# Traditional Chinese Game System Documentation (`uo-system-doc-zh-tw`)

Use this workflow to generate concise, accurate Traditional Chinese (繁體中文) Markdown guides for in-game systems from `World\Source`.

## Workflow

### 1. Locate & Extract Source Data
1. Inspect the target directory in `World\Source` to find:
   - **Overview / Lore / Help text**: Look for `DefaultDescription`, `*Gump.cs` help/info pages, or `*Bag.cs` help tabs that explain how the system works in-game.
   - **Canonical ordering**: Check provider lists, gump page layouts, or registries (e.g., `*Provider.cs`, `*Gump.cs`) to determine the natural order of entries.
   - **All entries**: If the system spans many files, run a PowerShell script to extract every entry's `Name`, `Description`, `ID`, and related metadata into a temporary CSV under the scratch directory so no entry is skipped or misquoted.
2. Verify exact English names for referenced items, skills, attributes, NPCs, creatures, and UI terms directly from the C# source files—never guess class or item names from memory.

### 2. Structure the Markdown Document
Unless the user requests additional sections, keep the document minimal and focused:
1. **Title**: `# <中文系統名稱> (<English System Name>)`
2. **One Introduction Paragraph (一段簡介)**: Synthesize and translate the in-game book/gump/help text into a single, cohesive Traditional Chinese paragraph explaining the system's purpose, prerequisites, consumables/materials, and core mechanics.
3. **One Table (單一表格)**: Include every entry in a single two-column Markdown table:

```markdown
| 名字 | 說明 |
| --- | --- |
| **中文名稱 (English Name)** | 繁體中文說明內容... |
```

### 3. Formatting & Terminology Rules
- **Language**: Use Traditional Chinese (繁體中文) throughout.
- **Bilingual Bold Terms**: Whenever the introduction or table description references an in-game noun (items, reagents, skills, stats, NPCs, creatures, enchantments, UI panels, or related spells), keep both Chinese and English and wrap them in bold:
  - Format: `**中文 (English)**` (do not place spaces immediately inside `**...**`, so CommonMark renders bold reliably).
  - Never place two bold spans back-to-back as `****`; separate them with a space (e.g., `**小惡魔 (Fiendish Imp)** **蘭佩爾斯蒂爾茨金 (Rumpelstiltskin)**`) or combine them into one bold span.
- **Table Safety**: Escape any literal `|` inside descriptions and keep each row on a single line.

### 4. Output & Validation
1. Save the Markdown file at the path requested by the user (or `<SystemName>.md` at the workspace root if no path was specified).
2. Verify that the number of data rows in the table matches the exact count of entries found in `World\Source`.
3. Check the rendered Markdown structure (single intro paragraph, clean `| 名字 | 說明 |` header, no broken `****` markers).
