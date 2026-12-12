---
id: save-comparison-result-in-different-format
url: comparison/net/save-comparison-result-in-different-format
title: Save comparison result in different format
weight: 3
description: "Save the GroupDocs.Comparison for .NET result document in a format different from the source — for example compare .txt files and save the result as .pdf — by specifying the target extension in the Compare() path."
keywords: save comparison result, different format output, compare TXT save PDF, SaveOptions format, output format conversion C#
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
    name: How save comparison result in different format in .NET
    description: Learn how to save comparison result in different format in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to save output document in different formats.

To save output document in different format, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare/index) method. Specify the result document path with the required format.

For some formats, the result file's extension chooses the result's format. The example compares the coffee price lists exported in December and in January, two text files, and writes the result as a PDF:

{{< tabs "save-comparison-result-in-different-format">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
// ...

using (Comparer comparer = new Comparer("source.txt"))
{
    comparer.Add("target.txt");
    // The .pdf extension makes the result a PDF
    comparer.Compare("result.pdf");
}
```
{{< /tab >}}
{{< tab "source.txt" >}}
{{< tab-text >}}
`source.txt` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/saving/save-comparison-result-in-different-format/source.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.txt" >}}
{{< tab-text >}}
`target.txt` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/saving/save-comparison-result-in-different-format/target.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "save-comparison-result-in-different-format.zip" >}}  
```text
result.html (1 KB)
result.pdf (34 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/saving/save-comparison-result-in-different-format/SaveComparisonResultInDifferentFormat/save-comparison-result-in-different-format.zip)
{{< /tab >}}
{{< /tabs >}}

Comparing text files also writes `result.html` beside the result, with the changes marked in HTML, whatever the result's extension.

Which formats a result can take depends on the documents compared. A comparison of Word documents is saved as a Word document whatever the extension: a `result.pdf` path receives a DOCX file. A comparison of text files writes PDF, HTML or plain text: a `result.docx` path receives plain text. Check the result's format when you choose an extension for another input format.

## See also

- [Set password for output document]({{< ref "comparison/net/advanced-usage/saving/set-password-for-resultant-document.md" >}})
- [Set document metadata on save]({{< ref "comparison/net/advanced-usage/saving/set-document-metadata-on-save.md" >}})
- [Supported file formats]({{< ref "comparison/net/getting-started/supported-document-formats.md" >}})
