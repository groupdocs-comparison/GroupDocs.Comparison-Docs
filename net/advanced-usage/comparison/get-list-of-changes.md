---
id: get-list-of-changes
url: comparison/net/get-list-of-changes
title: Get list of changes
weight: 6
description: "Retrieve a typed list of every detected difference using Comparer.GetChanges() — each ChangeInfo item exposes change type, page number, ID, and text in GroupDocs.Comparison for .NET."
keywords: ChangeInfo, Comparer.GetChanges, change list, change type, change ID, document diff C#, get comparison changes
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
    name: How to get list of changes in .NET
    description: Learn how to get list of changes in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path or source file stream parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file or target file stream using the Add method.
      - name: Compare documents
        text: Call the Compare method of your object.
      - name: Create an array for file changes
        text: Call the GetChanges method on the Comparer object and assign the result to an array of type ChangeInfo.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to get  list of changes between source and target documents.

To get list of changes, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare) method.
4.  Call the [GetChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/getchanges) method.

The no-argument Compare() call performs the comparison in-memory without writing a result file — use it when you only need the change list and do not need to save the marked-up document.

The following code snippets show how to get list of all changes:

## Get list of changes from local disk

{{< tabs "get-list-of-changes">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare();
    foreach (ChangeInfo change in comparer.GetChanges())
        Console.WriteLine($"Type: {change.Type}, Page: {change.PageInfo.PageNumber}, Id: {change.Id}, Text: {change.Text}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-list-of-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-list-of-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-list-of-changes.txt" >}}  
```text
Type: Inserted, Page: 1, Id: 0, Text: Returned by Northwind, 11 December
Type: Deleted, Page: 1, Id: 1, Text: Draft for Northwind review
Type: Deleted, Page: 2, Id: 2, Text: 40
Type: Inserted, Page: 2, Id: 3, Text: 85
Type: Inserted, Page: 2, Id: 4, Text:  Deliveries arrive between 06:00 and 08:00; a delivery that misses the window is made by 12:00 the same day.
Type: Deleted, Page: 2, Id: 5, Text: 30
Type: Inserted, Page: 2, Id: 6, Text: 45
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/get-list-of-changes/GetListOfChanges/get-list-of-changes.txt)
{{< /tab >}}
{{< /tabs >}}

## Get list of changes from stream

{{< tabs "get-list-of-changes-stream">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer(File.OpenRead("source.docx")))
{
    comparer.Add(File.OpenRead("target.docx"));
    comparer.Compare();
    foreach (ChangeInfo change in comparer.GetChanges())
        Console.WriteLine($"Type: {change.Type}, Page: {change.PageInfo.PageNumber}, Id: {change.Id}, Text: {change.Text}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-list-of-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/get-list-of-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-list-of-changes-stream.txt" >}}  
```text
Type: Inserted, Page: 1, Id: 0, Text: Returned by Northwind, 11 December
Type: Deleted, Page: 1, Id: 1, Text: Draft for Northwind review
Type: Deleted, Page: 2, Id: 2, Text: 40
Type: Inserted, Page: 2, Id: 3, Text: 85
Type: Inserted, Page: 2, Id: 4, Text:  Deliveries arrive between 06:00 and 08:00; a delivery that misses the window is made by 12:00 the same day.
Type: Deleted, Page: 2, Id: 5, Text: 30
Type: Inserted, Page: 2, Id: 6, Text: 45
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/get-list-of-changes/GetListOfChangesStream/get-list-of-changes-stream.txt)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Accept or reject detected changes]({{< ref "comparison/net/advanced-usage/comparison/accept-or-reject-detected-changes.md" >}})
- [Get extended information on the summary page]({{< ref "comparison/net/advanced-usage/comparison/get-extended-information-on-the-summary-page.md" >}})
- [Get changes coordinates]({{< ref "comparison/net/advanced-usage/comparison/get-changes-coordinates.md" >}})
- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
