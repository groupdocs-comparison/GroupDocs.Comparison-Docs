---
id: compare-folders
url: comparison/python-net/developer-guide/compare-folders
title: Compare Folders
linkTitle: Compare folders
weight: 5
description: "Compare two folders to list the files added to or deleted from them, using the directory_compare option of GroupDocs.Comparison for Python via .NET."
keywords: directories comparison, folder comparison, compare directories, GroupDocs.Comparison Python
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/compare-folders/
    - /comparison/python-net/advanced-usage/compare-folders/
structuredData:
  showOrganization: true
  application:
    name: Document Comparison
    description: Compare directories (folders) natively with high performance using Python and GroupDocs.Comparison for Python via .NET
    productCode: comparison
    productPlatform: python-net
  showVideo: true
  howTo:
    name: How to compare directories (folders) in Python
    description: Learn how to compare directories in Python step by step
    steps:
      - name: Configure CompareOptions for directory comparison
        text: Create CompareOptions and set directory_compare to True.
      - name: Create a Comparer for the source folder
        text: Pass the source folder path and the CompareOptions to the Comparer constructor.
      - name: Add the target folder
        text: Call add() with the target folder path and the CompareOptions.
      - name: Compare folders
        text: Call compare_directory() with the folder for the report, ending with a path separator, and the CompareOptions.
---

[GroupDocs.Comparison for Python via .NET](https://products.groupdocs.com/comparison/python-net) can compare two folders and report which files were added and which were deleted, in a `TXT` or `HTML` report.

Steps:

1. Instantiate `CompareOptions`.
2. Set `directory_compare = True`.
3. Optionally set `folder_comparison_extension` to `FolderComparisonExtension.HTML` for an HTML report (the default is TXT).
4. Optionally set `show_only_changed = True` to filter out unchanged items.
5. Create `Comparer` with the source folder path and the `CompareOptions`.
6. Call `add()` with the target folder and the same `CompareOptions`.
7. Call `compare_directory()` with the folder to write the report to and the `CompareOptions`. The report is `Result.html` or `Result.txt` in that folder. The folder must exist, and the path must end with a separator: the engine appends the file name to it, so `"./result.html"` writes `result.htmlResult.html`.

## Example: Compare two folders

The example compares the price lists Harbor Lane's sales system exported in December (`SourceFolder`) and in January (`TargetFolder`): January's export dropped the oil list and added a bakery list.

{{< tabs "compare-folders">}}
{{< tab "compare_folders.py" >}}
```python
import os

from groupdocs.comparison import Comparer
from groupdocs.comparison.options import CompareOptions, FolderComparisonExtension

def compare_folders():
    compare_options = CompareOptions()
    compare_options.directory_compare = True
    compare_options.folder_comparison_extension = FolderComparisonExtension.HTML
    compare_options.show_only_changed = True

    # The report goes into this folder as Result.html.
    os.makedirs("result", exist_ok=True)
    with Comparer("SourceFolder", compare_options) as comparer:
        comparer.add("TargetFolder", compare_options)
        comparer.compare_directory(os.path.join("result", ""), compare_options)
        print("Folders compared successfully. Check output in result/Result.html.")

if __name__ == "__main__":
    compare_folders()
```
{{< /tab >}}
{{< tab "SourceFolder/cheese.txt" >}}
{{< tab-text >}}
`SourceFolder/cheese.txt` is the cheese price list exported in December. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/SourceFolder/cheese.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "SourceFolder/coffee.txt" >}}
{{< tab-text >}}
`SourceFolder/coffee.txt` is the coffee price list exported in December. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/SourceFolder/coffee.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "SourceFolder/oil.txt" >}}
{{< tab-text >}}
`SourceFolder/oil.txt` is the oil and vinegar list, which January's export dropped. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/SourceFolder/oil.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/bakery.txt" >}}
{{< tab-text >}}
`TargetFolder/bakery.txt` is the bakery list, new in January's export. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/TargetFolder/bakery.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/cheese.txt" >}}
{{< tab-text >}}
`TargetFolder/cheese.txt` is the cheese price list exported in January, the same as December's. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/TargetFolder/cheese.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/coffee.txt" >}}
{{< tab-text >}}
`TargetFolder/coffee.txt` is the coffee price list exported in January, with two new prices. Click [here](/comparison/python-net/_sample_files/developer-guide/compare-folders/TargetFolder/coffee.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "Result.html" >}}  
```text
HTML file (530 bytes)
```
[Download full output](/comparison/python-net/_output_files/developer-guide/compare-folders/compare_folders/Result.html)
{{< /tab >}}
{{< /tabs >}}

The report lists the files by name: deleted ones in red (`[Deleted]` in a TXT report), added ones in blue (`[Inserted]`). A file that is in both folders is reported as not modified, even when its content differs, as `coffee.txt` does here, so `show_only_changed = True` leaves only `oil.txt` and `bakery.txt`. To see what changed inside such a file, compare the two copies with `Comparer`.
