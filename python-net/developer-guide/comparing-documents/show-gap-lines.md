---
id: show-gap-lines
url: comparison/python-net/developer-guide/comparing-documents/show-gap-lines
title: Show Gap Lines Instead of Changes
linkTitle: Show gap lines
weight: 26
description: "Replace inserted and deleted content with empty gap lines to produce redacted-style diffs while preserving layout alignment using GroupDocs.Comparison for Python via .NET."
keywords: leave_gaps, gap lines, empty lines, redacted diff, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/show-gap-lines/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to show gap lines instead of changes in Python
    description: Step-by-step to show gap lines instead of changes in Python
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with a source path or stream.
      - name: Add target
        text: Add the target via add().
      - name: Configure options
        text: Set show_inserted_content = False, show_deleted_content = False, and leave_gaps = True.
      - name: Compare documents
        text: Call compare() with the options and a result path.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can leave inserted and deleted content out of the result, so that it holds only the text both documents share. With `leave_gaps = True`, a paragraph left out leaves an empty line where it was; words left out of a paragraph leave nothing. `leave_gaps` works only with `show_inserted_content` or `show_deleted_content` turned off: on its own it changes nothing. It is an option of `WordCompareOptions`, for Word documents, and works in a highlighted result (`display_mode = HIGHLIGHT`): in a result of Word revisions, the default of `WordCompareOptions`, the left-out content is there as revisions. `CompareOptions` still has `leave_gaps`, but .NET marks it obsolete there.

In the example, the supply agreement Northwind returned is compared with the one Harbor Lane sent. The result has neither version of a changed number, neither the added delivery window nor the removed late-cancellation charge, and empty lines where the callout's paragraphs were. `get_changes()` lists no changes when both kinds of content are left out.

## Example: Replace changes with gap lines

{{< tabs "show-gap-lines">}}
{{< tab "show_gap_lines.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def show_gap_lines():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT
        options.show_inserted_content = False
        options.show_deleted_content = False
        options.leave_gaps = True
        comparer.compare("./result.docx", options)

if __name__ == "__main__":
    show_gap_lines()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/show-gap-lines/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/show-gap-lines/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/show-gap-lines/show_gap_lines/result.docx)
{{< /tab >}}
{{< /tabs >}}

Use case: share the part of a document both versions agree on.

## When to use gap lines

Use gap lines when the result should show where whole paragraphs were added or removed, without their text. It does not hide that something changed inside a paragraph: the paragraph is simply shorter.

For full-content review use the default settings (`show_inserted_content = True`, `show_deleted_content = True`, `leave_gaps = False`).

## Related topics

- [Show revisions]({{< ref "comparison/python-net/developer-guide/comparing-documents/show-revisions" >}}) — another way to produce a "clean" result by hiding revision markers.
- [Customize changes styles]({{< ref "comparison/python-net/developer-guide/comparing-documents/customize-changes-styles" >}}) — full control over how visible changes look.
- [Get only summary page]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-only-summary-page" >}}) — the most extreme form of redacted output: counts only, no content at all.
