---
id: get-changes-coordinates
url: comparison/python-net/developer-guide/comparing-documents/get-changes-coordinates
title: Get Changes Coordinates
linkTitle: Get changes coordinates
weight: 15
description: "Compute the page coordinates of each detected change to overlay highlights on page previews, using GroupDocs.Comparison for Python via .NET."
keywords: changes coordinates, calculate_coordinates, preview overlay, highlight changes, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/get-changes-coordinates/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to get changes coordinates in Python
    description: Learn how to get changes coordinates in Python step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with a source path or stream.
      - name: Add target file
        text: Add the target via add().
      - name: Configure options
        text: Set calculate_coordinates = True on CompareOptions.
      - name: Compare and read coordinates
        text: Call compare(), then get_changes() and read the Box on each change.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can compute the position of each detected change on its page, letting you overlay highlights on preview images of the source and target documents.

## Example: Get coordinates for detected changes

Enable coordinate calculation, run the comparison, and inspect the `box` on each change:

{{< tabs "get-changes-coordinates">}}
{{< tab "get_changes_coordinates.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions

def get_changes_coordinates():
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        options = CompareOptions()
        options.calculate_coordinates = True
        comparer.compare(options)
        for change in comparer.get_changes():
            print(f"Type: {change.type.name}, X: {change.box.x}, Y: {change.box.y}, Text: {change.text}")

if __name__ == "__main__":
    get_changes_coordinates()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/get-changes-coordinates/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/get-changes-coordinates/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-changes-coordinates.txt" >}}  
```text
Type: INSERTED, X: 0, Y: 0, Text: Returned by Northwind, 11 December
Type: DELETED, X: 0, Y: 0, Text: Draft for Northwind review
Type: DELETED, X: 511.53522, Y: 244.08324, Text: 40
Type: INSERTED, X: 525.0509, Y: 244.08324, Text: 85
Type: INSERTED, X: 85.3312, Y: 375.5213, Text:  Deliveries arrive between 06:00 and 08:00; a delivery that misses the window is made by 12:00 the same day.
Type: DELETED, X: 250.6924, Y: 482.9786, Text: 30
Type: INSERTED, X: 265.5587, Y: 482.9786, Text: 45
[TRUNCATED]
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/get-changes-coordinates/get_changes_coordinates/get-changes-coordinates.txt)
{{< /tab >}}
{{< /tabs >}}

The coordinates are in points, the unit of the page sizes that `get_document_info()` reports (595 x 841 for these A4 pages). A preview rendered with the default `PreviewOptions` is twice that size, 1191 x 1684 pixels, so double the coordinates to draw on it. The first two changes are the callout's text, which is inside a shape: a change in a shape has no position, and its `box.x` and `box.y` are 0.

Use case: draw bounding boxes over page previews to visualise change locations.
