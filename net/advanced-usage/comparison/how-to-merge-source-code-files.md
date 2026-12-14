---
id: how-to-merge-source-code-files
url: comparison/net/how-to-merge-source-code-files
title: How to merge source code files
weight: 8
description: "This article explains how to control file merging in GroupDocs.Comparison for .NET."
keywords: Merging documents, documents diff, compare documents, compare files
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
    name: How to get source and target text in .NET
    description: Learn how to get source and target text in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method.
      - name: Create an array for file changes
        text: Call the GetChanges method on the Comparer object and assign the result to an array of type ChangeInfo.
      - name: Reject or accept changes
        text: To reject or Accept changes, access the ComparisonAction field of the array element and set the Reject or Accept value from the enum ComparisonAction.
      - name: Create an array for file changes
        text: Call the GetChanges method on the Comparer object and assign the result to an array of type ChangeInfo.
      - name: Apply Changes
        text: To apply changes call the method ApplyChanges of the Comparer class object. The method takes a file stream parameter of the resulting file and object of ApplyChangeOptions class which should contains a ChangeInfo array.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to merge source code files by using the [ComparisonAction](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/changeinfo/properties/comparisonaction) properties:

- [ComparisonAction.Accept](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) accepts the found changes and adds them to the file without highlighting
- [ComparisonAction.Reject](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) rejects the found changes and removes them from the output file

To apply/reject changes to output file, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare/index) method with `GenerateSummaryPage = false`. With the summary page (the default), the merged file ends with the summary's text, "SOURCE AND TARGET FILES ARE EQUAL", which is not code.
4.  Call the [GetChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/getchanges/index) method to get changes list.
5.  Set the [ComparisonAction](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/changeinfo/properties/comparisonaction) of the appropriate change object to the [ComparisonAction.Accept](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) or [ComparisonAction.Reject](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) value;
6.  Call the [ApplyChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/applychanges/index) method. Specify the collection of changes.

The dock's `LabelPrinter` class came back from review with two edits: its summary names the warehouse system, and `PrintCaseLabel` is gone. Dock 2 still prints case labels, so the merge takes what the target adds and keeps what it deletes: insertions are accepted and deletions rejected.

{{< tabs "merge-source-code-files">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.cs"))
{
    comparer.Add("target.cs");
    comparer.Compare(new CompareOptions { GenerateSummaryPage = false });
    ChangeInfo[] changes = comparer.GetChanges();

    // Take what the target adds, keep what it deletes
    foreach (ChangeInfo change in changes)
    {
        change.ComparisonAction = change.Type == ChangeType.Deleted ? ComparisonAction.Reject : ComparisonAction.Accept;
        Console.WriteLine($"{change.ComparisonAction,-6} {change.Type,-8} {change.Text.Trim()}");
    }

    using (Stream resultStream = File.Create("result.cs"))
        comparer.ApplyChanges(resultStream, new ApplyChangeOptions { Changes = changes });
}
```
{{< /tab >}}
{{< tab "source.cs" >}}
{{< tab-text >}}
`source.cs` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/how-to-merge-source-code-files/source.cs) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.cs" >}}
{{< tab-text >}}
`target.cs` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/how-to-merge-source-code-files/target.cs) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.cs" >}}  
```text
using System;

namespace HarborLane.Dock
{
    /// <summary>Prints the receiving labels at North Pier's docks for the warehouse system.</summary>
    public class LabelPrinter
    {
        private readonly string _dock;

        public LabelPrinter(string dock)
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/how-to-merge-source-code-files/MergeSourceCodeFiles/result.cs)
{{< /tab >}}
{{< /tabs >}}

## Result

`result.cs` holds the source's code with the target's new summary words, and `PrintCaseLabel` is still there. Beside it, `result.html` shows the same code with every change highlighted.

Accepting every change gives the target's code and rejecting every change the source's. The comparison aligns code character by character, so a mix gives whole lines only where each edit is a block of its own, as here: a method replaced in the middle of a file comes back as fragments of both versions.
