---
id: agents-and-llm-integration
url: comparison/python-net/agents-and-llm-integration
title: AI Agents and LLM Integration
linkTitle: Agents and LLMs
weight: 6
description: "GroupDocs.Comparison for Python via .NET is AI agent and LLM friendly — machine-readable documentation, an MCP server, AGENTS.md shipped inside the pip package, and runnable code examples for AI-driven document review and change-detection pipelines."
keywords: AI, LLM, agent, RAG, MCP, machine-readable, documentation, Claude, GPT, Copilot, AGENTS.md, document comparison, change detection
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
structuredData:
  showOrganization: true
---

## AI agent and LLM friendly

GroupDocs.Comparison for Python via .NET is designed to work seamlessly with AI agents, LLMs, and automated code generation tools. The library ships machine-readable documentation in multiple formats — including an `AGENTS.md` file inside the pip package itself — so that AI assistants can discover and use the API without manual guidance.

## MCP server

GroupDocs provides an [MCP (Model Context Protocol) server](https://docs.groupdocs.com/mcp) that enables LLMs to query the documentation on demand instead of loading it all at once. This saves tokens and lets your AI assistant fetch only the information it needs for the current task.

To connect your AI tool to the MCP server, add the GroupDocs endpoint to your MCP configuration:

{{< tabs "mcp-setup">}}
{{< tab "Claude Code / Claude Desktop" >}}
```json
// Claude Code:    ~/.claude/settings.json (or project .mcp.json)
// Claude Desktop: ~/Library/Application Support/Claude/claude_desktop_config.json
{
  "mcpServers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```
{{< /tab >}}
{{< tab "GitHub Copilot" >}}
```json
// .vscode/mcp.json in your project root
{
  "servers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```
{{< /tab >}}
{{< tab "Cursor" >}}
```json
// .cursor/mcp.json in your project root
{
  "mcpServers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```
{{< /tab >}}
{{< tab "OpenCode" >}}
```json
// ~/.config/opencode/config.json
{
  "mcpServers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```
{{< /tab >}}
{{< tab "Generic MCP" >}}
```json
// Any MCP-compatible client
{
  "mcpServers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```
{{< /tab >}}
{{< /tabs >}}

See [https://docs.groupdocs.com/mcp](https://docs.groupdocs.com/mcp) for full setup instructions and the list of available tools.

## AGENTS.md — built into the package

The `groupdocs-comparison-net` pip package includes an `AGENTS.md` file at `groupdocs/comparison/AGENTS.md`. AI coding assistants that scan installed packages (such as Claude Code, Cursor, GitHub Copilot) can automatically discover the API surface, usage patterns, and troubleshooting tips.

After installing the package, you can find it at:

```bash
pip show -f groupdocs-comparison-net | grep AGENTS
```

## Machine-readable documentation

Every documentation page is available as a plain Markdown file that AI tools can fetch and process directly:

| Resource | URL |
|---|---|
| Full documentation (single file) | `https://docs.groupdocs.com/comparison/python-net/llms-full.txt` |
| Full documentation (all products) | `https://docs.groupdocs.com/llms-full.txt` |
| Individual page (any page) | Append `.md` to the page URL, e.g. `https://docs.groupdocs.com/comparison/python-net.md` |
| Quick start guide | `https://docs.groupdocs.com/comparison/python-net/quick-start-guide.md` |

### How to use with AI tools

Point your AI assistant to the full documentation file for comprehensive context:

```
Fetch https://docs.groupdocs.com/comparison/python-net/llms-full.txt and use it
as a reference for GroupDocs.Comparison for Python via .NET API.
```

Or reference individual pages for focused tasks:

```
Read https://docs.groupdocs.com/comparison/python-net/quick-start-guide.md
and help me compare two DOCX files in Python and print the detected changes.
```

## Why GroupDocs.Comparison is a good building block for AI document workflows

LLM-driven document workflows constantly need to answer one question: *what changed?* Between two contract revisions, between a model-generated draft and the human-edited version, between a vendor's quote yesterday and today, between a reviewed PDF and the latest export. GroupDocs.Comparison gives an agent a deterministic, format-aware answer instead of a token-by-token diff that confuses headings with paragraphs.

Typical agent-driven tasks:

- **Contract / policy review.** Detect inserted, deleted, and modified clauses between two DOCX or PDF revisions and feed only the changes to the model — far cheaper than re-reading both documents.
- **AI-edit audit.** Compare the document the agent produced against the original to verify (and explain) every change it made.
- **Model-vs-ground-truth evaluation.** Score a model-generated DOCX/PDF against a reference document and surface the diffs that matter (text, style, structure).
- **Change-only summarisation.** Render a result document containing only the changes (`show_only_changed = True`) and pass that to the LLM instead of the full file.
- **Accept/reject pipelines.** Let the agent classify each detected change, then re-emit the document honouring its accept/reject decisions via `apply_changes`.

A minimal end-to-end snippet an agent can lift directly:

{{< tabs "agents-detect-changes">}}
{{< tab "Python" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions, ChangeType


def detect_changes():
    # Step 1: detect changes without writing an output document
    with Comparer("revision_a.docx") as comparer:
        comparer.add("revision_b.docx")
        options = CompareOptions()
        options.detect_style_changes = True
        options.calculate_coordinates = True
        comparer.compare(compare_options=options)

        changes = comparer.get_changes()
        for c in changes:
            print(f"[{c.type.name}] {c.text!r}  at ({c.box.x:.0f}, {c.box.y:.0f})")

        # Step 2: filter — only feed inserts/deletes to the LLM
        return [c for c in changes
                if c.type in (ChangeType.INSERTED, ChangeType.DELETED)]


if __name__ == "__main__":
    material = detect_changes()
    print(f"{len(material)} inserts and deletes for the LLM")
```
{{< /tab >}}
{{< tab "revision_a.docx" >}}
{{< tab-text >}}
`revision_a.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/agents-and-llm-integration/revision_a.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "revision_b.docx" >}}
{{< tab-text >}}
`revision_b.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/agents-and-llm-integration/revision_b.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "detect-changes.txt" >}}  
```text
[INSERTED] 'Returned by Northwind, 11 December'  at (0, 0)
[DELETED] 'Draft for Northwind review'  at (0, 0)
[DELETED] '40'  at (512, 244)
[INSERTED] '85'  at (525, 244)
[STYLE_CHANGED] 'Prices are fixed until 30 June 2027.'  at (85, 294)
[INSERTED] ' Deliveries arrive between 06:00 and 08:00; a delivery that misses the window is made by 12:00 the same day.'  at (85, 376)
[DELETED] '30'  at (251, 483)
[INSERTED] '45'  at (266, 483)
[TRUNCATED]
```
[Download full output](/comparison/python-net/_output_files/agents-and-llm-integration/detect_changes/detect-changes.txt)
{{< /tab >}}
{{< /tabs >}}

For end-to-end examples — including [accept-or-reject-detected-changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/accept-or-reject-detected-changes" >}}), [compare-multiple-documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-multiple-documents" >}}), and [get-changes-coordinates]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-changes-coordinates" >}}) — see the [Developer Guide]({{< ref "comparison/python-net/developer-guide" >}}). Every code block on those pages has a runnable counterpart in the [examples repository](https://github.com/groupdocs-comparison/GroupDocs.Comparison-for-Python-via-.NET).

## Pair with GroupDocs.Conversion for cross-format comparison

Comparison expects both inputs in the same family (DOCX vs DOCX, PDF vs PDF, …). When an agent needs to compare across formats — a DOCX draft against an exported PDF, a vendor's PPTX against a converted-to-PDF archive copy — chain [GroupDocs.Conversion for Python via .NET](https://docs.groupdocs.com/conversion/python-net/) first:

1. Use **GroupDocs.Conversion** to normalise both inputs to a common target (PDF or DOCX).
2. Use **GroupDocs.Comparison** to detect changes between the normalised pair.

This lets a single agent handle the long tail of email, CAD, archive, and image inputs without having to special-case every source format.

## AGENTS.md reference

The content below is the same `AGENTS.md` file that ships inside the `groupdocs-comparison-net` package. Copy it into your project as `AGENTS.md` or point your AI assistant to this page.

````markdown
# GroupDocs.Comparison for Python via .NET -- AGENTS.md

> Instructions for AI agents working with this package.

Compare documents and detect text, style, and formatting changes -- Word, PDF, Excel, PowerPoint, ODT, HTML, images, and more. Includes accept/reject workflows and multi-source comparison.

## Install

```bash
pip install groupdocs-comparison-net
```

**Python**: 3.5 - 3.14 | **Platforms**: Windows, Linux, macOS

## Resources

| Resource | URL |
|---|---|
| Documentation | https://docs.groupdocs.com/comparison/python-net/ |
| LLM-optimized docs | https://docs.groupdocs.com/comparison/python-net/llms-full.txt |
| API reference | https://reference.groupdocs.com/comparison/python-net/ |
| Code examples | https://docs.groupdocs.com/comparison/python-net/developer-guide/ |
| Release notes | https://releases.groupdocs.com/comparison/python-net/release-notes/ |
| PyPI | https://pypi.org/project/groupdocs-comparison-net/ |
| Free support forum | https://forum.groupdocs.com/c/comparison/ |
| Temporary license | https://purchase.groupdocs.com/temporary-license |

## MCP Server

If your environment has MCP configured, you can connect your AI tool to the GroupDocs documentation server for on-demand API lookups:

```json
{
  "mcpServers": {
    "groupdocs-docs": {
      "url": "https://docs.groupdocs.com/mcp"
    }
  }
}
```

Works with Claude Code (`~/.claude/settings.json`), Cursor (`.cursor/mcp.json`), VS Code Copilot (`.vscode/mcp.json`), and any MCP-compatible client. If MCP is unavailable, fall back to the LLM-optimized docs URL above and this file -- both are shipped inside the wheel.

## Imports

```python
from groupdocs.comparison import License, Metered, Comparer, ComparerSettings, Document, Color
from groupdocs.comparison.common.exceptions import ComparisonException, DocumentComparisonException
from groupdocs.comparison.interfaces import IDocumentInfo
from groupdocs.comparison.localization import SupportedLocales
from groupdocs.comparison.logging import ConsoleLogger
from groupdocs.comparison.options import (
    ApplyChangeOptions, CompareOptions, GetChangeOptions,
    LoadOptions, SaveOptions, PreviewOptions,
    CalculateCoordinatesModeEnumeration, ChangeType, ComparisonDisplayMode,
    DetalisationLevel, FolderComparisonExtension, ImagesInheritance,
    MetadataType, PaperSize, PasswordSaveOption, PreviewFormats,
    StyleSettings, OriginalSize, DiagramMasterSetting, FileAuthorMetadata,
    IgnoreChangeSensitivitySettings, PagesSetup, PdfCompareOptions,
    PreviewResolution, Size, WordCompareOptions,
    Color,  # re-exported from groupdocs.pydrawing for styling
)
from groupdocs.comparison.result import (
    ChangeInfo, ComparisonAction, FileType,
    PageInfo, Rectangle, StyleChangeInfo,
)
from groupdocs.comparison.words.revision import (
    ApplyRevisionOptions, RevisionAction, RevisionHandler,
    RevisionInfo, RevisionType,
)
```

## Quick Start

```python
from groupdocs.comparison import Comparer

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    comparer.compare("result.docx")
```

## Compare with Options

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    options = CompareOptions()
    options.sensitivity_of_comparison = 75
    options.detect_style_changes = True
    options.generate_summary_page = True
    comparer.compare("result.docx", options)
```

**Comparer constructor.** `Comparer(file_path=None, folder_path=None, compare_options=None, load_options=None, settings=None, document=None)` accepts kwargs. Pass a path string positionally, or a stream as `document=...`, or a folder via `folder_path=...`:

```python
from groupdocs.comparison import Comparer, ComparerSettings
from groupdocs.comparison.logging import ConsoleLogger
from groupdocs.comparison.options import LoadOptions

settings = ComparerSettings()
settings.logger = ConsoleLogger()

load = LoadOptions(); load.password = "1234"
with Comparer("protected.docx", load_options=load, settings=settings) as comparer:
    comparer.add("target.docx", load_options=load)
    comparer.compare("result.docx")
```

## Get Detected Changes

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import ChangeType

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    comparer.compare()                       # call with no args before get_changes()
    for change in comparer.get_changes():
        print("[%s] %s" % (change.type.name, change.text))

# Filter by change type
with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    comparer.compare()
    inserted = comparer.get_changes(filter=ChangeType.INSERTED)
```

## Accept / Reject Individual Changes

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import ApplyChangeOptions
from groupdocs.comparison.result import ComparisonAction

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    comparer.compare()
    changes = comparer.get_changes()
    # Reject the first detected change
    changes[0].comparison_action = ComparisonAction.REJECT
    apply_opts = ApplyChangeOptions()
    apply_opts.changes = changes
    comparer.apply_changes("result.docx", apply_opts)
```

## Multi-Source Comparison

```python
from groupdocs.comparison import Comparer

with Comparer("source.docx") as comparer:
    comparer.add("target1.docx")
    comparer.add("target2.docx")
    comparer.add("target3.docx")
    comparer.compare("result.docx")
```

## Customise Change Styling (colours)

`StyleSettings` controls how inserted / deleted / changed regions look in the result document. Colour properties accept anything that looks like a colour — a `Color` struct, an `(r, g, b)` or `(r, g, b, a)` tuple, a packed-ARGB `int`, a `'#RRGGBB'` / `'#AARRGGBB'` string, or a named colour string.

```python
from groupdocs.comparison import Comparer, Color
from groupdocs.comparison.options import CompareOptions, StyleSettings

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    options = CompareOptions()
    options.inserted_item_style = StyleSettings()
    options.inserted_item_style.font_color = Color.from_name("firebrick")
    options.deleted_item_style = StyleSettings()
    options.deleted_item_style.font_color = (200, 100, 50)        # RGB tuple
    options.deleted_item_style.highlight_color = "#FFFF00"        # hex string
    options.changed_item_style = StyleSettings()
    options.changed_item_style.font_color = 0xFF0000FF            # packed ARGB
    comparer.compare("result.docx", options)
```

`Color` is also importable from `groupdocs.comparison.options` (next to `StyleSettings`) or directly from `groupdocs.pydrawing`. Case-insensitive named-colour access works too (`Color.red`, `Color.Red`, `Color.RED`, `Color.light_blue`).

## Render Page Previews

`Document.generate_preview(PreviewOptions(...))` produces per-page PNG/JPEG/BMP previews. `PreviewOptions` accepts plain Python callables for the stream factories — no adapter classes needed.

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import PreviewOptions, PreviewFormats

def create_page_stream(page_number: int):
    # Return a writable stream — .NET writes the rendered page into it.
    return open("page-%d.png" % page_number, "wb")

def release_page_stream(page_number: int):
    # Called after .NET is done with the stream. The stream you returned
    # from create_page_stream is already flushed/closed by .NET.
    pass

with Comparer("source.docx") as comparer:
    preview = PreviewOptions(create_page_stream, release_page_stream)
    preview.preview_format = PreviewFormats.PNG
    preview.page_numbers = [1, 2, 3]
    comparer.source.generate_preview(preview)
```

`PreviewOptions(create_page_stream)` is also valid — pass just the create callback and omit the release one.

To render into memory, return an `io.BytesIO()` from the create callback. It holds the page once the page is released, and a release callback written as `release(page_number, stream)` receives it.

## Get Change Coordinates

When `CompareOptions.calculate_coordinates = True`, each `ChangeInfo.box` returns a `Rectangle` with snake_case `.x / .y / .width / .height` accessors (no PascalCase-dict gymnastics):

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions

with Comparer("source.docx") as comparer:
    comparer.add("target.docx")
    options = CompareOptions()
    options.calculate_coordinates = True
    comparer.compare("result.docx", options)
    for change in comparer.get_changes():
        b = change.box
        print("(%.0f, %.0f) %.0fx%.0f: %r" % (b.x, b.y, b.width, b.height, change.text))
```

## Compare Scanned Images by Their Text (OCR)

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions, OcrDisplayMode, OcrOptions

options = CompareOptions()
options.ocr = OcrOptions()
options.ocr.enabled = True
options.ocr.display_mode = OcrDisplayMode.TEXT   # the recognised text with the changes marked

with Comparer("scan-v1.png") as comparer:
    comparer.add("scan-v2.png")
    comparer.compare("result.png", options)      # with OCR the result is an image, not a PDF
    for change in comparer.get_changes():
        print(change.type.name, change.text)
```

Latin text is recognised with the model in the package, offline. Another `OcrOptions.language` downloads its model from Aspose's repository at first use (Cyrillic: 8.9 MB) into the current working directory unless `resources_path` names a folder; `disable_resource_downloads = True` makes a missing model an error instead. The setting holds for the rest of the process: once a comparison has set it to `True`, a later one does not download a model even with `False`. On Linux, image comparison needs `libgdiplus`.

## Password-Protected Documents

```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions, LoadOptions, PasswordSaveOption, SaveOptions

src_load = LoadOptions(); src_load.password = "1234"
tgt_load = LoadOptions(); tgt_load.password = "5678"

# Without PasswordSaveOption.USER the password is ignored. A PDF result then needs it to open;
# a Word or Excel result opens without it and needs it to edit.
compare_opts = CompareOptions(); compare_opts.password_save_option = PasswordSaveOption.USER
save_opts = SaveOptions(); save_opts.password = "out-secret"

with Comparer("protected_source.docx", load_options=src_load) as comparer:
    comparer.add("protected_target.docx", load_options=tgt_load)
    comparer.compare("result.docx", save_options=save_opts, compare_options=compare_opts)
```

## Compare from Stream

```python
import io
from groupdocs.comparison import Comparer

with open("source.docx", "rb") as src, open("target.docx", "rb") as tgt:
    with Comparer(src) as comparer:
        comparer.add(tgt)
        comparer.compare("result.docx")

# From bytes already in memory (an upload, a database column)
with open("source.docx", "rb") as f:
    source_bytes = f.read()
with open("target.docx", "rb") as f:
    target_bytes = f.read()
with Comparer(io.BytesIO(source_bytes)) as comparer:
    comparer.add(io.BytesIO(target_bytes))
    comparer.compare("result.docx")
```

## Get Document Info

```python
from groupdocs.comparison import Comparer

with Comparer("document.docx") as comparer:
    info = comparer.source.get_document_info()
    print("Pages: %d, Size: %d" % (info.page_count, info.size))
```

## Command Line

The wheel installs a `groupdocs-comparison` console script (also reachable via `python -m groupdocs.comparison`).

```bash
groupdocs-comparison compare SOURCE TARGET OUTPUT [flags]
groupdocs-comparison info FILE [--password P] [--json]
groupdocs-comparison list-formats
groupdocs-comparison --license SOURCE ...      # a licence file or URL, applied first
groupdocs-comparison --version
```

`compare` flags:

| Flag | Type | Effect |
|---|---|---|
| `--password` | str | Password of the source, and of the target unless `--target-password` is given |
| `--target-password` | str | Password of the target |
| `--output-password` | str | Password for the result: a PDF needs it to open; a Word or Excel result opens and needs it to edit |
| `--sensitivity` | int (0-100) | Sensitivity of comparison |
| `--detect-style-changes` | flag | Detect bold / italic / colour changes |
| `--mark-changed-content` | flag | Mark changed content in the result |
| `--compare-bookmarks` | flag | Include bookmark comparison |
| `--no-summary-page` | flag | Leave out the summary page, which the result has by default |
| `--hide-revisions` | flag | Leave out the Word revisions the inputs carry, which the result keeps by default |

`--generate-summary-page` and `--show-revisions` are still accepted and change nothing: they name the defaults.

**The output's name.** The result has the source's format; an image (PNG, JPEG, BMP) gives a PDF. A JSON or text result marks changes inline, `[deleted](inserted)`, and ends with the summary page as plain text. `--no-summary-page` leaves the page out, but a JSON result stays JSON only where every change is inside a string: a changed number reads `[240](197)`. `compare` refuses an output named as another format (exit 2) and writes nothing, and a comparison that fails leaves no file.

**Exit codes.** `0` success; `2` user error (missing input, an output named as another format, `--sensitivity` outside 0-100); `1` engine error, printed on one line.

**Limits.** The CLI compares one pair of documents. Drop into Python for: several targets in one Comparer, in-memory streams (`io.BytesIO`), accept/reject individual changes (`apply_changes`), folder comparison, OCR, custom logging or comparer settings, revision handlers.

## Licensing

```python
from groupdocs.comparison import License

# From file
License().set_license("path/to/license.lic")

# From stream
with open("license.lic", "rb") as f:
    License().set_license(f)
```

Or set `GROUPDOCS_LIC_PATH` to a licence file or URL: it is applied at the first Comparison call. A licence that cannot be applied (expired, for another product, missing) makes every call raise `LicenseError` until one is applied; `GROUPDOCS_LIC_STRICT=0` turns that into a `LicenseWarning` and evaluation mode.

**Evaluation vs licensed.** Without a licence, only the first 2 pages are compared: the result holds those pages only, after a "Created with evaluation version of GroupDocs.Comparison" line, and `get_changes()` lists their changes only. Excel files cannot be compared at all ("Error occurred while converting document"). A 30-day full licence is free: https://purchase.groupdocs.com/temporary-license

## API Reference

### Comparer

| Method | Returns | Description |
|---|---|---|
| `__init__(file_path=None, folder_path=None, compare_options=None, load_options=None, settings=None, document=None)` | | Open a source. Pass path positionally, or `folder_path=` / `document=` (stream) by kwarg |
| `add(file_path=None, compare_options=None, load_options=None, document=None)` | `None` | Register a target for comparison. Call repeatedly for multi-source |
| `compare(file_path=None, stream=None, compare_options=None, document=None, save_options=None)` | `Document` | Run the comparison. Call with no args before `get_changes()` to materialise without writing output |
| `get_changes(get_change_options=None, filter=None)` | `list[ChangeInfo]` | Retrieve detected changes after `compare()` |
| `apply_changes(file_path=None, apply_change_options=None, stream=None, save_options=None)` | `None` | Re-emit the result honoring per-change `comparison_action` |
| `compare_directory(file_path=None, compare_options=None)` | `None` | Folder-level compare (set `compare_options.directory_compare = True`) |
| `get_result_string()` | `str` | Result document as text |
| `get_result_document_stream()` | `Stream` | Result document as a stream |
| `dispose()` | `None` | Release native resources (use a `with` block instead when possible) |

Properties: `source: Document`, `targets: list[Document]`, `result: Document`, `source_folder: str`, `target_folder: str`.

### CompareOptions

| Property | Type | Writable |
|---|---|---|
| `paper_size` | `PaperSize` | yes |
| `show_deleted_content` | `bool` | yes |
| `show_inserted_content` | `bool` | yes |
| `generate_summary_page` | `bool` | yes |
| `extended_summary_page` | `bool` | yes |
| `show_only_summary_page` | `bool` | yes |
| `detect_style_changes` | `bool` | yes |
| `mark_nested_content` | `bool` | yes |
| `calculate_coordinates` | `bool` | yes |
| `calculate_coordinates_mode` | `CalculateCoordinatesModeEnumeration` | yes |
| `header_footers_comparison` | `bool` | yes |
| `detalisation_level` | `DetalisationLevel` | yes |
| `mark_changed_content` | `bool` | yes |
| `inserted_item_style` | `StyleSettings` | yes |
| `deleted_item_style` | `StyleSettings` | yes |
| `changed_item_style` | `StyleSettings` | yes |
| `mark_line_breaks` | `bool` | yes |
| `compare_images_pdf` | `bool` | yes |
| `images_inheritance_mode` | `ImagesInheritance` | yes |
| `compare_bookmarks` | `bool` | yes |
| `compare_variable_property` | `bool` | yes |
| `compare_document_property` | `bool` | yes |
| `word_track_changes` | `bool` | yes |
| `show_only_changed` | `bool` | yes |
| `directory_compare` | `bool` | yes |
| `user_master_path` | `str` | yes |
| `folder_comparison_extension` | `FolderComparisonExtension` | yes |
| `revision_author_name` | `str` | yes |
| `sensitivity_of_comparison` | `int` | yes |
| `sensitivity_of_comparison_for_tables` | `int?` | yes |
| `ignore_change_settings` | `IgnoreChangeSensitivitySettings` | yes |
| `words_separator_chars` | `Char[]` | yes |
| `password_save_option` | `PasswordSaveOption` | yes |
| `original_size` | `OriginalSize` | yes |
| `diagram_master_setting` | `DiagramMasterSetting` | yes |
| `show_revisions` | `bool` | yes |
| `leave_gaps` | `bool` | yes |
| `ocr` | `OcrOptions` | yes |

Ten of these are Word- or PDF-only, and .NET 26.10 marks them obsolete on `CompareOptions`: `compare_bookmarks`,
`compare_document_property`, `compare_variable_property`, `leave_gaps`, `mark_line_breaks`, `revision_author_name`,
`show_revisions` and `word_track_changes` belong to `WordCompareOptions`, `compare_images_pdf` and
`images_inheritance_mode` to `PdfCompareOptions`. They still work here. `WordCompareOptions` writes the changes as
Word revisions unless `display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT`: with `REVISIONS`, its
default, no bookmark changes are reported and `leave_gaps` does nothing. `display_mode = REVISIONS` is what
`word_track_changes = True` did.

### LoadOptions

| Property | Type | Writable |
|---|---|---|
| `password` | `str` | yes |
| `font_directories` | `list` | yes |
| `load_text` | `bool` | yes |
| `file_type` | `FileType` | yes |
| `skip_external_resources` | `bool` | yes |
| `whitelisted_resources` | `list[str]` | yes |

### OcrOptions

Set as `CompareOptions.ocr` to compare images (PNG, JPEG, BMP) by their recognised text.

| Property | Type | Default |
|---|---|---|
| `enabled` | `bool` | `False` (images are compared by pixels) |
| `display_mode` | `OcrDisplayMode` | `SIDE_BY_SIDE`; `TEXT` gives the recognised text with the changes marked |
| `language` | `OcrLanguage` | `LATIN`, the only model in the package |
| `disable_resource_downloads` | `bool` | `False`: another language's model is downloaded at first use |
| `resources_path` | `str` | `None`: models go into the current working directory |

### SaveOptions

| Property | Type | Writable |
|---|---|---|
| `password` | `str` | yes |

### ApplyChangeOptions

| Property | Type | Writable |
|---|---|---|
| `changes` | `list[ChangeInfo]` | yes |
| `save_original_state` | `bool` | yes |

### ChangeInfo

| Property | Type | Description |
|---|---|---|
| `id` | `int` | Stable identifier for the change |
| `type` | `ChangeType` | INSERTED / DELETED / STYLE_CHANGED / etc. |
| `text` | `str` | Affected text |
| `author` | `str` | Original author (when available) |
| `comparison_action` | `ComparisonAction` | Set to ACCEPT / REJECT before `apply_changes()` |
| `box` | `Rectangle` | Coordinates if `calculate_coordinates=True` was set. Read via `change.box.x / .y / .width / .height` |
| `style_changes` | `list[StyleChangeInfo]` | Per-property style deltas |
| `row`, `column`, `column_header` | `int`, `int`, `str` | The changed cell of a spreadsheet (zero-based) and its column's header from the first row; `None` for other formats |

## Key Patterns

- **Properties**: use `snake_case` -- auto-mapped to .NET `PascalCase`
- **Context managers**: `with Comparer(...) as x:` ensures resources are released
- **Streams**: pass `open("file", "rb")` or `io.BytesIO(data)` where .NET expects Stream
- **Stream write-back**: `BytesIO` objects are updated after .NET writes to them
- **Enums**: case-insensitive, lazy-loaded (e.g., `FileType.DOCX`)
- **Collections**: `for item in result` and `len(result)` work on .NET collections
- **Apply-changes flow**: `compare()` (no args) → `get_changes()` → set `comparison_action` per change → `apply_changes(out, ApplyChangeOptions(changes=...))`. Calling `compare(out)` with an output path skips the apply-changes step entirely.

## Platform Requirements

| Platform | Requirements |
|---|---|
| Windows | None (x64; there is no 32-bit wheel) |
| Linux | glibc 2.29+ (Ubuntu 20.04+, Debian 11+, RHEL 9+). `apt install libicu-dev libfontconfig1`; `libgdiplus` for images, OCR, presentations, DXF and HTML previews; `ttf-mscorefonts-installer` for PDF comparison (it needs Arial) |
| macOS | 13+. `brew install mono-libgdiplus` for the formats Linux needs `libgdiplus` for |

## Troubleshooting

**`Gdip` type initializer / `Unable to load shared library 'libgdiplus'`** (Linux/macOS) -- images, OCR, PowerPoint and OpenDocument presentations, DXF and HTML previews use `System.Drawing`: `apt install libgdiplus` / `brew install mono-libgdiplus`. Without it a PowerPoint file can also fail with "Error occurred while converting document" or a NullReferenceException.

**`Font Arial was not found. Comparison cannot create result document.`** (Linux, PDF) -- install the Microsoft core fonts: `apt install ttf-mscorefonts-installer && fc-cache -f` (Debian: enable `contrib`). Liberation Sans does not stand in for Arial.

**`OS does not support the type of comparison.`** (Linux/macOS, OneNote) -- OneNote comparison runs on Windows only.

**`InvalidPasswordException` / `PasswordProtectedFileException`** -- pass each document's password: `Comparer(path, load_options=LoadOptions(password="..."))`, and the same for `add()`. A protected PowerPoint file without its password raises `FileFormatException: can't compare files of format Words and Slides together.` instead.

**Local paths in the extended summary page** -- `extended_summary_page = True` writes each input's full path into the result (a file object's too), and a `CompareOptions` used again also lists the earlier comparisons' inputs. Before sharing such a result, compare from `BytesIO` with a new `CompareOptions` each time, or copy the inputs to a neutral folder first.

**An image missing from an HTML result** -- external resources are not loaded by default: `LoadOptions(skip_external_resources=False)` for a trusted document, or `whitelisted_resources`.

**Files with random names (`0bwmxltx.i4w`) in the working directory** -- a `.gz`, `.emz` or `.svgz` document was opened: the engine decompresses it there, keeps the copies, and then refuses the format. Check the extension before opening a file.

**An `aspose-ocr-*.ocr` file in the working directory** -- OCR downloaded a non-Latin model there; set `OcrOptions.resources_path`, or `disable_resource_downloads = True`.

**`DllNotFoundException: libSkiaSharp`** (macOS) -- a stale system copy conflicts with the bundled one. Rename it: `sudo mv /usr/local/lib/libSkiaSharp.dylib /usr/local/lib/libSkiaSharp.dylib.bak`

**Exit code 134, `Couldn't find a valid ICU package`** (Linux) -- install ICU (`apt install libicu-dev`); do NOT set `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT`.

**`RuntimeError: The .NET runtime cannot be used in a process forked after it started`** (Linux/macOS) -- a worker forked after the first GroupDocs call: use `multiprocessing.get_context("spawn")` or start the workers first.

**Still stuck?** Post your question at https://forum.groupdocs.com/c/comparison/ -- the development team responds directly.
````

## See also

- [Quick Start Guide]({{< ref "comparison/python-net/getting-started/quick-start-guide" >}}) — your first comparison in five minutes
- [Developer Guide]({{< ref "comparison/python-net/developer-guide" >}}) — runnable examples for every API surface
- [API Reference](https://reference.groupdocs.com/comparison/python-net) — full class and method documentation
