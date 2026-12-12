---
id: show-revisions
url: comparison/python-net/developer-guide/comparing-documents/show-revisions
title: Show Revisions
linkTitle: Show revisions
weight: 27
description: "Toggle whether revisions are displayed in the comparison result using GroupDocs.Comparison for Python via .NET — useful when producing clean deliverables for end users."
keywords: show_revisions, revisions view, compare options, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/show-revisions/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to show revisions in Python
    description: Learn how to show or hide revisions in Python step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with a source path or stream.
      - name: Add target
        text: Add the target via add().
      - name: Configure options
        text: Set show_revisions to False on WordCompareOptions, with display_mode HIGHLIGHT.
      - name: Compare documents
        text: Call compare() with the options to produce the result.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) keeps the revisions a document already carries (Word track changes) in the result. Set `WordCompareOptions.show_revisions` to `False` in a highlighted result (`display_mode = HIGHLIGHT`) to leave them out, so the result shows the text without them. `CompareOptions` still has `show_revisions`, but .NET marks it obsolete there.

The example compares the supply agreement as Harbor Lane sent it with Northwind's tracked copy, which carries six revisions by Alex Chen and Priya Natarajan. With the default, the result keeps those revisions beside the highlighted changes; with `show_revisions = False` it holds none. The comparison finds the same seven changes either way.

## Example: Leave the documents' revisions out of the result

{{< tabs "show-revisions">}}
{{< tab "hide_revisions.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def hide_revisions():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT
        options.show_revisions = False
        comparer.compare("./result.docx", options)

if __name__ == "__main__":
    hide_revisions()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/show-revisions/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/show-revisions/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/show-revisions/hide_revisions/result.docx)
{{< /tab >}}
{{< /tabs >}}


## Interaction with other options

- **`display_mode`** — with `REVISIONS`, the default of `WordCompareOptions`, the result's revisions are the comparison's own changes, and the documents' revisions are never carried into it, so `show_revisions` changes nothing.
- **`revision_author_name`** — names the author of the comparison's revisions, so it applies only with `display_mode = REVISIONS`.
- **`leave_gaps`** — orthogonal: gap lines apply to inserted/deleted content blocks, not to revision markers.

## Related topics

- [Word track changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/word-track-changes" >}}) — write the changes as revisions instead of highlights.
- [Setting author of changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/setting-author-of-changes" >}}) — attribute revisions to a specific author.
- [Accept or reject revisions]({{< ref "comparison/python-net/developer-guide/comparing-documents/accept-or-reject-revisions" >}}) — process the revisions programmatically after comparison.
