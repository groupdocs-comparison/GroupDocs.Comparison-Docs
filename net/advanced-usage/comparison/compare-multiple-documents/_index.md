---
id: compare-multiple-documents
url: comparison/net/compare-multiple-documents
title: Compare multiple documents
weight: 3
description: "Compare any number of Word documents or PowerPoint/OpenDocument presentations simultaneously using Comparer.Add() — produces a single merged result document."
keywords: compare multiple documents, multi-document comparison, compare three documents, batch comparison, Comparer.Add multiple files 
productName: GroupDocs.Comparison for .NET
hideChildren: True
structuredData:
    showOrganization: True
---
{{< alert style="info" >}}This feature is available only for Word documents, PowerPoint and Open Document presentations.{{< /alert >}}

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to compare more than two documents.

To compare several documents, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method and specify target document path or stream. Repeat this step for every target document.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare/index) method.

The following code snippets show how to compare several documents:

## Compare several documents from a local disk

{{< tabs "compare-multiple-documents">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target1.docx");
    comparer.Add("target2.docx");
    comparer.Add("target3.docx");
    comparer.Compare("result.docx");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target1.docx" >}}
{{< tab-text >}}
`target1.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target1.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target2.docx" >}}
{{< tab-text >}}
`target2.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target2.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target3.docx" >}}
{{< tab-text >}}
`target3.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target3.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/compare-multiple-documents/_index/CompareMultipleDocuments/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Compare several documents from a stream

{{< tabs "compare-multiple-documents-stream">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
// ...

using (Comparer comparer = new Comparer(File.OpenRead("source.docx")))
{
    comparer.Add(File.OpenRead("target1.docx"));
    comparer.Add(File.OpenRead("target2.docx"));
    comparer.Add(File.OpenRead("target3.docx"));
    using (Stream resultStream = File.Create("result.docx"))
        comparer.Compare(resultStream);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target1.docx" >}}
{{< tab-text >}}
`target1.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target1.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target2.docx" >}}
{{< tab-text >}}
`target2.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target2.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target3.docx" >}}
{{< tab-text >}}
`target3.docx` is a target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-multiple-documents/target3.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/compare-multiple-documents/_index/CompareMultipleDocumentsStream/result.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
- [Compare multiple documents protected by password]({{< ref "comparison/net/advanced-usage/comparison/compare-multiple-documents/compare-multiple-documents-protected-by-password.md" >}})
- [Compare multiple documents with specific settings]({{< ref "comparison/net/advanced-usage/comparison/compare-multiple-documents/compare-multiple-documents-with-specific-compare-settings.md" >}})
