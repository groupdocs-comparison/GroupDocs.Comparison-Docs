---
id: product-overview
url: comparison/python-net/product-overview
title: GroupDocs.Comparison for Python via .NET Overview
linkTitle: Product overview
weight: 1
description: "GroupDocs.Comparison for Python via .NET compares 50+ document formats — DOCX, PDF, XLSX, PPTX, images, AutoCAD, source code — detecting text, style, and formatting changes at paragraph, word, and character level with accept/reject workflows, multi-source compare, and AI-pipeline-friendly change extraction."
keywords: comparison, compare, diff, document comparison, PDF, DOCX, XLSX, PPTX, image, AutoCAD, python, LLM, RAG, change detection, accept reject
productName: GroupDocs.Comparison for Python via .NET
toc: true
aliases:
    - /comparison/python-net/groupdocs-comparison-overview/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison Tool
    description: Compare PDF, Word, Excel, PowerPoint, AutoCAD, image, and source code files. Accept or reject changes, extract document information, and generate comparison reports.
    productCode: comparison
    productPlatform: python-net
---

## What is GroupDocs.Comparison?

GroupDocs.Comparison for Python via .NET is a native Python library that compares **50+ document formats** — DOCX, PDF, XLSX, PPTX, OpenDocument, AutoCAD, images, HTML, and source code — and reports the differences at paragraph, word, and character level, including style and formatting changes. It runs entirely on-premise, requires no Microsoft Office installation, and ships as a pre-built wheel on Windows, Linux, and macOS.

Typical uses include:

- **Contract and policy review** — surface inserted, deleted, and modified clauses between two DOCX or PDF revisions and route only the changed regions to reviewers (or to an LLM) instead of re-reading both documents.
- **Editorial accept/reject workflows** — classify each detected change, then re-emit the document honouring the decisions via `apply_changes`.
- **AI-edit audit** — compare the document an agent produced against the original to verify and explain every change it made. See [Agents and LLM Integration]({{< ref "comparison/python-net/agents-and-llm-integration" >}}) for the full pipeline.
- **Version-control review** — diff two exports of a non-text-friendly format (PPTX, XLSX, DWG) without flattening the binary.
- **Multi-source consolidation** — diff one source against many targets in a single pass to spot which downstream copy drifted from the canonical version.

## Key Capabilities

| Capability | Description |
|---|---|
| **50+ comparison formats** | DOCX, PDF, XLSX, PPTX, ODT, HTML, images, AutoCAD, source code, and more. See [supported formats]({{< ref "comparison/python-net/getting-started/supported-document-formats" >}}). |
| **Granular change detection** | [Paragraph, word, and character-level diffs]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-documents" >}}) — including style, formatting, and structural changes. |
| **Inspect detected changes** | [Iterate `ChangeInfo` objects]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-list-of-changes" >}}) — type (INSERTED / DELETED / STYLE_CHANGED), text, author, and style deltas — without writing an output file. |
| **Accept / reject workflows** | [Per-change ACCEPT / REJECT decisions]({{< ref "comparison/python-net/developer-guide/comparing-documents/accept-or-reject-detected-changes" >}}) re-emitted via `apply_changes`. |
| **Multi-source comparison** | [Diff one source against multiple targets]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-multiple-documents" >}}) in a single `Comparer`. |
| **Folder comparison** | [Compare entire directories]({{< ref "comparison/python-net/developer-guide/compare-folders" >}}) with the folder-compare mode. |
| **Change coordinates** | [Get the `Rectangle` (x / y / width / height) of every detected change]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-changes-coordinates" >}}) for overlay rendering. |
| **Custom change styling** | [Style inserted / deleted / changed regions]({{< ref "comparison/python-net/developer-guide/comparing-documents/customize-changes-styles" >}}) with `Color`, RGB tuples, hex strings, or named colours. |
| **Summary pages** | [Append a summary]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-only-summary-page" >}}) with change statistics, or emit a summary-only result. |
| **Password-protected documents** | [Open protected DOCX / PDF / XLSX]({{< ref "comparison/python-net/developer-guide/loading-documents/load-password-protected-documents" >}}) via `LoadOptions.password`, and [protect the result]({{< ref "comparison/python-net/developer-guide/saving-results/set-password-for-resultant-document" >}}) via `SaveOptions.password`. |
| **Streams** | Load input from file-like objects (`open(..., "rb")` or `io.BytesIO`) — handy for cloud blobs and HTTP bodies. |
| **Document inspection** | [Read format, page count, and size]({{< ref "comparison/python-net/developer-guide/getting-document-info" >}}) without running a comparison. |
| **Logging and diagnostics** | [Wire `ConsoleLogger`]({{< ref "comparison/python-net/developer-guide/logging-and-diagnostics" >}}) through `ComparerSettings` for production traces. |
| **On-premise** | No cloud calls, no Microsoft Office install, no network traffic. |

## Quick Example

The examples compare the supply agreement Harbor Lane sent to Northwind with the copy Northwind returned.

{{< tabs "product-overview-compare" >}}
{{< tab "compare_documents.py" >}}
```python
from groupdocs.comparison import Comparer


def compare_documents():
    """Compare two versions of a DOCX and write the result with the changes marked."""
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        comparer.compare("./result.docx")


if __name__ == "__main__":
    compare_documents()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/product-overview/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/product-overview/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/product-overview/compare_documents/result.docx)
{{< /tab >}}
{{< /tabs >}}

The same documents, each protected with its own password, compared with style detection on: the result lists one more change, a sentence made bold.

{{< tabs "product-overview-compare-protected" >}}
{{< tab "compare_protected_documents.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions, LoadOptions


def compare_protected_documents():
    # Each document has its own password
    source_load = LoadOptions()
    source_load.password = "1234"
    target_load = LoadOptions()
    target_load.password = "5678"

    with Comparer("./protected_source.docx", load_options=source_load) as comparer:
        comparer.add("./protected_target.docx", load_options=target_load)
        options = CompareOptions()
        options.detect_style_changes = True
        comparer.compare("./result.docx", options)
        for change in comparer.get_changes():
            print(f"{change.type.name:<13} {change.text.strip()}")


if __name__ == "__main__":
    compare_protected_documents()
```
{{< /tab >}}
{{< tab "protected_source.docx" >}}
{{< tab-text >}}
`protected_source.docx` is the source file used in this example, protected with the password `1234`. Click [here](/comparison/python-net/_sample_files/product-overview/protected_source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "protected_target.docx" >}}
{{< tab-text >}}
`protected_target.docx` is the target file used in this example, protected with the password `5678`. Click [here](/comparison/python-net/_sample_files/product-overview/protected_target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/product-overview/compare_protected_documents/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Where to next

1. **Install the package** — [Installation]({{< ref "comparison/python-net/getting-started/installation" >}}) walks through PyPI installation for Windows, Linux, and macOS.
2. **Run your first comparison** — [Quick Start Guide]({{< ref "comparison/python-net/getting-started/quick-start-guide" >}}) compares two DOCX files in five minutes.
3. **Explore the examples** — [Running Examples]({{< ref "comparison/python-net/getting-started/how-to-run-examples" >}}) clones the runnable repository and runs every documented scenario locally.
4. **Use it in depth** — the [Developer Guide]({{< ref "comparison/python-net/developer-guide" >}}) covers loading, comparing, accepting/rejecting changes, multi-source, folder compare, summary pages, and logging.
5. **Plug it into AI pipelines** — [Agents and LLM Integration]({{< ref "comparison/python-net/agents-and-llm-integration" >}}) explains the MCP server, `AGENTS.md`, and how to use Comparison as the change-detection step in agent workflows.
