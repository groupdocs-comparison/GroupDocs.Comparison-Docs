---
id: show-revisions
url: comparison/net/show-revisions
title: Show or hide Word revisions in the result document
weight: 14
description: "Control whether native Word revision markup (track changes) is visible in the comparison result document using CompareOptions.ShowRevisions in GroupDocs.Comparison for .NET."
keywords: ShowRevisions, hide revisions, Word revision markup, track changes visibility, CompareOptions.ShowRevisions, comparison result revisions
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
    name: How to show Revisions in .NET
    description: Learn how to show Revisions in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify ShowRevisions of true value.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to compare and customize the display of revisions in the output document.

Revisions are the changes a Word document already carries as track changes.

By default, the result keeps the documents' revisions beside the highlighted changes. To leave them out, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source file path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target file path or stream.
3.  Instantiate the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) object. Set `DisplayMode` to `Highlight` and the `ShowRevisions` property to `false` (`CompareOptions.ShowRevisions` is obsolete).
4.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the `WordCompareOptions` object from the previous step.

The example compares the supply agreement as Harbor Lane sent it with Northwind's tracked copy, which carries six revisions by Alex Chen and Priya Natarajan. With the default, the result keeps those revisions; with `ShowRevisions = false` it holds none. The comparison finds the same seven changes either way. In a result of Word revisions (`DisplayMode = Revisions`, the default of `WordCompareOptions`), the result's revisions are the comparison's own, and the documents' revisions are never carried into it, so `ShowRevisions` changes nothing.

{{< tabs "hide-revisions">}}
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
        DisplayMode = WordCompareOptions.ComparisonDisplayMode.Highlight,
        ShowRevisions = false
    };
    comparer.Compare("result.docx", options);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/show-revisions/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/show-revisions/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/show-revisions/HideRevisions/result.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Word compare options]({{< ref "comparison/net/advanced-usage/comparison/word-compare-options.md" >}})
- [Setting author of changes]({{< ref "comparison/net/advanced-usage/comparison/setting-author-of-changes.md" >}})
- [Accept or reject revisions]({{< ref "comparison/net/advanced-usage/accept-or-reject-revisions.md" >}})
