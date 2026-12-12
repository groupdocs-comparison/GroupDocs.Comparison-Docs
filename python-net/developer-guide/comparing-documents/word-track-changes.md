---
id: word-track-changes
url: comparison/python-net/developer-guide/comparing-documents/word-track-changes
title: Word Track Changes
linkTitle: Word track changes
weight: 30
description: "Write the changes to Word documents as Microsoft Word Track Changes (revisions) or highlight them, with display_mode on WordCompareOptions in GroupDocs.Comparison for Python via .NET."
keywords: Word track changes, display_mode, WordCompareOptions, word_track_changes, revisions, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/word-track-changes/
structuredData:
  showOrganization: true
  application:
    name: Compare Word Documents with Revisions
    description: Compare Word documents that contain Track Changes using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to compare Word documents with Track Changes in Python
    description: Learn how to compare Word documents with revisions step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with the source DOCX file.
      - name: Add target
        text: Add the target DOCX file via add().
      - name: Configure options
        text: Set display_mode on WordCompareOptions to REVISIONS or HIGHLIGHT.
      - name: Compare and save
        text: Call compare() to produce the result file.
---

`WordCompareOptions.display_mode` decides how the result document shows the changes in Word documents:

- `REVISIONS`, the default: the changes are written as Word revisions (track changes), which Word's **Review** tab accepts or rejects one by one. Their author is "GroupDocs", or the name set in `revision_author_name`. The documents are compared as they were before their own revisions, and those revisions are not carried into the result.
- `HIGHLIGHT`: the changes are highlighted in colour, as `CompareOptions` shows them. Revisions the documents already carry stay in the result as revisions, and text they deleted is compared as text.

`CompareOptions.word_track_changes` makes the same choice (`True` for revisions, `False`, its default, for highlighting), but .NET marks it obsolete.

Both examples compare Northwind's tracked copy of the supply agreement, which carries six revisions by Alex Chen and Priya Natarajan, with the same copy after the revisions were accepted.

## Example 1: Write the changes as Word revisions

The source is compared as it was before its revisions, so the result holds six revisions by "GroupDocs": Northwind's edits.

{{< tabs "track-changes-include">}}
{{< tab "track_changes_as_revisions.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def track_changes_as_revisions():
    with Comparer("./source-with-revisions.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.REVISIONS
        comparer.compare("./result.docx", options)

if __name__ == "__main__":
    track_changes_as_revisions()
```
{{< /tab >}}
{{< tab "source-with-revisions.docx" >}}
{{< tab-text >}}
`source-with-revisions.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-track-changes/source-with-revisions.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-track-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/word-track-changes/track_changes_as_revisions/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Example 2: Highlight the changes

The source's revisions stay in the result as Word revisions by Alex Chen and Priya Natarajan, cut to what the comparison found: five of them, and the added delivery window, which both documents hold, is no longer one. The text they deleted is compared as text, so `get_changes()` reports five deletions: `40`, `30 days` and the late-cancellation sentence, which the reviewers deleted, and `$7.` and `within `, the start of two of their insertions.

{{< tabs "track-changes-ignore">}}
{{< tab "highlight_changes.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def highlight_changes():
    with Comparer("./source-with-revisions.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT
        comparer.compare("./result.docx", options)

if __name__ == "__main__":
    highlight_changes()
```
{{< /tab >}}
{{< tab "source-with-revisions.docx" >}}
{{< tab-text >}}
`source-with-revisions.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-track-changes/source-with-revisions.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-track-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/word-track-changes/highlight_changes/result.docx)
{{< /tab >}}
{{< /tabs >}}

The option applies to Word documents. To keep or drop the documents' own revisions in a highlighted result, see [Show revisions]({{< ref "comparison/python-net/developer-guide/comparing-documents/show-revisions" >}}).
