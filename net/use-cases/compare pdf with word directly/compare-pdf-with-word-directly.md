---
id: compare-pdf-with-word-directly
url: comparison/net/compare-pdf-with-word-directly
title: Comparing a PDF Revision Against a Word Revision
weight: 10
description: "Compare PDF and Word documents directly with GroupDocs.Comparison for .NET 26.12 - no conversion step, the same Comparer API, and the result saved as Word or PDF."
keywords: compare pdf and word, cross format comparison, pdf vs docx, document comparison, compare documents without converting, .NET document comparison
productName: GroupDocs.Comparison for .NET
structuredData:
    showOrganization: True
toc: true
draft: false
---

{{< alert style="info" >}} The complete source code for this use case is available on GitHub: [groupdocs-comparison/compare-pdf-against-word-without-converting-dotnet](https://github.com/groupdocs-comparison/compare-pdf-against-word-without-converting-dotnet).{{< /alert >}}

## Overview

Document revisions do not always come back in the format they went out in. A
contract is distributed as a PDF because it renders identically everywhere;
the reply arrives as a `.docx` because that is what the other side could edit.
Two files, two formats, and the same question as always: what changed?

Until version 26.12, answering it meant converting one side first so that both
documents shared a format. GroupDocs.Comparison 26.12 compares a PDF against a
Word document directly, with no preparation step and no change to the API you
already use.

This page covers how that works, what it means for existing code, and the
details worth knowing before putting it into a review pipeline.

## What You Will Learn

- How to compare a PDF and a Word document in a single `Compare` call
- Why no existing code needs to change to adopt this
- How the result document's format is chosen
- Reading the detected changes as structured data rather than markup
- Using coordinates, streams and the accept/reject workflow across formats

## When This Applies

Three situations account for most cross-format comparisons, and they have
different requirements.

**An outbound PDF with an inbound Word reply.** The common contract case. The
PDF is authoritative, the Word file carries the counterparty's edits, and the
output needs to go back to a lawyer who will work in Word.

**An archive against a working copy.** The archived revision is a PDF because
that is what long-term storage holds; the working copy is still a `.docx`.
Here the comparison is a verification step rather than a negotiation, and the
result is usually read rather than edited.

**A generated PDF against its source document.** A reporting pipeline produces
a PDF, and the question is whether it matches the template it was generated
from. The comparison runs unattended, which makes the structured change data
more useful than the marked-up result document.

The code is the same in all three; what differs is the result format and
whether anyone opens the result at all.

## Comparing the Pair

The comparison is the ordinary one. A `Comparer` is opened on the first
revision, the second is added as a target, and `Compare` writes the result.

```csharp
using var comparer = new Comparer("contract-v1.pdf");
comparer.Add("contract-v2.docx");
comparer.Compare("diff.docx");

int changes = comparer.GetChanges().Length;
```

Both directions work: a PDF source with a Word target, or a Word source with a
PDF target. The pairing that is supported is PDF with Word; other cross-format
combinations still report a file-format error.

Version 26.12 is the floor. On an earlier package this same code throws a
file-format exception, which is the clearest signal that the dependency needs
updating rather than the code.

## Choosing the Result Format

The extension of the output path decides the format of the result document:

```csharp
comparer.Compare("diff.docx");   // a Word result
comparer.Compare("diff.pdf");    // a PDF result
```

Pick the one that matches what happens to the result next. A `.docx` result
suits a reviewer who will edit it or accept changes in Word. A `.pdf` result
suits circulation for reading, where the rendering should be fixed.

When the result goes to a stream rather than a path, the library reads the
format from the stream's name. A `FileStream` has one; an in-memory stream
does not, so write to a named stream when the result format matters to you.

## Reading the Changes

The result document shows changes as markup. For logging, an audit trail or a
review interface, the structured listing is more useful:

```csharp
foreach (ChangeInfo change in comparer.GetChanges())
{
    Console.WriteLine($"{change.Type} {change.ComponentType}: "
        + $"'{change.SourceText}' -> '{change.TargetText}'");
}
```

Each `ChangeInfo` carries the kind of change (Inserted, Deleted, Modified),
the component that changed - a run, a paragraph - and the text on both sides.
`GetChanges` is available once `Compare` has run.

## Locating Changes on the Page

A review interface needs to know where a change sits, not only what it was.
Coordinate calculation is off by default because it costs extra work:

```csharp
var options = new CompareOptions
{
    CalculateCoordinates = true,
    GenerateSummaryPage = false,
};

comparer.Compare("diff.docx", options);
```

Each change then carries a `Box` with its position on the page of the result
document. `Box` is a `Rectangle` struct rather than a reference type, so a
change without coordinates has a zero-sized box instead of a null - check
`Width` or `Height` rather than comparing against null.

## Working From Streams

In a web service neither revision is on disk. The stream overloads mirror the
path ones exactly:

```csharp
using var source = File.OpenRead("contract-v1.pdf");
using var target = File.OpenRead("contract-v2.docx");
using var result = File.Create("diff.docx");

using var comparer = new Comparer(source);
comparer.Add(target);
comparer.Compare(result);
```

## Accepting and Rejecting Changes

Cross-format comparison does not change the review workflow, and it makes it
more directly useful: a PDF revision and a Word revision can be reconciled
into a single clean document.

```csharp
ChangeInfo[] changes = comparer.GetChanges();
changes[0].ComparisonAction = ComparisonAction.Reject;

comparer.ApplyChanges("reconciled.docx", new ApplyChangeOptions { Changes = changes });
```

Changes marked `Reject` are left out; the rest are applied. The output is a
finished document rather than a marked-up one.

## Handling the Version Requirement

Because 26.12 is a hard floor, a deployment running an older package fails at
runtime rather than at build time, and the exception names a file-format
problem rather than a version one. That is misleading enough to be worth
handling explicitly in code that may run against a mixed estate:

```csharp
try
{
    using var comparer = new Comparer(sourcePath);
    comparer.Add(targetPath);
    comparer.Compare(resultPath);
}
catch (FileFormatException)
{
    // On a PDF/Word pair this usually means the package predates 26.12
    // rather than anything being wrong with the documents.
    throw new InvalidOperationException(
        "Cross-format comparison requires GroupDocs.Comparison 26.12 or later.");
}
```

A startup check on the assembly version is the alternative, and it fails
faster. Either way the goal is the same: make the error say what it means, so
nobody spends an afternoon inspecting documents that were never the problem.

## Integrating With a Review Workflow

The pieces above compose into the workflow most teams actually want:

1. Compare the pair with `CalculateCoordinates` enabled.
2. Persist the `ChangeInfo` array - type, component, both texts and the box -
   as the review record.
3. Present each change to a reviewer, using the box to highlight it.
4. Set `ComparisonAction` per change from the reviewer's decisions.
5. Call `ApplyChanges` to produce the reconciled document.

Only the first step is affected by the formats involved, and only in that it
no longer needs a conversion beforehand. Steps two through five are identical
to a same-format review, which means an existing review pipeline gains
cross-format input without structural change.

## Practical Notes

- **Require 26.12.0 or later.** A file-format exception on a PDF/Word pair
  means the package predates the feature.
- **PDF with Word is the supported pairing.** Other cross-format combinations
  report a file-format error.
- **Match the result extension to the next step** - editing or circulation.
- **Use a named stream** when the result goes to a stream and the format
  matters.
- **Check `Box.Width` or `Box.Height`,** not null, when reading coordinates.
- **Enable `CalculateCoordinates` only when you need it**; it is opt-in
  because of the extra work involved.

## Verifying the Upgrade

Before replacing a conversion step that is already working, run one
representative pair through both routes and compare the change listings. The
documents you care about are the ones with tables, numbered clauses or
multi-column layout; plain prose behaves predictably either way.

What you are checking is not whether the counts match exactly - two different
routes through a document will not always agree - but whether the changes the
new route reports are the ones a reviewer would call real. If they are, the
conversion step can go, along with the temporary files it produced and the
cleanup code around them.

## Conclusion

Comparing a PDF against a Word document no longer needs a preparation step.
The same `Comparer`, `Add`, `Compare` sequence that handles same-format
comparisons now handles this pair, which means adopting it is a package
upgrade rather than a code change - the conversion step and the intermediate
file it produced simply go away.

## See Also

- [Save the comparison result in a different format](https://docs.groupdocs.com/comparison/net/save-comparison-result-in-different-format/)
- [Load a file from a stream](https://docs.groupdocs.com/comparison/net/load-file-from-stream/)
- [Accept or reject detected changes](https://docs.groupdocs.com/comparison/net/accept-or-reject-detected-changes/)
- [API Reference](https://reference.groupdocs.com/comparison/net/)
