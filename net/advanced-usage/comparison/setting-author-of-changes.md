---
id: setting-author-of-changes
url: comparison/net/setting-author-of-changes
title: Setting author of changes
weight: 16
description: "Stamp a custom author name on Word revision markup in the comparison result using WordCompareOptions.RevisionAuthorName in GroupDocs.Comparison for .NET."
keywords: RevisionAuthorName, WordCompareOptions, author of changes, revision author C#, Word comparison author, DisplayMode Revisions
productName: GroupDocs.Comparison for .NET
hideChildren: False
toc: True
structuredData:
  showOrganization: True
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using .NET language and GroupDocs.Comparison for .NET
    productCode: comparison
    productPlatform: net
  showVideo: True
  howTo:
    name: How to set author of changes in .NET
    description: How to set author of changes in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the add method.
      - name: Specify necessary settings
        text: Create a WordCompareOptions object, set DisplayMode to Revisions and ShowRevisions to true, and set the author name in RevisionAuthorName.
      - name: Compare documents
        text: Call the compare method of your object and put the resulting file path parameter and the options object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to set author of changes name in the resulting document. To do this, follow these steps:
1. Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify a source file path or an input stream.
2. Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify a target file path or an input stream.
3. Instantiate the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) object. Set [DisplayMode](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) to `Revisions`, its default.
4. Set author of changes by changing the [RevisionAuthorName](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) property.
5. Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) method. Specify the `WordCompareOptions` object from previous step.

The changes are written as Word revisions, and their author is "GroupDocs" unless `RevisionAuthorName` names someone else. `ShowRevisions` does not affect it. With `DisplayMode = Highlight` the result holds no revisions of the comparison, so the name appears nowhere.

The example records Northwind's changes to the supply agreement under the name of Lena Park, who reviews them at Harbor Lane: the result's 13 revisions are hers.

{{< tabs "set-author-of-changes">}}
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
        DisplayMode = WordCompareOptions.ComparisonDisplayMode.Revisions,
        RevisionAuthorName = "Lena Park"
    };
    comparer.Compare("result.docx", options);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/setting-author-of-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/setting-author-of-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/setting-author-of-changes/SetAuthorOfChanges/result.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Word compare options]({{< ref "comparison/net/advanced-usage/comparison/word-compare-options.md" >}})
- [Show or hide Word revisions in the result document]({{< ref "comparison/net/advanced-usage/comparison/show-revisions.md" >}})
- [Accept or reject revisions]({{< ref "comparison/net/advanced-usage/accept-or-reject-revisions.md" >}})
