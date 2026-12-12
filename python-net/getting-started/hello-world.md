---
id: hello-world
url: comparison/python-net/hello-world
title: Hello, World!
second_title: Basic Example of Using GroupDocs.Comparison for Python via .NET
linkTitle: Hello World
weight: 2
keywords: "hello world, example, get started, compare documents, list changes, GroupDocs.Comparison, python"
description: Quickly get started with GroupDocs.Comparison for Python via .NET by comparing two versions of a Word document and listing the changes.
productName: GroupDocs.Comparison for Python via .NET
hideChildren: False
toc: True
---

## Introduction
A "Hello, World!" example is often the first step when exploring GroupDocs.Comparison for Python via .NET. It serves as a simple test to confirm that your development environment is correctly set up and that the library is functioning as expected.

## Overview
GroupDocs.Comparison for Python via .NET compares two or more versions of a document and reports what was inserted, deleted and changed: in Word documents, spreadsheets, presentations, PDFs, images, text and code files, and more. A wide range of [supported formats]({{< ref "comparison/python-net/getting-started/supported-document-formats" >}}) makes it versatile for different use cases.

## How to compare two documents
The following steps compare two versions of a Word document using GroupDocs.Comparison for Python via .NET:

1. Import the `Comparer` class from `groupdocs.comparison`.
2. Open a `Comparer` with the path to the source document, the version you started from.
3. Add the target document, the version you compare it with, with `add()`.
4. Call `compare()` with the path of the result document, which shows the changes.
5. List the changes with `get_changes()`.

## Complete example
The example compares the supply agreement Harbor Lane sent to Northwind with the copy Northwind returned, writes the result, and prints each change:

{{< tabs "hello-world" >}}
{{< tab "hello_world.py" >}}
```python
from groupdocs.comparison import Comparer


def hello_world():
    # Open the document as it was sent, and add the copy that came back
    with Comparer("./source.docx") as comparer:
        comparer.add("./target.docx")
        # Write the result: the target with the changes marked
        comparer.compare("./result.docx")
        changes = comparer.get_changes()
        print(f"{len(changes)} changes")
        for change in changes:
            print(f"{change.type.name:<9} {change.text.strip()}")


if __name__ == "__main__":
    hello_world()
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/python-net/_sample_files/getting-started/hello-world/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/python-net/_sample_files/getting-started/hello-world/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/python-net/_output_files/getting-started/hello-world/hello_world/result.docx)
{{< /tab >}}
{{< /tabs >}}

The result document marks inserted text in blue and deleted text in red, and ends with a summary page that counts the changes. Numbers are compared by their characters, so the price $7.40 changed to $7.85 is listed as `40` deleted and `85` inserted. To decide which changes to keep, see [Accept or reject detected changes]({{< ref "comparison/python-net/developer-guide/comparing-documents/accept-or-reject-detected-changes" >}}).

Without a license, GroupDocs.Comparison runs in evaluation mode and compares only the first 2 pages of each document: see [Licensing and Evaluation]({{< ref "comparison/python-net/getting-started/licensing-and-subscription" >}}).

## Additional resources
This demo references the GroupDocs.Comparison for Python via .NET [code samples](https://github.com/groupdocs-comparison/GroupDocs.Comparison-for-Python-via-.NET/).
