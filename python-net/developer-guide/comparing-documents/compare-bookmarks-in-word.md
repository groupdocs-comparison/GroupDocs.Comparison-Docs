---
id: compare-bookmarks-in-word
url: comparison/python-net/developer-guide/comparing-documents/compare-bookmarks-in-word
title: Compare Bookmarks in Word Documents
linkTitle: Compare bookmarks
weight: 20
description: "Enable bookmark comparison in Word documents using GroupDocs.Comparison for Python via .NET to detect differences in bookmarked ranges."
keywords: compare bookmarks, Word bookmarks, DOCX bookmarks, compare_bookmarks, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/compare-bookmarks-in-word/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to compare bookmarks in Word documents in Python
    description: Learn how to compare bookmarks in Word documents in Python step by step
    steps:
      - name: Create a Comparer and load the source DOCX
        text: Instantiate Comparer with a Word source path or stream.
      - name: Add the target DOCX
        text: Add the target Word document via add().
      - name: Configure options
        text: Set compare_bookmarks = True on WordCompareOptions, with display_mode HIGHLIGHT.
      - name: Compare documents
        text: Call compare() with the options and a result path.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can report the bookmarks that were added to or removed from a Word document. Enable `compare_bookmarks` on `WordCompareOptions`: each such bookmark adds two changes, its start and its end, of the component types `BookmarkStart` and `BookmarkEnd`, with no text.

In the example, Northwind's returned copy of the supply agreement bookmarks its freshness clause, so the comparison finds 11 changes instead of 9.

## Example: Enable bookmark comparison

{{< tabs "compare-bookmarks">}}
{{< tab "compare_bookmarks_in_word.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def compare_bookmarks_in_word():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT
        options.compare_bookmarks = True
        comparer.compare("./result.docx", options)
        for change in comparer.get_changes():
            if change.component_type.startswith("Bookmark"):
                print(f"{change.type.name} {change.component_type}")

if __name__ == "__main__":
    compare_bookmarks_in_word()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-bookmarks-in-word/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-bookmarks-in-word/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/compare-bookmarks-in-word/compare_bookmarks_in_word/result.docx)
{{< /tab >}}
{{< /tabs >}}

Use case: check that the anchors other documents link to, such as contract clauses, are still there.

## Notes

- **Word documents.** The option belongs to `WordCompareOptions`, for Word documents. `CompareOptions` still has it, but .NET marks it obsolete there.
- **A highlighted result.** `WordCompareOptions` writes the changes as Word revisions unless `display_mode` is `HIGHLIGHT`, and in a result of revisions the comparison reports no bookmark changes. The example highlights them.
- **Added and removed, not renamed.** A bookmark renamed in place is not reported. Changes to the text inside a bookmark are reported with or without the option, like any other text.

## Related topics

- [Compare Word documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-word-documents" >}}) — the base Word-comparison flow.
- [Word track changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/word-track-changes" >}}) — include or ignore tracked revisions.
- [Compare variables and document properties]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-of-variables-and-document-properties" >}}) — also Word-specific.
