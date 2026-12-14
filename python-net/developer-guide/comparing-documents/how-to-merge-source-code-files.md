---
id: how-to-merge-source-code-files
url: comparison/python-net/developer-guide/comparing-documents/how-to-merge-source-code-files
title: How to Merge Source Code Files
linkTitle: Merge source code files
weight: 25
description: "Selectively accept or reject detected changes to merge two versions of a source code file using GroupDocs.Comparison for Python via .NET."
keywords: merge code, accept changes, reject changes, apply changes, ComparisonAction, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/how-to-merge-source-code-files/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to merge source code files in Python
    description: Learn how to merge source code files in Python step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with the source code file path.
      - name: Add target
        text: Add the target source code file.
      - name: Compare and get changes
        text: Call compare() then get_changes().
      - name: Accept or reject each change
        text: Set comparison_action on each ChangeInfo to ACCEPT or REJECT.
      - name: Apply changes
        text: Call apply_changes() with ApplyChangeOptions(changes=...) to produce the merged file.
---

GroupDocs.Comparison can merge two versions of a source code file. Each change `get_changes()` returns is a `ChangeInfo`: set its `comparison_action` to `ComparisonAction.ACCEPT` to apply it, or to `ComparisonAction.REJECT` to leave the source as it was there, then call `apply_changes()` to write the merged file.

## Steps to apply or reject changes

1. Instantiate `Comparer` with the source document path or stream.
2. Call `add()` with the target document.
3. Call `compare()` with `generate_summary_page = False`. With the summary page (the default), the merged file ends with the summary's text, "SOURCE AND TARGET FILES ARE EQUAL", which is not code.
4. Call `get_changes()` to retrieve the change collection.
5. Set `comparison_action` on each change to `ComparisonAction.ACCEPT` or `ComparisonAction.REJECT`.
6. Call `apply_changes()` with `ApplyChangeOptions(changes=...)` to produce the merged file.

## Example scenario

The dock's `LabelPrinter` class came back from review with two edits: its summary names the warehouse system, and `PrintCaseLabel` is gone. Dock 2 still prints case labels, so the merge takes what the target adds and keeps what it deletes: insertions are accepted and deletions rejected.

## Example: Merge two source code files

{{< tabs "merge-source-code">}}
{{< tab "merge_source_code_files.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import ApplyChangeOptions, ChangeType, CompareOptions
from groupdocs.comparison.result import ComparisonAction

def merge_source_code_files():
    with Comparer("./source.cs") as comparer:
        comparer.add("./target.cs")
        options = CompareOptions()
        options.generate_summary_page = False
        comparer.compare(compare_options=options)
        changes = comparer.get_changes()

        # Take what the target adds, keep what it deletes
        for change in changes:
            keep = change.type == ChangeType.DELETED
            change.comparison_action = ComparisonAction.REJECT if keep else ComparisonAction.ACCEPT
            print(f"{change.comparison_action.name:<6} {change.type.name:<8} {change.text.strip()!r}")

        with open("./result.cs", "wb") as result_file:
            comparer.apply_changes(result_file, ApplyChangeOptions(changes=changes))

if __name__ == "__main__":
    merge_source_code_files()
```
{{< /tab >}}
{{< tab "source.cs" >}}
{{< tab-text >}}
`source.cs` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/how-to-merge-source-code-files/source.cs) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.cs" >}}
{{< tab-text >}}
`target.cs` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/how-to-merge-source-code-files/target.cs) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.cs" >}}  
```text
using System;

namespace HarborLane.Dock
{
    /// <summary>Prints the receiving labels at North Pier's docks for the warehouse system.</summary>
    public class LabelPrinter
    {
        private readonly string _dock;

        public LabelPrinter(string dock)
[TRUNCATED]
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/how-to-merge-source-code-files/merge_source_code_files/result.cs)
{{< /tab >}}
{{< /tabs >}}

## Result

`result.cs` holds the source's code with the target's new summary words, and `PrintCaseLabel` is still there. Beside it, `result.html` shows the same code with every change highlighted.

Accepting every change gives the target's code and rejecting every change the source's. The comparison aligns code character by character, so a mix gives whole lines only where each edit is a block of its own, as here: a method replaced in the middle of a file comes back as fragments of both versions.
