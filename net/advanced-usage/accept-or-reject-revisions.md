---
id: accept-or-reject-revisions
url: comparison/net/accept-or-reject-revisions
title: Accept or Reject Word revisions (RevisionHandler)
weight: 5
description: "Accept or reject native Word track-changes revisions in a DOCX file using RevisionHandler and ApplyRevisionChanges — without running a full document comparison."
keywords: RevisionHandler, ApplyRevisionChanges, Word revisions, native track changes, accept revision C#, reject revision C#, RevisionInfo, RevisionAction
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
    name: How to accept or Reject revisions  in .NET
    description: Learn how to accept or Reject revisions in .NET step by step
    steps:
      - name: Create an object
        text: Create an object of RevisionHandler class. The constructor takes the revision path or the revision file stream.
      - name: Get revision
        text: Call the GetRevisions method of the RevisionHandler object and asign the value to RevisionInfo list.
      - name: Accept or Reject revision
        text: If list element type equals Insertion value of RevisionType enum then Accept value of the RevisionAction enum asign to Action field of the element.
      - name: Apply revision changes
        text: To apply changes call the method ApplyRevisionChanges of the RevisionHandler object. The method takes a file path parameter of the resulting file and object of ApplyRevisionOptions class which should contains a Changes field initialised by RevisionInfo list.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to get revisions from a Docx file format, process, and save the processing result.
To take revisions from a document, accept / reject revisions, and write the processing result to the output file, follow these steps:

1.  Instantiate the [RevisionHandler](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler) object. Specify the source document path or stream.
2.  Call the [GetRevisions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler/methods/getrevisions) method to get the revision list.
3.  Set the [Action](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisioninfo/properties/action) property of the object to be changed to the [RevisionAction.Accept](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionaction) or [RevisionAction.Reject](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionaction) value.
4.  Call the [ApplyRevisionChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler/methods/applyrevisionchanges/index) method. Specify the created instance of the [ApplyRevisionOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/applyrevisionoptions) class and path or stream of the output document, collecting changes in the revisions.

You can process all changes together within one action.To handle all changes at once, follow these steps:

1.  Instantiate the [RevisionHandler](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler) object. Specify the source document path or stream.
2.  Call the [ApplyRevisionChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler/methods/applyrevisionchanges/index) method. Specify the [ApplyRevisionOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/applyrevisionoptions) object and one of the ([RevisionAction.Accept](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionaction), [RevisionAction.Reject](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionaction) or [RevisionAction.None](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionaction)) values.

The main properties of the [ApplyRevisionOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/applyrevisionoptions) class are as follows:

*   [Changes](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/applyrevisionoptions/properties/changes) is a list of revision changes that need to be applied to the final document
*   [CommonHandler](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/applyrevisionoptions/fields/commonhandler) allows you to define one action to handle all revision

If you do not specify the path or file to the output document for the [ApplyRevisionChanges](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.words.revision/revisionhandler/methods/applyrevisionchanges) method, the source file is rewritten.

The following code snippets show how to get revisions from a document, accept / reject detected revisions and save changes to the output document:

## Accept or Reject revisions from local disk

{{< tabs "accept-or-reject-revisions">}}
{{< tab "C#" >}}
```csharp
using System.Collections.Generic;
using GroupDocs.Comparison.Words.Revision;
// ...

using (RevisionHandler revisionHandler = new RevisionHandler("Document_with_revision.docx"))
{
    List<RevisionInfo> revisions = revisionHandler.GetRevisions();
    foreach (RevisionInfo revision in revisions)
    {
        // Keep what the reviewers added, undo what they deleted
        revision.Action = revision.Type == RevisionType.Insertion ? RevisionAction.Accept : RevisionAction.Reject;
    }
    revisionHandler.ApplyRevisionChanges("result.docx", new ApplyRevisionOptions { Changes = revisions });
}
```
{{< /tab >}}
{{< tab "Document_with_revision.docx" >}}
{{< tab-text >}}
`Document_with_revision.docx` is the sample file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/accept-or-reject-revisions/Document_with_revision.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/accept-or-reject-revisions/AcceptOrRejectRevisions/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Accept or Reject revisions from stream

{{< tabs "accept-or-reject-revisions-stream">}}
{{< tab "C#" >}}
```csharp
using System.Collections.Generic;
using System.IO;
using GroupDocs.Comparison.Words.Revision;
// ...

using (Stream sourceStream = File.OpenRead("Document_with_revision.docx"))
using (RevisionHandler revisionHandler = new RevisionHandler(sourceStream))
{
    List<RevisionInfo> revisions = revisionHandler.GetRevisions();
    foreach (RevisionInfo revision in revisions)
    {
        // Accept the insertions; the other revisions stay in the document
        if (revision.Type == RevisionType.Insertion)
            revision.Action = RevisionAction.Accept;
    }
    revisionHandler.ApplyRevisionChanges("result.docx", new ApplyRevisionOptions { Changes = revisions });
}
```
{{< /tab >}}
{{< tab "Document_with_revision.docx" >}}
{{< tab-text >}}
`Document_with_revision.docx` is the sample file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/accept-or-reject-revisions/Document_with_revision.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/accept-or-reject-revisions/AcceptOrRejectRevisionsStream/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Accept or Reject all revisions

{{< tabs "accept-all-revisions">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison.Words.Revision;
// ...

using (RevisionHandler revisionHandler = new RevisionHandler("Document_with_revision.docx"))
{
    revisionHandler.ApplyRevisionChanges("result.docx", new ApplyRevisionOptions { CommonHandler = RevisionAction.Accept });
}
```
{{< /tab >}}
{{< tab "Document_with_revision.docx" >}}
{{< tab-text >}}
`Document_with_revision.docx` is the sample file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/accept-or-reject-revisions/Document_with_revision.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 10 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/accept-or-reject-revisions/AcceptAllRevisions/result.docx)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Accept or reject detected changes]({{< ref "comparison/net/advanced-usage/comparison/accept-or-reject-detected-changes.md" >}})
- [Word compare options]({{< ref "comparison/net/advanced-usage/comparison/word-compare-options.md" >}})
- [Setting author of changes]({{< ref "comparison/net/advanced-usage/comparison/setting-author-of-changes.md" >}})
