---
id: how-to-get-result-document-object
url: comparison/net/how-to-get-result-document-object
title: Get comparison result as an object model
weight: 4
description: "Retrieve the comparison result as a GroupDocs.Comparison Document object to inspect changes or pass the result stream to Aspose.Words for further manipulation."
keywords: result document object, Document.Changes, Document.Stream, Aspose.Words integration, comparison result model, Comparer.Compare return value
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
    name: How to get comparison result document object in .NET
    description: Learn how to get comparison result document object in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Compare documents
        text: Call the Compare method of your object and get the result document object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to get result document object model after comparison.

To get result document object, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare) method and assign its return value to a [Document](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/) object.

You can retrieve the name, password, changes, stream and other document information using [Document](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/) object. Its `Stream` holds the result file, which the Aspose library for its format can open.

The following code snippets show how to get changes and create new Aspose Word document using result document object model:

## Obtain the result document object and get changes

{{< tabs "get-result-document-object">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    Document resultDocument = comparer.Compare("result.docx");
    foreach (ChangeInfo change in resultDocument.Changes)
    {
        Console.WriteLine($"Source text: {change.SourceText}");
        Console.WriteLine($"Target text: {change.TargetText}");
        Console.WriteLine();
    }
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/how-to-get-result-document-object/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/how-to-get-result-document-object/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/comparison-basic/how-to-get-result-document-object/GetResultDocumentObject/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Create a new Word document based on the result document and modify its contents

You can use the Comparison [Document](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/) object to generate Aspose documents and perform modifications seamlessly. `resultDocument.Stream` holds the result file in the format of the documents compared; the example opens a Word result with Aspose.Words, a package of its own.

{{< tabs "modify-result-with-aspose-words">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    // Add the target and keep the result as a GroupDocs.Comparison.Document object
    comparer.Add("target.docx");
    GroupDocs.Comparison.Document resultDocument = comparer.Compare("result.docx");

    // Open the result with Aspose.Words, the library for the result's format
    Aspose.Words.Document asposeDocument = new Aspose.Words.Document(resultDocument.Stream);

    // Add some text to the document
    Aspose.Words.DocumentBuilder builder = new Aspose.Words.DocumentBuilder(asposeDocument);
    builder.Writeln("Hello, World!");
    builder.Write("This is an example of using Aspose.Words.");

    asposeDocument.Save("output.docx");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/how-to-get-result-document-object/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/comparison-basic/how-to-get-result-document-object/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< /tabs >}}

## See also

- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
- [Get list of changes]({{< ref "comparison/net/advanced-usage/comparison/get-list-of-changes.md" >}})
- [Get file info]({{< ref "comparison/net/comparison-basic/get-file-info.md" >}})
