---
id: get-changes-coordinates
url: comparison/net/get-changes-coordinates
title: Get changes coordinates
weight: 5
description: "This article explains how to obtain coordinates for detected changes at a document pages preview when compare documents with GroupDocs.Comparison for .NET"
keywords: Compare documents, get changes coordinates
productName: GroupDocs.Comparison for .NET
hideChildren: False
toc: True
structuredData:
  showOrganization: True
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using C# language and GroupDocs.Comparison for .NET
    productCode: comparison
    productPlatform: net
  showVideo: True
  howTo:
    name: How to get changes coordinates in .NET
    description: Learn how to get changes coordinates in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify CalculateCoordinates of true value.
      - name: Compare documents
        text: Call the Compare method of your object and put the compare options parameter.
      - name: Create an array for file changes
        text: Call the GetChanges method on the Comparer object and assign the result to an array of type ChangeInfo.
      - name: Output changes coordinates
        text: Display information about the changes coordinates using the Box field for each element of the changes info object, and then use the field with the name of the coordinate.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to detect changes between source and target documents and get changes coordinates at document preview images. These coordinates can be useful to highlight changes at the document preview images.

To get the changes coordinates, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Instantiate the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. Set the [CalculateCoordinates](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/calculatecoordinates) property to `true`.
4.  Set the [CalculateCoordinatesMode](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/calculatecoordinatesmode) to `CalculateCoordinatesModeEnumeration.Source` or `CalculateCoordinatesModeEnumeration.Target` if you want to get coordinates from source or target document.
5.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object from the previous step.
6.  Call the [GetChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/getchanges/index) method.

The following code snippet prints each change's type, coordinates and text:

{{< tabs "get-changes-coordinates">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare(new CompareOptions { CalculateCoordinates = true });
    foreach (ChangeInfo change in comparer.GetChanges())
        Console.WriteLine($"Type: {change.Type}, X: {change.Box.X}, Y: {change.Box.Y}, Text: {change.Text}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-changes-coordinates/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-changes-coordinates/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-changes-coordinates.txt" >}}  
```text
Type: Inserted, X: 0, Y: 0, Text: Returned by Northwind, 11 December
Type: Deleted, X: 0, Y: 0, Text: Draft for Northwind review
Type: Deleted, X: 511.53522, Y: 244.08324, Text: 40
Type: Inserted, X: 525.0509, Y: 244.08324, Text: 85
Type: Inserted, X: 85.3312, Y: 375.5213, Text:  Deliveries arrive between 06:00 and 08:00; a delivery that misses the window is made by 12:00 the same day.
Type: Deleted, X: 250.6924, Y: 482.9786, Text: 30
Type: Inserted, X: 265.5587, Y: 482.9786, Text: 45
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/get-changes-coordinates/GetChangesCoordinates/get-changes-coordinates.txt)
{{< /tab >}}
{{< /tabs >}}

The coordinates are in points, the unit of the page sizes that `GetDocumentInfo` reports (595 x 841 for these A4 pages). A preview rendered with the default `PreviewOptions` is twice that size, 1191 x 1684 pixels, so double the coordinates to draw on it. The first two changes are the callout's text, which is inside a shape: a change in a shape has no position, and its `X` and `Y` are 0.
