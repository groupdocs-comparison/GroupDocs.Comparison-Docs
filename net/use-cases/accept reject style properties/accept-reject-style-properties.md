---
id: accept-reject-style-properties
url: comparison/net/accept-reject-style-properties
title: Accepting and Rejecting Individual Style Properties
weight: 10
description: "Decide style changes property by property with GroupDocs.Comparison for .NET - reject a shape's new height while keeping its new fill and outline, using StyleChangeInfo.ComparisonAction."
keywords: accept reject changes, style change, StyleChangeInfo, ComparisonAction, property level review, document comparison, .NET comparison
productName: GroupDocs.Comparison for .NET
structuredData:
    showOrganization: True
toc: true
draft: false
---

{{< alert style="info" >}} The complete source code for this use case is available on GitHub: [groupdocs-comparison/accept-reject-individual-style-properties-dotnet](https://github.com/groupdocs-comparison/accept-reject-individual-style-properties-dotnet).{{< /alert >}}

## Overview

A reported style change is usually a bundle. When GroupDocs.Comparison says a
shape's style differs between two revisions, that single entry can hold a fill
type, a fill colour, an outline colour, a height and a width - five separate
differences presented as one.

Accepting or rejecting the entry as a whole answers all five the same way,
which is often wrong. `StyleChangeInfo.ComparisonAction` makes the decision
per property, so a review can keep the new colours of a shape and decline its
new height.

This page covers how to read the properties inside a change, how to set a
decision on each one, and the rules that make those decisions worth
automating.

## What You Will Learn

- How style properties are grouped inside a single `ChangeInfo`
- Why `DetectStyleChanges` is required before any of this is visible
- Setting `ComparisonAction` per property and applying the result
- Writing a rule that separates deliberate edits from conversion drift
- When the component-level decision is still the better choice

## Where This Problem Comes From

Bundled style changes become a practical problem in three recurring
situations, and recognising which one you are in shapes the rule you write.

**A document that has been through a conversion.** Export a presentation to
another format and back, and every shape acquires geometry differences
measured in hundredths of a point. They sit in the same change entry as the
edits somebody actually made, and no amount of reading the result document
tells the two apart - the numbers are simply too close to notice by eye.

**A revision from outside the organisation.** A client returns a deck with
their own branding partially applied. The content edits are wanted; the fill
colours that came with them are not. Here the split is by property name rather
than by magnitude, and the names are known in advance.

**An automated reconciliation with no human in the loop.** A pipeline merges
revisions on a schedule and writes the result straight to a repository. There
is nobody to adjudicate a borderline case, so the rules have to be
conservative and the reasoning behind each decision has to be recorded.

The first two end in a reviewer looking at a shortened list. The third never
shows anyone anything, which raises the bar for how defensible the rules are.

## Enabling Style Detection

Nothing below works without this option:

```csharp
var options = new CompareOptions
{
    GenerateSummaryPage = false,
    DetectStyleChanges = true,
    ShowDeletedContent = true,
    ShowInsertedContent = true,
    MarkChangedContent = true,
};

comparer.Compare(resultPath, options);
```

With `DetectStyleChanges` off, the comparison reports content differences only.
The `StyleChanges` array on every change comes back empty, which reads like a
defect rather than a setting - so it is the first thing to check when the
properties you expect are not there.

## Reading the Properties Inside a Change

Before writing any rule, look at what the comparison actually produces for
your documents. Property names depend on the format and on what differs:

```csharp
foreach (ChangeInfo change in comparer.GetChanges())
{
    StyleChangeInfo[] styleChanges = change.StyleChanges ?? Array.Empty<StyleChangeInfo>();

    foreach (StyleChangeInfo styleChange in styleChanges)
    {
        Console.WriteLine($"{styleChange.PropertyName}: "
            + $"'{styleChange.OldValue}' -> '{styleChange.NewValue}'");
    }
}
```

For a pair of presentation revisions this prints entries such as `FillType`,
`ShapeFillColor`, `ShapeLineColor`, `Height` and `Width`, each with the values
from both sides. `OldValue` and `NewValue` are typed as `object`, so a colour
and a height look identical at compile time.

A change that affects content rather than styling has no style properties at
all, so null-check the array before iterating it.

## Deciding Property by Property

Each `StyleChangeInfo` carries its own action:

```csharp
var geometry = new[] { "Height", "Width" };

foreach (ChangeInfo change in changes)
{
    foreach (StyleChangeInfo styleChange in change.StyleChanges ?? Array.Empty<StyleChangeInfo>())
    {
        styleChange.ComparisonAction =
            Array.IndexOf(geometry, styleChange.PropertyName) >= 0
                ? ComparisonAction.Reject
                : ComparisonAction.Accept;
    }
}

comparer.ApplyChanges(outputPath, new SaveOptions(),
    new ApplyChangeOptions { Changes = changes });
```

The result keeps each shape's original geometry and takes its new appearance.
That split cannot be expressed with a single decision on the change as a
whole, which is the reason the per-property action exists.

## Separating Edits From Conversion Drift

Naming properties explicitly works when you know which ones matter. A rule
scales better when the problem is noise rather than a specific property.

Documents that have been through a format conversion pick up geometry
differences measured in fractions of a point - a height moving from 157 to
156.96, a width from 775 to 774.72. Nobody made those edits, and carrying them
into a reconciled document is pure drift.

```csharp
double? difference = DifferencePercent(styleChange);

styleChange.ComparisonAction = difference.HasValue && difference.Value < 5
    ? ComparisonAction.Reject
    : ComparisonAction.Accept;
```

The helper parses both values as numbers and returns null when either is not
numeric:

```csharp
private static double? DifferencePercent(StyleChangeInfo styleChange)
{
    if (!double.TryParse(Convert.ToString(styleChange.OldValue), out double oldValue)
        || !double.TryParse(Convert.ToString(styleChange.NewValue), out double newValue))
    {
        return null;
    }

    if (Math.Abs(oldValue) < double.Epsilon)
    {
        return null;
    }

    return Math.Abs(newValue - oldValue) / Math.Abs(oldValue) * 100.0;
}
```

Two details make this rule safe. A non-numeric property - a colour, an
enumeration - returns null and is accepted rather than measured against a
threshold that means nothing for it. And a zero old value returns null too,
because a percentage against zero is undefined.

## Keeping the Component-Level Decision

Per-property actions do not replace the coarser one. Setting
`ComparisonAction` on the `ChangeInfo` itself still decides the fate of
everything it carries:

```csharp
changes[0].ComparisonAction = ComparisonAction.Reject;
```

Use that when a shape should keep its original state entirely. Reach for the
per-property form only when the properties inside one change genuinely need
different answers - a rule that applies uniformly is clearer at the component
level.

## Fitting This Into a Review Pipeline

The pieces assemble into a workflow that runs with or without a human:

1. Compare with `DetectStyleChanges` enabled.
2. Walk the changes and their style properties, recording names and values.
3. Apply automatic rules first - drift below a threshold, properties your
   organisation never accepts from an external revision.
4. Present whatever remains to a reviewer, one property at a time rather than
   one shape at a time.
5. Set `ComparisonAction` on each property and call `ApplyChanges`.

Step three is where the per-property action earns its place. Filtering drift
automatically means a reviewer sees a handful of real edits instead of a list
dominated by rounding artefacts, and the reconciled document carries only
decisions somebody actually made.

## Choosing a Threshold

Five per cent is the figure in the example, and it is a starting point rather
than a recommendation. What matters is the gap between the two populations in
your own documents.

Conversion drift tends to cluster far below one per cent - a height of 157
becoming 156.96 is three hundredths of a per cent. Deliberate resizing is
usually a visible act: a shape made half again as wide, a box shortened to fit
a slide. Between those lies a range where neither explanation is obviously
right, and a threshold placed inside it will be wrong in both directions.

Print the percentage for every numeric property across a representative set of
documents before fixing a number. If the two populations separate cleanly, put
the threshold in the empty space between them. If they overlap, no threshold
will serve, and the honest answer is to route those properties to a human
rather than guess.

Absolute magnitude deserves a thought too. A one per cent difference on a
600-point width is six points, which is visible; the same percentage on a
12-point element is not. A rule combining both - reject when the relative
difference is small *and* the absolute difference is below a point - is often
closer to what a reviewer would actually say.

## Practical Notes

- **`DetectStyleChanges` must be on** - empty `StyleChanges` arrays are a
  setting, not a defect.
- **List property names before writing rules**; they vary by format and by
  what differs.
- **Null-check `StyleChanges`** - content changes carry none.
- **Treat unparseable values as unmeasurable,** never as negligible.
- **Guard against a zero old value** before computing a percentage.
- **Prefer the component-level action** when the whole change deserves one
  answer.

## Conclusion

The useful question about a style change is rarely "accept or reject" but
"which parts of it". A shape whose colour was deliberately updated and whose
height drifted by three hundredths of a point needs two different answers, and
`StyleChangeInfo.ComparisonAction` is where they are expressed.

Start by printing the properties your own documents produce. The rules follow
easily once the names and values are in front of you.

## See Also

- [Accept or reject detected changes](https://docs.groupdocs.com/comparison/net/accept-or-reject-detected-changes/)
- [Accept or reject revisions](https://docs.groupdocs.com/comparison/net/accept-or-reject-revisions/)
- [API Reference](https://reference.groupdocs.com/comparison/net/)
