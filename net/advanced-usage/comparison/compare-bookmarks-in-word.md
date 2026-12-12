---
id: compare-bookmarks-in-word
url: comparison/net/compare-bookmarks-in-word
title: Compare bookmarks in Word documents
weight: 12
description: "Detect differences in Word document bookmarks using CompareOptions.CompareBookmarks = true in GroupDocs.Comparison for .NET — includes named bookmark changes in the result."
keywords: CompareBookmarks, WordCompareOptions.CompareBookmarks, compare Word bookmarks, bookmark diff, docx bookmarks C#, bookmark comparison .NET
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
    name: How to compare bookmarks in Word documents in .NET
    description: Learn how to compare bookmarks in Word documents in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify CompareBookmarks of true value.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) can report the bookmarks that were added to or removed from a Word document. Each such bookmark adds two changes, its start and its end, of the component types `BookmarkStart` and `BookmarkEnd`, with no text. A bookmark renamed in place is not reported.

In the example, Northwind's returned copy of the supply agreement bookmarks its freshness clause, so the comparison finds 11 changes instead of 9.

`CompareBookmarks` belongs to [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/). It writes the changes as Word revisions unless `DisplayMode` is `Highlight`, and in a result of revisions no bookmark changes are reported, so the example highlights them. `CompareOptions.CompareBookmarks` is obsolete.

To compare bookmarks in the Word documents, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source file path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target file path or stream.
3.  Instantiate the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) object. Set `DisplayMode` to `Highlight` and `CompareBookmarks` to `true`.
4.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the `WordCompareOptions` object from the previous step.

The following code snippet compares bookmarks and prints the bookmark changes:

{{< tabs "compare-bookmarks-in-word">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    WordCompareOptions options = new WordCompareOptions
    {
        // Highlight the changes: in a result of Word revisions no bookmark changes are reported
        DisplayMode = WordCompareOptions.ComparisonDisplayMode.Highlight,
        CompareBookmarks = true
    };
    comparer.Compare("result.docx", options);
    foreach (ChangeInfo change in comparer.GetChanges())
    {
        if (change.ComponentType.StartsWith("Bookmark"))
            Console.WriteLine($"{change.Type} {change.ComponentType}");
    }
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-bookmarks-in-word/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-bookmarks-in-word/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/compare-bookmarks-in-word/CompareBookmarksInWord/result.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Word compare options]({{< ref "comparison/net/advanced-usage/comparison/word-compare-options.md" >}})
- [Compare variables and document properties]({{< ref "comparison/net/advanced-usage/comparison/compare-of-variables-and-document-properties.md" >}})
- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
