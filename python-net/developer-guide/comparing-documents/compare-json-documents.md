---
id: compare-json-documents
url: comparison/python-net/developer-guide/comparing-documents/compare-json-documents
title: Compare JSON Documents
linkTitle: Compare JSON documents
weight: 6
description: "Compare JSON files and detect differences in nested objects, arrays, and data types using GroupDocs.Comparison for Python via .NET."
keywords: compare JSON, JSON difference detection, JSON comparison API, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/compare-json-documents/
structuredData:
  application:
    description: Compare JSON files with high precision using Python and GroupDocs.Comparison for Python via .NET
    name: Compare JSON Documents
    productCode: comparison
    productPlatform: python-net
  howTo:
    description: Learn how to compare JSON documents in Python step by step
    name: How to compare JSON files in Python
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with the source JSON file.
      - name: Add the target JSON
        text: Add one or more JSON files via add().
      - name: Run comparison
        text: Call compare() and supply the result file path.
  showOrganization: true
  showVideo: true
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) compares JSON files as text: it finds the values, objects and lines that changed. The examples compare North Pier's stock feed at 08:00 and at 14:00, in which two quantities moved, an item sold out and an item arrived.

The API can:

- Compare two or more **JSON documents**.
- Highlight differences in nested objects, arrays, and values.
- Produce a **visual** HTML report with highlighted differences, or the target's JSON text with inline diff markers.
- List the changes for your own code.
- Accept or reject detected changes programmatically.

## Example 1: Compare JSON files

{{< tabs "compare-json-basic">}}
{{< tab "compare_json_documents.py" >}}
```python
from groupdocs.comparison import Comparer

def compare_json_documents():
    with Comparer("./source.json") as comparer:
        comparer.add("./target.json")
        comparer.compare("./result.json")

if __name__ == "__main__":
    compare_json_documents()
```
{{< /tab >}}
{{< tab "source.json" >}}
{{< tab-text >}}
`source.json` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/source.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.json" >}}
{{< tab-text >}}
`target.json` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/target.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.json" >}}  
```text
{
    "site": "North Pier distribution centre",
    "taken": "2026-12-14T[08](14):00:00Z",
    "items": [
(        { "sku": "HL-CHE-01", "name": "Cave-aged cheddar, 2 kg wheel", "quantity": 64, "bin": "K-02-4" },
)        { "sku": "HL-OIL-02", "name": "Extra virgin olive oil, 5 l tin", "quantity": 96, "bin": "C-11-1" },
[        { "sku": "NW-DEC-01", "name": "Decaf blend, Swiss water, 1 kg", "quantity": 36, "bin": "A-05-3" },
[TRUNCATED]
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/compare-json-documents/compare_json_documents/result.json)
{{< /tab >}}
{{< /tabs >}}

A `.json` path writes two files. `result.json` is the target's text with each deleted value in square brackets and each inserted value in parentheses (`"quantity": [240](197)`), and `result.html` is the same text with deletions in red and insertions in blue. Both end with the summary page, which `generate_summary_page` adds by default; in `result.json` it is plain text. With the markers and the summary, `result.json` is not valid JSON: read the changes from `get_changes()` instead (Example 3).

## Example 2: Visual comparison (HTML report with summary)

An `.html` path writes the report alone: deletions in red, insertions in blue, and the summary page with the number of deleted and inserted components.

{{< tabs "compare-json-html">}}
{{< tab "compare_json_to_html.py" >}}
```python
from groupdocs.comparison import Comparer

def compare_json_to_html():
    with Comparer("./source.json") as comparer:
        comparer.add("./target.json")
        comparer.compare("./result.html")

if __name__ == "__main__":
    compare_json_to_html()
```
{{< /tab >}}
{{< tab "source.json" >}}
{{< tab-text >}}
`source.json` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/source.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.json" >}}
{{< tab-text >}}
`target.json` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/target.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.html" >}}  
```text
HTML file (1 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/compare-json-documents/compare_json_to_html/result.html)
{{< /tab >}}
{{< /tabs >}}

## Example 3: List the changes

`get_changes()` returns each change with its type and text, which your code can process. With `generate_summary_page = False`, `result.json` holds no summary either.

{{< tabs "compare-json-changes">}}
{{< tab "list_json_changes.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions

def list_json_changes():
    options = CompareOptions()
    options.generate_summary_page = False

    with Comparer("./source.json") as comparer:
        comparer.add("./target.json")
        comparer.compare("./result.json", options)
        for change in comparer.get_changes():
            print(f"{change.type.name:<8} {change.text.strip()}")

if __name__ == "__main__":
    list_json_changes()
```
{{< /tab >}}
{{< tab "source.json" >}}
{{< tab-text >}}
`source.json` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/source.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.json" >}}
{{< tab-text >}}
`target.json` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/compare-json-documents/target.json) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.json" >}}  
```text
{
    "site": "North Pier distribution centre",
    "taken": "2026-12-14T[08](14):00:00Z",
    "items": [
(        { "sku": "HL-CHE-01", "name": "Cave-aged cheddar, 2 kg wheel", "quantity": 64, "bin": "K-02-4" },
)        { "sku": "HL-OIL-02", "name": "Extra virgin olive oil, 5 l tin", "quantity": 96, "bin": "C-11-1" },
[        { "sku": "NW-DEC-01", "name": "Decaf blend, Swiss water, 1 kg", "quantity": 36, "bin": "A-05-3" },
[TRUNCATED]
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/compare-json-documents/list_json_changes/result.json)
{{< /tab >}}
{{< /tabs >}}

## When to use each output mode

| Result extension | Output | Best for |
|---|---|---|
| `.json` | The target's text with inline diff markers (`[deleted]`, `(inserted)`), and an `.html` copy beside it | Reading the changes in context |
| `.html` | An HTML page with deletions in red and insertions in blue | Human review, embedded into a review UI |

`generate_summary_page` is `True` by default and adds the summary page to every result. For processing in code, use `get_changes()`.

## Related topics

- [Accept or reject detected changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/accept-or-reject-detected-changes" >}}) — applies to JSON comparison results as well.
- [Get list of changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-list-of-changes" >}}) — read the raw change list to build a custom diff UI.
- [Adjusting comparison sensitivity]({{< ref "comparison/python-net/developer-guide/comparing-documents/adjusting-comparison-sensitivity" >}}) — tune how aggressively small JSON edits are reported.
