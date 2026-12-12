---
id: show-gap-lines
url: comparison/net/show-gap-lines
title: Show gap lines instead of changes
weight: 15
description: "This article explains how to adjust the display of the output document so that the changed content is replaced with empty lines in GroupDocs.Comparison for .NET."
keywords: LeaveGaps, gap lines, empty lines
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
    name: How to show gap lines instead of changes in .NET
    description: How to show gap lines instead of changes in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method.
      - name: Specify necessary settings
        text: Create an options object and specify ShowInsertedContent and ShowDeletedContent of false value and LeaveGaps of true value.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to adjust appearance of the output document.

By default, changes from the two input files (source and target files) are added to the output document and highlighted. Use the [ShowInsertedContent](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/showinsertedcontent) and [ShowDeletedContent](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/showdeletedcontent) properties to configure the content of the output file.

With the `LeaveGaps` property of [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/), a paragraph left out of the result leaves an empty line where it was; words left out of a paragraph leave nothing. `LeaveGaps` works only with `ShowInsertedContent` or `ShowDeletedContent` set to `false`, and only in a highlighted result (`DisplayMode = Highlight`): on its own it changes nothing, and in a result of Word revisions, the default of `WordCompareOptions`, the left-out content is there as revisions. `CompareOptions.LeaveGaps` is obsolete.

In the example, the supply agreement Northwind returned is compared with the one Harbor Lane sent. The result has neither version of a changed number, neither the added delivery window nor the removed late-cancellation charge, and empty lines where the callout's paragraphs were. `GetChanges` returns no changes when both kinds of content are left out.

Follow these steps to adjust appearance of the output document:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source file path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target file path or stream.
3.  Instantiate the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) object. Set `DisplayMode` to `Highlight`, and set the [ShowInsertedContent](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/showinsertedcontent), [ShowDeletedContent](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/showdeletedcontent), and `LeaveGaps` properties.
4.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the `WordCompareOptions` object from the previous step.

The following code snippet leaves the changes out:

{{< tabs "show-gap-lines">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    WordCompareOptions options = new WordCompareOptions
    {
        // Gap lines apply to a highlighted result, not to one of Word revisions
        DisplayMode = WordCompareOptions.ComparisonDisplayMode.Highlight,
        ShowInsertedContent = false,
        ShowDeletedContent = false,
        LeaveGaps = true
    };
    comparer.Compare("result.docx", options);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/show-gap-lines/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/show-gap-lines/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/show-gap-lines/ShowGapLines/result.docx)
{{< /tab >}}
{{< /tabs >}}
