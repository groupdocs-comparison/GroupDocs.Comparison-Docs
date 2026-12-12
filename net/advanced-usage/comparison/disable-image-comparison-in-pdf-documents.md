---
id: disable-image-comparison-in-pdf-documents
url: comparison/net/disable-image-comparison-in-pdf-documents
title: Disable image comparison in PDF documents
weight: 20
description: "This article explains how to disable image comparison in PDF documents as a built in feature in GroupDocs.Comparison for .NET."
keywords: comparison, image, pdf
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
    name: How to disable image comparison in PDF documents
    description: Learn how to disable image comparison in PDF documents
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify CompareImagesPdf of false value.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to disable image comparison in PDF documents.

By default, the CompareImagesPdf option is `true`. Follow these steps to turn off image comparison:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source file path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target file path or stream.
3.  Instantiate the [PdfCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/pdfcompareoptions/) object. Set the `CompareImagesPdf` property to `false` (`CompareOptions` has it too, obsolete).
4.  Set the `ImagesInheritanceMode` property to `ImagesInheritance.Source` (the default) or `ImagesInheritance.Target`, the document whose pictures the result shows.
5.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the `PdfCompareOptions` object from the previous step.

The example compares the winter catalogue Harbor Lane sent to trade customers in December with its January reprint, in which two prices changed and the coffee's photo was replaced: the default comparison lists 11 changes, two of them the photo (deleted and inserted, of the component type `Image`); with `CompareImagesPdf = false` it lists the 9 text changes, and the result shows the target's photo. With image comparison on, `ImagesInheritanceMode` does nothing: the result holds both versions of a changed picture.

{{< tabs "disable-image-comparison-in-pdf">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.pdf"))
{
    comparer.Add("target.pdf");
    PdfCompareOptions compareOptions = new PdfCompareOptions
    {
        CompareImagesPdf = false,
        ImagesInheritanceMode = ImagesInheritance.Target
    };
    comparer.Compare("result.pdf", compareOptions);
}
```
{{< /tab >}}
{{< tab "source.pdf" >}}
{{< tab-text >}}
`source.pdf` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/disable-image-comparison-in-pdf-documents/source.pdf) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.pdf" >}}
{{< tab-text >}}
`target.pdf` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/disable-image-comparison-in-pdf-documents/target.pdf) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.pdf" >}}  
```text
Binary file (PDF, 975 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/disable-image-comparison-in-pdf-documents/DisableImageComparisonInPdf/result.pdf)
{{< /tab >}}
{{< /tabs >}}
