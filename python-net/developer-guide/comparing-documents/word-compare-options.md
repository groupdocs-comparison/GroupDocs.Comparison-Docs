---
id: word-compare-options
url: comparison/python-net/developer-guide/comparing-documents/word-compare-options
title: Word document comparison options
linkTitle: Word comparison options
weight: 7
description: "Configure the comparison of Word documents with WordCompareOptions in GroupDocs.Comparison for Python via .NET: the REVISIONS and HIGHLIGHT display modes, style changes, and the Word options CompareOptions marks obsolete."
keywords: WordCompareOptions, display_mode, REVISIONS, HIGHLIGHT, Word comparison, detect_style_changes, mark_line_breaks, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/word-compare-options/
structuredData:
  showOrganization: true
  application:
    name: Word Document Comparison Options
    description: Configure how Word documents are compared using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to configure Word document comparison in Python
    description: Learn how to configure WordCompareOptions to control how the comparison result of Word documents is written
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with the source Word file.
      - name: Add the target
        text: Add the target Word file via add().
      - name: Configure options
        text: Create a WordCompareOptions object and set display_mode and the other Word options.
      - name: Compare
        text: Call compare() with the result file path and the options.
---

`WordCompareOptions` is the `CompareOptions` for Word documents (DOCX, DOC, RTF, ODT and the other word-processing formats). It has every `CompareOptions` property and adds the ones that apply to Word documents only. Pass it to `compare()` in place of `CompareOptions`.

The examples compare the supply agreement as Harbor Lane sent it with the copy Northwind returned.

## Display modes

`display_mode` decides how the result shows the changes. It takes a value of `WordCompareOptions.ComparisonDisplayMode`:

- `REVISIONS`, the default: the changes are written as Word revisions (track changes) by "GroupDocs", which Word's **Review** tab accepts or rejects one by one.
- `HIGHLIGHT`: the changes are highlighted in colour, as `CompareOptions` shows them, and the result ends with a summary page.

The two modes cut the changes differently: on these documents `get_changes()` reports 13 changes in `REVISIONS` mode and 9 in `HIGHLIGHT` mode, for the same edits.

### Example 1: Write the changes as revisions

{{< tabs "word-compare-options-revisions">}}
{{< tab "compare_with_revisions.py" >}}
```python
from collections import Counter
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def compare_with_revisions():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.REVISIONS
        comparer.compare("./result.docx", options)
        counts = Counter(change.type.name for change in comparer.get_changes())
        print(", ".join(f"{count} {kind}" for kind, count in sorted(counts.items())))

if __name__ == "__main__":
    compare_with_revisions()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/word-compare-options/compare_with_revisions/result.docx)
{{< /tab >}}
{{< /tabs >}}

### Example 2: Highlight the changes

{{< tabs "word-compare-options-highlight">}}
{{< tab "compare_with_highlight.py" >}}
```python
from collections import Counter
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import WordCompareOptions

def compare_with_highlight():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.display_mode = WordCompareOptions.ComparisonDisplayMode.HIGHLIGHT
        comparer.compare("./result.docx", options)
        counts = Counter(change.type.name for change in comparer.get_changes())
        print(", ".join(f"{count} {kind}" for kind, count in sorted(counts.items())))

if __name__ == "__main__":
    compare_with_highlight()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/word-compare-options/compare_with_highlight/result.docx)
{{< /tab >}}
{{< /tabs >}}

For documents that already carry revisions, see [Word track changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/word-track-changes" >}}): each mode treats them differently.

## Detect style changes

`detect_style_changes = True` reports formatting differences, such as text made bold, as well as the edits. In `REVISIONS` mode the result shows such a change as a formatting revision, and the `STYLE_CHANGED` change carries no details (`style_changes` is `None`); in `HIGHLIGHT` mode its `style_changes` list the property and its old and new values (`Bold`, `False`, `True` here).

### Example 3: Report the text made bold

{{< tabs "word-compare-options-style-changes">}}
{{< tab "detect_style_changes.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import ChangeType, WordCompareOptions

def detect_style_changes():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = WordCompareOptions()
        options.detect_style_changes = True
        comparer.compare("./result.docx", options)
        for change in comparer.get_changes():
            if change.type == ChangeType.STYLE_CHANGED:
                print(f"{change.type.name}: {change.text}")

if __name__ == "__main__":
    detect_style_changes()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/word-compare-options/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/word-compare-options/detect_style_changes/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Moving Word options off CompareOptions

GroupDocs.Comparison for .NET 26.10 marks the Word options of `CompareOptions` obsolete. They still work there, and each has a counterpart:

| `CompareOptions` property | Use instead |
|---|---|
| `compare_bookmarks`, `compare_document_property`, `compare_variable_property`, `leave_gaps`, `mark_line_breaks`, `revision_author_name`, `show_revisions` | The property of the same name on `WordCompareOptions` |
| `word_track_changes` | `WordCompareOptions.display_mode`: `REVISIONS` for `True`, `HIGHLIGHT` for `False` |
| `compare_images_pdf`, `images_inheritance_mode` | The property of the same name on `PdfCompareOptions` |

`CompareOptions` highlights the changes and `WordCompareOptions` writes revisions by default, so moving an option can change the result. Set `display_mode` to `HIGHLIGHT` to keep the result `CompareOptions` gave. Measured on these documents, a result of revisions differs in four ways:

- `compare_bookmarks` reports no bookmark changes: 0, where a highlighted result reports the 2 bookmarks Northwind added (see [Compare bookmarks in Word documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-bookmarks-in-word" >}})).
- `leave_gaps`, `show_inserted_content` and `show_deleted_content` change nothing (see [Show gap lines]({{< ref "comparison/python-net/developer-guide/comparing-documents/show-gap-lines" >}})).
- The result has no summary page, even with `generate_summary_page = True`.
- A style change carries no `style_changes`.

## Other Word options

| Option | What it does | Topic |
|---|---|---|
| `compare_bookmarks` | Reports the bookmarks added or removed (in `HIGHLIGHT` mode) | [Compare bookmarks in Word documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-bookmarks-in-word" >}}) |
| `compare_variable_property` / `compare_document_property` | Compares the document variables and properties | [Compare variables and document properties]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-of-variables-and-document-properties" >}}) |
| `revision_author_name` | Names the author of the result's revisions (in `REVISIONS` mode) | [Setting author of changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/setting-author-of-changes" >}}) |
| `show_revisions` | Keeps or leaves out the revisions the documents already carry | [Show revisions]({{< ref "comparison/python-net/developer-guide/comparing-documents/show-revisions" >}}) |
| `leave_gaps` | Leaves empty lines in place of the inserted and deleted content | [Show gap lines]({{< ref "comparison/python-net/developer-guide/comparing-documents/show-gap-lines" >}}) |
| `mark_line_breaks` | Marks the line breaks that differ between the documents | |

`header_footers_comparison` and the other `CompareOptions` properties, such as the change styles and `sensitivity_of_comparison`, apply to `WordCompareOptions` too.

## Related topics

- [Compare Word documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-word-documents" >}}): the base Word comparison.
- [Word track changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/word-track-changes" >}}): documents that already carry revisions.
- [Customize changes styles]({{< ref "comparison/python-net/developer-guide/comparing-documents/customize-changes-styles" >}}): the colours and decorations of a highlighted result.
