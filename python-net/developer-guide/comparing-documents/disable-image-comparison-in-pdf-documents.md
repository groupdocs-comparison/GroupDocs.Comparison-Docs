---
id: disable-image-comparison-in-pdf-documents
url: comparison/python-net/developer-guide/comparing-documents/disable-image-comparison-in-pdf-documents
title: Disable Image Comparison in PDF Documents
linkTitle: Disable image comparison (PDF)
weight: 22
description: "Skip image comparison when diffing PDF documents to speed up the process and avoid noise from embedded graphics, using GroupDocs.Comparison for Python via .NET."
keywords: compare_images_pdf, disable image comparison, ImagesInheritance, PDF comparison, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/disable-image-comparison-in-pdf-documents/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to disable image comparison in PDF documents in Python
    description: Learn how to disable image comparison in PDF documents in Python step by step
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer with a PDF source path or stream.
      - name: Add target
        text: Add the PDF target via add().
      - name: Configure options
        text: Set compare_images_pdf = False on CompareOptions; optionally set images_inheritance_mode.
      - name: Compare documents
        text: Call compare() with the options to produce the result PDF.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can skip image comparison when diffing PDFs — useful when only text changes matter.

The example compares the winter catalogue Harbor Lane sent to trade customers in December with its January reprint, in which two prices changed and the coffee's photo was replaced: the default comparison lists 11 changes, two of them the photo (deleted and inserted, of the component type `Image`); with `PdfCompareOptions.compare_images_pdf = False` it lists the 9 text changes, and the result shows the photo from the document `images_inheritance_mode` names.

## Example: Disable image comparison for PDFs

{{< tabs "disable-image-pdf">}}
{{< tab "disable_image_comparison_in_pdf.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import ImagesInheritance, PdfCompareOptions

def disable_image_comparison_in_pdf():
    with Comparer("./source.pdf") as comparer:
        comparer.add("./target.pdf")
        options = PdfCompareOptions()
        options.compare_images_pdf = False
        options.images_inheritance_mode = ImagesInheritance.TARGET
        comparer.compare("./result.pdf", options)

if __name__ == "__main__":
    disable_image_comparison_in_pdf()
```
{{< /tab >}}
{{< tab "source.pdf" >}}
{{< tab-text >}}
`source.pdf` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/disable-image-comparison-in-pdf-documents/source.pdf) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.pdf" >}}
{{< tab-text >}}
`target.pdf` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/comparing-documents/disable-image-comparison-in-pdf-documents/target.pdf) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.pdf" >}}  
```text
Binary file (PDF, 975 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/comparing-documents/disable-image-comparison-in-pdf-documents/disable_image_comparison_in_pdf/result.pdf)
{{< /tab >}}
{{< /tabs >}}

Use case: review a PDF's text changes when its pictures change too.

## When to disable image comparison

Disable image comparison when:

- **You only care about text edits.** Legal redlines, contract markup, and editorial review workflows usually treat embedded figures as visual context, not diff content.
- **The pictures change for reasons of their own.** A new photo or a re-exported logo is a change of the component type `Image`, deleted and inserted, in every comparison.
- **You compare many image-heavy PDFs.** The comparison is faster without image comparison, by an amount that grows with the images: about 0.2 s of 1.2 s on the example's two pages.

Keep image comparison enabled when:

- **The PDFs are image-heavy** (scanned forms, technical drawings, presentations exported to PDF) — image diffs are the meaningful content.
- **You need pixel-accurate change overlays** combined with `calculate_coordinates = True`.

## `ImagesInheritance` values

Both options belong to `PdfCompareOptions`; `CompareOptions` still has them, but .NET marks them obsolete there.

When image comparison is disabled, `images_inheritance_mode` controls which document's images appear in the result PDF. With image comparison on, it does nothing: the result holds both versions of a changed picture.

| Value | Behaviour |
|---|---|
| `ImagesInheritance.SOURCE` (the default) | The result PDF inherits images from the source document. |
| `ImagesInheritance.TARGET` | The result PDF inherits images from the target document. Useful when the target is the newer version, as in the example. |

## Related topics

- [Compare PDF documents]({{< ref "comparison/python-net/developer-guide/comparing-documents/compare-pdf-documents" >}}) — base PDF-comparison flow.
- [Get changes coordinates]({{< ref "comparison/python-net/developer-guide/comparing-documents/get-changes-coordinates" >}}) — when you keep image compare on and want overlay coordinates.
