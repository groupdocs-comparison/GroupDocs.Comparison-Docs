---
id: load-custom-fonts
url: comparison/python-net/developer-guide/loading-documents/load-custom-fonts
title: Load Custom Fonts
linkTitle: Load custom fonts
weight: 4
description: "Compare documents that contain non-standard fonts by supplying custom font directories through LoadOptions using GroupDocs.Comparison for Python via .NET."
keywords: custom fonts, font_directories, non-standard fonts, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/load-custom-fonts/
    - /comparison/python-net/advanced-usage/loading/load-custom-fonts/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to load custom fonts in Python
    description: Learn how to load custom fonts in Python step by step
    steps:
      - name: Create LoadOptions and add a font directory
        text: Instantiate LoadOptions and append a custom font directory to font_directories.
      - name: Create a Comparer with LoadOptions
        text: Pass the source path/stream and LoadOptions to Comparer.
      - name: Add target with LoadOptions
        text: Add the target document with the same LoadOptions.
      - name: Compare documents
        text: Call compare() with the result file path.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can use fonts that are not installed on the machine. Add their folder to `LoadOptions.font_directories` and pass the options when you open the documents.

The fonts matter wherever the product draws a page, as in a preview. A Word result only names its fonts, so it looks the same with or without the folder. The example compares two versions of a shelf card whose brand mark is set in Harbor Lane Sans, then renders the result's page: with the folder, the mark is drawn in that font; without it, in a substitute.

## Example: Compare and render with a fonts folder

{{< tabs "load-custom-fonts">}}
{{< tab "load_custom_fonts.py" >}}
```python
from groupdocs.comparison import Comparer
from groupdocs.comparison.options import LoadOptions, PreviewFormats, PreviewOptions

def load_custom_fonts():
    load_options = LoadOptions()
    load_options.font_directories.append("./fonts/")

    with Comparer("./source.docx", load_options) as comparer:
        comparer.add("./target.docx", load_options)
        result = comparer.compare("./result.docx")

        # Render the result's page with the fonts from ./fonts/
        options = PreviewOptions(lambda page_number: open(f"./result-page-{page_number}.png", "wb"))
        options.preview_format = PreviewFormats.PNG
        result.generate_preview(options)

if __name__ == "__main__":
    load_custom_fonts()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/loading-documents/load-custom-fonts/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/loading-documents/load-custom-fonts/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "fonts/HarborLaneSans-Regular.ttf" >}}
{{< tab-text >}}
`fonts/HarborLaneSans-Regular.ttf` is the font the documents use, in the fonts folder of this example. Click [here](/comparison/python-net/_sample_files/developer-guide/loading-documents/load-custom-fonts/fonts/HarborLaneSans-Regular.ttf) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "load-custom-fonts-outputs.zip" >}}  
```text
result-page-1.png (16 KB)
result-page-2.png (20 KB)
result.docx (8 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/loading-documents/load-custom-fonts/load_custom_fonts/load-custom-fonts-outputs.zip)
{{< /tab >}}
{{< /tabs >}}

Put the `.ttf` or `.otf` files the documents need in the folder. Fonts installed on the machine are still used for the rest of the text.
