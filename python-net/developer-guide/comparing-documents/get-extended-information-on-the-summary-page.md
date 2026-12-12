---
id: get-extended-information-on-the-summary-page
url: comparison/python-net/developer-guide/comparing-documents/get-extended-information-on-the-summary-page
title: Get Extended Information on the Summary Page
linkTitle: Extended summary page
weight: 17
description: "Generate a summary page with extended statistics (per-section counts, page metrics) for the comparison result using GroupDocs.Comparison for Python via .NET."
keywords: summary page, extended summary, extended_summary_page, comparison statistics, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/get-extended-information-on-the-summary-page/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to get extended summary information in Python
    description: Learn how to get extended summary information in Python step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with a source path or stream.
      - name: Add target file
        text: Add the target via add().
      - name: Configure options
        text: Set extended_summary_page = True on CompareOptions.
      - name: Compare documents
        text: Call compare() with the options and a result path.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can add **Extended statistics** to the summary page of the result: when the comparison ran and how long it took, the number of words and characters, the paths of the compared files and the product version.

## Example: Enable extended summary information

{{< tabs "extended-summary">}}
{{< tab "get_extended_summary_information.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions

def get_extended_summary_information():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = CompareOptions()
        options.extended_summary_page = True
        comparer.compare("./result.docx", options)

if __name__ == "__main__":
    get_extended_summary_information()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/get-extended-information-on-the-summary-page/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/get-extended-information-on-the-summary-page/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/get-extended-information-on-the-summary-page/get_extended_summary_information/result.docx)
{{< /tab >}}
{{< /tabs >}}

Use case: record how and when a comparison result was produced.

## What you get with extended summary

Below the counts of deleted and inserted components, the summary page lists:

- Comparison date and comparison time (how long the comparison took).
- Count of words and count of symbols.
- Source file path and target file path: the full paths of the files compared, also when they were opened as file objects.
- Comparison version.

The paths are written into the result, so a result shared outside your organisation shows where its files were. In 26.10.0 the comparison date reads `1/1/0001 12:00:00 AM`.

## When to use which summary option

| Option | Result content | Use it when |
|---|---|---|
| `generate_summary_page = True` (the default) | Result document body + appended summary page | You want both the diff *and* a high-level overview |
| `show_only_summary_page = True` | Only the summary page, no body | You want to share a concise overview without exposing full document content |
| `extended_summary_page = True` | Adds the extended statistics to the summary page | You record how and when the result was produced |

## Related topics

- [Get only summary page]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-only-summary-page" >}}) — produce a summary-only result document.
- [Compare variables and document properties]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-of-variables-and-document-properties" >}}) — surface metadata diffs in the summary.
- [Get list of changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-list-of-changes" >}}) — programmatic access to the same data.
