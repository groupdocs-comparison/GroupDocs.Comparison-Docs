---
id: get-supported-document-formats
url: comparison/net/get-supported-document-formats
title: Get supported file formats
weight: 1
description: "Enumerate all file formats supported by GroupDocs.Comparison for .NET at runtime using FileType.GetSupportedFileTypes() — get extension and MIME type for each supported format."
keywords: GetSupportedFileTypes, FileType enum, list supported formats, C# enumerate formats, supported extensions runtime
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
    name: Get file formats supported by Comparison in .NET
    description: Get file formats supported by Comparison .NET step by step
    steps:
      - name: Get an array supported file types
        text: Call the GetSupportedFileTypes method using the FileType object. Additional OrderBy method can be sorting rezulting array, it using lambda expression as parameter. And assign the result to a collection with a FileType data type, with the possibility of iteration.
      - name: Output supported file types
        text: Using iteration of your collection, you can display the supported data types, for example, to the console.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to get the list of all [supported file formats]({{< ref "comparison/net/getting-started/supported-document-formats.md" >}}). To do this, follow these steps:

1. Call the [GetSupportedFileTypes](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/filetype/methods/getsupportedfiletypes) method of the [FileType](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/filetype) class.
2. Enumerate through the collection of the [FileType](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/filetype) objects.

The following code snippet shows how to get list of supported file formats:

{{< tabs "get-supported-file-formats">}}
{{< tab "C#" >}}
```csharp
using System;
using System.Linq;
using GroupDocs.Comparison.Result;
// ...

foreach (FileType fileType in FileType.GetSupportedFileTypes().OrderBy(f => f.Extension))
    Console.WriteLine(fileType);
```
{{< /tab >}}
{{< tab "get-supported-file-formats.txt" >}}  
```text
ActionScript Programming Language format (.as)
ActionScript Programming Language format (.as3)
Assembler Programming Language format (.asm)
Type of interpreter that processes shell commands (.bash)
File determines the behavior of interactive shells (.bashrc)
Script file in DOS, OS/2 and Microsoft Windows (.bat)
Configuration file for package control on the server-side (.bowerrc)
C-Based Programming Language format (.c)
CAD file format (.cad)
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/comparison-basic/get-supported-file-formats/GetSupportedFileFormats/get-supported-file-formats.txt)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Supported file formats]({{< ref "comparison/net/getting-started/supported-document-formats.md" >}})
- [Specify file type manually]({{< ref "comparison/net/advanced-usage/loading/specify-file-type-manually.md" >}})
- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
