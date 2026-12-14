---
id: accept-or-reject-detected-changes
url: comparison/net/accept-or-reject-detected-changes
title: Accept or Reject detected changes
weight: 1
description: "Accept or reject individual changes found by Comparer.GetChanges() and write the result using ApplyChanges() — with optional SaveOriginalState to keep both outcomes in GroupDocs.Comparison for .NET."
keywords: ApplyChanges, ComparisonAction, GetChanges, SaveOriginalState, accept comparison changes, reject comparison changes, ChangeInfo C#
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
    name: How to accept or reject detected changes in .NET
    description: Learn how to accept or reject detected changes in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path or source file stream parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file or target file stream using the Add method.
      - name: Compare files
        text: Call the Compare method of your object without parameters.
      - name: Create an array for file changes
        text: Call the GetChanges method on the Comparer object and assign the result to an array of type ChangeInfo.
      - name: Reject or accept changes
        text: To reject or Accept changes, access the ComparisonAction field of the array element and set the Reject or Accept value from the enum ComparisonAction.
      - name: Apply Changes
        text: To apply changes call the method ApplyChanges of the Comparer class object. The method takes a file stream parameter of the resulting file and object of ApplyChangeOptions class which should contains a ChangeInfo array.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to apply or discard specific changes between source and target documents and save output document with (or without) selected changes. 

To apply/reject changes to output document, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare/index) method.
4.  Call the [GetChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/getchanges/index) method to get changes list.
5.  Set the [ComparisonAction](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/changeinfo/properties/comparisonaction) of the appropriate change object to the [ComparisonAction.Accept](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) or [ComparisonAction.Reject](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.result/comparisonaction) value.
6.  Call the [ApplyChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/applychanges/index) method. Specify the collection of changes.

[ApplyChangeOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/applychangeoptions) class includes the following properties:

- [Changes](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/applychangeoptions/properties/changes) is a list of changes that must be applied (or not) to the output document
- [SaveOriginalState](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/applychangeoptions/properties/saveoriginalstate) is an option to keep the original state of the compared result after applying changes

The following code snippets show how to accept/reject changes:

## Accept or Reject changes for documents stored at local disk

{{< tabs "accept-or-reject-detected-changes">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare(new CompareOptions { GenerateSummaryPage = false });
    ChangeInfo[] changes = comparer.GetChanges();

    // Keep payment within 30 days: reject that change, accept the rest
    foreach (ChangeInfo change in changes)
        change.ComparisonAction = change.Text == "30" || change.Text == "45" ? ComparisonAction.Reject : ComparisonAction.Accept;

    comparer.ApplyChanges("result.docx", new ApplyChangeOptions { Changes = changes });
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/accept-or-reject-detected-changes/AcceptOrRejectDetectedChanges/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Accept or reject changes for documents provided as a stream

{{< tabs "accept-or-reject-detected-changes-stream">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer(File.OpenRead("source.docx")))
{
    comparer.Add(File.OpenRead("target.docx"));
    comparer.Compare(new SaveOptions(), new CompareOptions { GenerateSummaryPage = false });
    ChangeInfo[] changes = comparer.GetChanges(new GetChangeOptions());
    foreach (ChangeInfo change in changes)
        change.ComparisonAction = change.Text == "30" || change.Text == "45" ? ComparisonAction.Reject : ComparisonAction.Accept;

    using (Stream resultStream = File.Create("result.docx"))
        comparer.ApplyChanges(resultStream, new SaveOptions(), new ApplyChangeOptions { Changes = changes });
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/accept-or-reject-detected-changes/AcceptOrRejectDetectedChangesStream/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Accept or reject detected changes using SaveOriginalState option

{{< tabs "accept-or-reject-detected-changes-twice">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare(new CompareOptions { GenerateSummaryPage = false });

    // Reject every change, and keep the changes as they were detected for a second pass
    ChangeInfo[] changes = comparer.GetChanges();
    foreach (ChangeInfo change in changes)
        change.ComparisonAction = ComparisonAction.Reject;
    comparer.ApplyChanges("resultWithRejectedChanges.docx", new ApplyChangeOptions { Changes = changes, SaveOriginalState = true });

    // Then accept every change
    changes = comparer.GetChanges();
    foreach (ChangeInfo change in changes)
        change.ComparisonAction = ComparisonAction.Accept;
    comparer.ApplyChanges("resultWithAcceptedChanges.docx", new ApplyChangeOptions { Changes = changes });
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/accept-or-reject-detected-changes/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "resultWithAcceptedChanges.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/accept-or-reject-detected-changes/AcceptOrRejectDetectedChangesTwice/resultWithAcceptedChanges.docx)
{{< /tab >}}
{{< tab "resultWithRejectedChanges.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/accept-or-reject-detected-changes/AcceptOrRejectDetectedChangesTwice/resultWithRejectedChanges.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Accept or reject revisions]({{< ref "comparison/net/advanced-usage/accept-or-reject-revisions.md" >}}) — for native Word track-changes processing without comparison
- [Get list of changes]({{< ref "comparison/net/advanced-usage/comparison/get-list-of-changes.md" >}})
- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
