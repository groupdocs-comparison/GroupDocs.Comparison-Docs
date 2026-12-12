---
id: get-file-info
url: comparison/net/get-file-info
title: Get file info
weight: 2
description: "Read file type, page count, file size, and page dimensions before comparison using IDocumentInfo from GroupDocs.Comparison for .NET."
keywords: IDocumentInfo, document metadata, page dimensions, page count C#, file size comparison, GetDocumentInfo, file type detection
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
    name: Get Comparer file info in .NET
    description: Get Comparer file info in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Create a file info object
        text: Call the GetDocumentInfo method on the Source field of the comparer object and assign the result to file info object of IDocumentInfo class.
      - name: Get file information
        text: To get general information about a file, access the required field using the file info object. To get information about a particular page, use the PagesInfo field with the required page index and access the required field after that.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to get the following file information:

*   [FileType](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.interfaces/idocumentinfo/properties/filetype) represents the document file type (PDF, Word document, Excel spreadsheet, PowerPoint presentation or image etc.).
*   [PageCount](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.interfaces/idocumentinfo/properties/pagecount) represents count of document pages.
*   [FileSize](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.interfaces/idocumentinfo/properties/size) represents the document file size.
*   [PagesInfo](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/pageinfo) represents the page information.

The following code samples show how to get file information:

## Get file info for the file from local disk

{{< tabs "get-document-info">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Interfaces;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    IDocumentInfo info = comparer.Source.GetDocumentInfo();
    Console.WriteLine($"File type: {info.FileType.FileFormat}");
    Console.WriteLine($"Number of pages: {info.PageCount}");
    Console.WriteLine($"Document size: {info.Size} bytes");
    foreach (PageInfo page in info.PagesInfo)
        Console.WriteLine($"Page {page.PageNumber}: {page.Width} x {page.Height}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/get-file-info/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-document-info.txt" >}}  
```text
File type: Microsoft Word Document
Number of pages: 3
Document size: 10217 bytes
Page 1: 595 x 841
Page 2: 595 x 841
Page 3: 595 x 841
```
[Download full output](/comparison/net/_output_files/comparison-basic/get-file-info/GetDocumentInfo/get-document-info.txt)
{{< /tab >}}
{{< /tabs >}}

## Get file info for the file from stream

{{< tabs "get-document-info-stream">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Interfaces;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer(File.OpenRead("source.docx")))
{
    IDocumentInfo info = comparer.Source.GetDocumentInfo();
    Console.WriteLine($"File type: {info.FileType.FileFormat}");
    Console.WriteLine($"Number of pages: {info.PageCount}");
    Console.WriteLine($"Document size: {info.Size} bytes");
    foreach (PageInfo page in info.PagesInfo)
        Console.WriteLine($"Page {page.PageNumber}: {page.Width} x {page.Height}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/get-file-info/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "get-document-info-stream.txt" >}}  
```text
File type: Microsoft Word Document
Number of pages: 3
Document size: 10217 bytes
Page 1: 595 x 841
Page 2: 595 x 841
Page 3: 595 x 841
```
[Download full output](/comparison/net/_output_files/comparison-basic/get-file-info/GetDocumentInfoStream/get-document-info-stream.txt)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
- [Supported file formats]({{< ref "comparison/net/getting-started/supported-document-formats.md" >}})
- [Get comparison result as an object model]({{< ref "comparison/net/comparison-basic/how-to-get-result-document-object.md" >}})
