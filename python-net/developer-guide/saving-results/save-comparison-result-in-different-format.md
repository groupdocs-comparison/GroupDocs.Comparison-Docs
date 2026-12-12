---
id: save-comparison-result-in-different-format
url: comparison/python-net/developer-guide/saving-results/save-comparison-result-in-different-format
title: Save Comparison Result in a Different Format
linkTitle: Save in different format
weight: 30
description: "Export the comparison result to a different format (e.g., DOCX → PDF) using GroupDocs.Comparison for Python via .NET."
keywords: save result format, export comparison result, result file format, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/save-comparison-result-in-different-format/
    - /comparison/python-net/advanced-usage/saving/save-comparison-result-in-different-format/
structuredData:
  showOrganization: true
  application:
    name: Save Comparison Result
    description: Save comparison output to a specific format in Python with GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to save the comparison result in a different format in Python
    description: Learn step by step how to export the result to the desired format
    steps:
      - name: Create a Comparer
        text: Instantiate Comparer and load the source file.
      - name: Add the target
        text: Add one or more target documents.
      - name: Call compare with the desired result extension
        text: Pass a result file path whose extension matches the desired output format.
---

For some formats, the result file's extension chooses the result's format. The example compares the coffee price lists exported in December and in January, two text files, and writes the result as a PDF.

## Example: Save a text comparison as PDF

{{< tabs "save-different-format">}}
{{< tab "save_comparison_result_in_different_format.py" >}}
```python
from groupdocs.comparison import Comparer

def save_comparison_result_in_different_format():
    with Comparer("./source.txt") as comparer:
        comparer.add("./target.txt")
        # The .pdf extension makes the result a PDF
        comparer.compare("./result.pdf")

if __name__ == "__main__":
    save_comparison_result_in_different_format()
```
{{< /tab >}}
{{< tab "source.txt" >}}
{{< tab-text >}}
`source.txt` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/saving-results/save-comparison-result-in-different-format/source.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.txt" >}}
{{< tab-text >}}
`target.txt` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/developer-guide/saving-results/save-comparison-result-in-different-format/target.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "save-comparison-result-in-different-format-outputs.zip" >}}  
```text
result.html (1 KB)
result.pdf (34 KB)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/saving-results/save-comparison-result-in-different-format/save_comparison_result_in_different_format/save-comparison-result-in-different-format-outputs.zip)
{{< /tab >}}
{{< /tabs >}}

Comparing text files also writes `result.html` beside the result, with the changes marked in HTML, whatever the result's extension.

Which formats a result can take depends on the documents compared. A comparison of Word documents is saved as a Word document whatever the extension: a `result.pdf` path receives a DOCX file. A comparison of text files writes PDF, HTML or plain text: a `result.docx` path receives plain text. Check the result's format when you choose an extension for another input format.
